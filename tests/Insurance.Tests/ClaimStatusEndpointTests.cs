using Insurance.Api;
using Insurance.Application;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

public class ClaimStatusEndpointTests
{
    [Fact]
    public async Task MissingUnknownOrMultipleIdentitiesReturn401WithoutLookup()
    {
        foreach (var identities in new[]
                 {
                     Array.Empty<string>(),
                     new[] { "UNKNOWN" },
                     new[] { "CUSTOMER-A", "CUSTOMER-B" }
                 })
        {
            var claims = new FakeClaimsRepository(SampleClaim("OPEN"), SamplePolicy("CUSTOMER-A"));
            var statusRepo = new FakeStatusRepository();

            var result = await Run("IN_REVIEW", claims, statusRepo, identities: identities);

            Assert.Equal(401, Status(result));
            Assert.Equal(0, claims.FindClaimCalls);
            Assert.Equal(0, statusRepo.Calls);
        }
    }

    [Fact]
    public async Task UnknownStatusReturns400ButRecognizedForbiddenTransitionsReturn409()
    {
        var unknown = await Run("ACTIVE", SampleClaim("OPEN"), "CUSTOMER-A");
        Assert.Equal(400, Status(unknown.Result));
        Assert.Equal(0, unknown.Claims.FindClaimCalls);

        var openToOpen = await Run("OPEN", SampleClaim("OPEN"), "CUSTOMER-A");
        Assert.Equal(409, Status(openToOpen.Result));
        Assert.Equal(0, openToOpen.StatusRepository.Calls);

        var reviewToOpen = await Run("OPEN", SampleClaim("IN_REVIEW"), "CUSTOMER-A");
        Assert.Equal(409, Status(reviewToOpen.Result));
        Assert.Equal(0, reviewToOpen.StatusRepository.Calls);

        foreach (var (current, target) in new[]
                 {
                     ("IN_REVIEW", "IN_REVIEW"),
                     ("OPEN", "APPROVED"),
                     ("APPROVED", "IN_REVIEW"),
                     ("REJECTED", "IN_REVIEW")
                 })
        {
            var forbidden = await Run(target, SampleClaim(current), "CUSTOMER-A");
            Assert.Equal(409, Status(forbidden.Result));
            Assert.Equal(0, forbidden.StatusRepository.Calls);
        }
    }

    [Theory]
    [InlineData("OPEN", "IN_REVIEW")]
    [InlineData("IN_REVIEW", "APPROVED")]
    [InlineData("IN_REVIEW", "REJECTED")]
    public async Task AllowedTransitionsReturn204AndPassNormalizedTarget(
        string currentStatus, string targetStatus)
    {
        var reason = targetStatus == "REJECTED" ? "Synthetic decision" : null;
        var result = await Run(targetStatus.ToLowerInvariant(), SampleClaim(currentStatus),
            "CUSTOMER-A", reason);

        Assert.Equal(204, Status(result.Result));
        Assert.Equal(1, result.StatusRepository.Calls);
        Assert.Equal(currentStatus, result.StatusRepository.ExpectedStatus);
        Assert.Equal(targetStatus, result.StatusRepository.TargetStatus);
        Assert.Equal(reason, result.StatusRepository.Reason);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task RejectionRequiresNonBlankReason(string? reason)
    {
        var result = await Run("REJECTED", SampleClaim("IN_REVIEW"), "CUSTOMER-A", reason);

        Assert.Equal(400, Status(result.Result));
        Assert.Equal(0, result.StatusRepository.Calls);
    }

    [Fact]
    public async Task ReasonMayBe200CharactersButIsNotTruncatedWhenTooLong()
    {
        var acceptedReason = new string('x', 200);
        var accepted = await Run("REJECTED", SampleClaim("IN_REVIEW"), "CUSTOMER-A", acceptedReason);
        Assert.Equal(204, Status(accepted.Result));
        Assert.Equal(acceptedReason, accepted.StatusRepository.Reason);

        var rejected = await Run("REJECTED", SampleClaim("IN_REVIEW"), "CUSTOMER-A",
            new string('x', 201));
        Assert.Equal(400, Status(rejected.Result));
        Assert.Equal(0, rejected.StatusRepository.Calls);
    }

    [Fact]
    public async Task MissingOrForeignClaimReturns404()
    {
        var missing = await Run("IN_REVIEW", claim: null, identity: "CUSTOMER-A");
        Assert.Equal(404, Status(missing.Result));

        var foreign = await Run("IN_REVIEW", SampleClaim("OPEN"), "CUSTOMER-A",
            policy: SamplePolicy("CUSTOMER-B"));
        Assert.Equal(404, Status(foreign.Result));
        Assert.Equal(0, foreign.StatusRepository.Calls);
    }

    [Theory]
    [InlineData(ClaimStatusWriteOutcome.NotFoundOrNotOwned, 404)]
    [InlineData(ClaimStatusWriteOutcome.StatusConflict, 409)]
    public async Task RepositoryPreconditionOutcomeMapsToHttp(
        ClaimStatusWriteOutcome writeOutcome, int expectedHttpStatus)
    {
        var result = await Run("IN_REVIEW", SampleClaim("OPEN"), "CUSTOMER-A",
            writeOutcome: writeOutcome);

        Assert.Equal(expectedHttpStatus, Status(result.Result));
    }

    [Fact]
    public async Task PersistenceFailureReturnsGeneric500WithoutOracleDetails()
    {
        var result = await Run("IN_REVIEW", SampleClaim("OPEN"), "CUSTOMER-A",
            failure: new InvalidOperationException("ORACLE_INTERNAL_SENTINEL"));

        Assert.Equal(500, Status(result.Result));
        var problem = Assert.IsType<ProblemDetails>(
            Assert.IsAssignableFrom<IValueHttpResult>(result.Result).Value);
        Assert.DoesNotContain("ORACLE_INTERNAL_SENTINEL",
            System.Text.Json.JsonSerializer.Serialize(problem));
    }

    private static async Task<RunResult> Run(
        string? targetStatus,
        Claim? claim,
        string identity,
        string? reason = null,
        Policy? policy = null,
        ClaimStatusWriteOutcome writeOutcome = ClaimStatusWriteOutcome.Updated,
        Exception? failure = null)
    {
        var claims = new FakeClaimsRepository(claim, policy ?? SamplePolicy(identity));
        var statusRepository = new FakeStatusRepository(writeOutcome, failure);
        var context = new DefaultHttpContext();
        context.Request.Headers["X-Lab-Identity"] = identity;
        var service = new ClaimStatusService(claims, statusRepository);
        var result = await ClaimStatusEndpoint.UpdateAsync(
            501,
            new UpdateClaimStatusRequest(targetStatus, reason),
            context,
            service,
            NullLoggerFactory.Instance,
            CancellationToken.None);
        return new RunResult(result, claims, statusRepository);
    }

    private static async Task<IResult> Run(
        string? targetStatus,
        FakeClaimsRepository claims,
        FakeStatusRepository statusRepository,
        string? reason = null,
        string[]? identities = null)
    {
        var context = new DefaultHttpContext();
        if (identities is not null)
        {
            context.Request.Headers["X-Lab-Identity"] = identities;
        }

        var service = new ClaimStatusService(claims, statusRepository);
        return await ClaimStatusEndpoint.UpdateAsync(
            501,
            new UpdateClaimStatusRequest(targetStatus, reason),
            context,
            service,
            NullLoggerFactory.Instance,
            CancellationToken.None);
    }

    private static int? Status(IResult result) =>
        Assert.IsAssignableFrom<IStatusCodeHttpResult>(result).StatusCode;

    private static Claim SampleClaim(string status) =>
        new(501, 91, new DateTime(2026, 5, 1), new DateTime(2026, 5, 2),
            10m, status, "Synthetic claim");

    private static Policy SamplePolicy(string customerRef) =>
        new(91, "P07-TEST", customerRef, new DateTime(2026, 1, 1),
            new DateTime(2026, 12, 31), "ACTIVE");

    private sealed record RunResult(
        IResult Result,
        FakeClaimsRepository Claims,
        FakeStatusRepository StatusRepository);

    private sealed class FakeClaimsRepository(Claim? claim, Policy? policy) : IClaimsRepository
    {
        public int FindClaimCalls { get; private set; }

        public Task<Claim?> FindClaimAsync(long id, CancellationToken ct)
        {
            FindClaimCalls++;
            return Task.FromResult(claim?.Id == id ? claim : null);
        }

        public Task<Policy?> FindPolicyAsync(long id, CancellationToken ct) =>
            Task.FromResult(policy?.Id == id ? policy : null);

        public Task<IReadOnlyList<Claim>> ListClaimsAsync(string? status, long? policyId, CancellationToken ct) =>
            throw new NotSupportedException();

        public Task<Claim> CreateClaimAsync(long policyId, DateTime incidentDate, decimal amount,
            string description, CancellationToken ct) => throw new NotSupportedException();

        public Task<bool> IsHealthyAsync(CancellationToken ct) => throw new NotSupportedException();

        public Task<ClaimsSummary?> GetClaimsSummaryAsync(long policyId, CancellationToken ct) =>
            throw new NotSupportedException();
    }

    private sealed class FakeStatusRepository(
        ClaimStatusWriteOutcome outcome = ClaimStatusWriteOutcome.Updated,
        Exception? failure = null) : IClaimStatusRepository
    {
        public int Calls { get; private set; }
        public string? ExpectedStatus { get; private set; }
        public string? TargetStatus { get; private set; }
        public string? Reason { get; private set; }

        public Task<ClaimStatusWriteOutcome> TransitionStatusAsync(
            long claimId,
            string customerRef,
            string expectedStatus,
            string targetStatus,
            string? reason,
            CancellationToken ct)
        {
            Calls++;
            ExpectedStatus = expectedStatus;
            TargetStatus = targetStatus;
            Reason = reason;

            if (failure is not null)
            {
                throw failure;
            }

            return Task.FromResult(outcome);
        }
    }
}
