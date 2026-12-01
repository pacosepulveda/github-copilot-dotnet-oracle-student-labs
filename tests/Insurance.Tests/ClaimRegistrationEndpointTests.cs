using Insurance.Api;
using Insurance.Application;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

public class ClaimRegistrationEndpointTests
{
    private static readonly Policy Sample = new(104, "POL-104", "CUSTOMER-B",
        new DateTime(2026, 1, 1), new DateTime(2026, 12, 31), "ACTIVE");
    private static readonly RegisterClaimRequest Request = new(
        104, new DateTime(2026, 12, 31), 10m, "Synthetic P01 claim");

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task InvalidAmountReturns400(int amount)
    {
        var repo = new FakeRepo(Sample);
        var result = await Run(Request with { Amount = amount }, repo);
        Assert.Equal(400, Status(result));
        Assert.False(repo.Created);
    }

    [Fact]
    public async Task MissingPolicyReturns404()
    {
        var repo = new FakeRepo(null);
        Assert.Equal(404, Status(await Run(Request, repo)));
        Assert.False(repo.Created);
    }

    [Fact]
    public async Task SuspendedPolicyReturns400()
    {
        var repo = new FakeRepo(Sample with { Status = "SUSPENDED" });
        Assert.Equal(400, Status(await Run(Request, repo)));
        Assert.False(repo.Created);
    }

    [Fact]
    public async Task OutsideCoverageReturns400()
    {
        var repo = new FakeRepo(Sample);
        Assert.Equal(400, Status(await Run(Request with { IncidentDate = new DateTime(2027, 1, 1) }, repo)));
        Assert.False(repo.Created);
    }

    [Fact]
    public async Task ValidRequestReturns201WithClaim()
    {
        var repo = new FakeRepo(Sample);
        var result = await Run(Request, repo);
        Assert.Equal(201, Status(result));
        var claim = Assert.IsType<Claim>(Assert.IsAssignableFrom<IValueHttpResult>(result).Value);
        Assert.Equal(2000L, claim.Id);
        Assert.Equal(104L, claim.PolicyId);
        Assert.True(repo.Created);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task TechnicalFailureReturnsSafeProblem(bool duringLookup)
    {
        var repo = new FakeRepo(Sample, duringLookup, !duringLookup);
        var result = await Run(Request, repo);
        Assert.Equal(500, Status(result));
        var problem = Assert.IsType<ProblemDetails>(Assert.IsAssignableFrom<IValueHttpResult>(result).Value);
        Assert.Equal(500, problem.Status);
        Assert.NotEmpty(problem.Title ?? "");
        var payload = System.Text.Json.JsonSerializer.Serialize(problem);
        Assert.DoesNotContain("P01_INTERNAL_SQL_SENTINEL", payload);
        Assert.DoesNotContain("InvalidOperationException", payload);
        Assert.False(repo.Created);
    }

    private static Task<IResult> Run(RegisterClaimRequest request, FakeRepo repo) =>
        ClaimRegistrationEndpoint.RegisterAsync(request, repo, NullLoggerFactory.Instance, CancellationToken.None);

    private static int? Status(IResult result) => Assert.IsAssignableFrom<IStatusCodeHttpResult>(result).StatusCode;

    private sealed class FakeRepo(Policy? policy, bool failLookup = false, bool failCreate = false) : IClaimsRepository
    {
        public bool Created { get; private set; }

        public Task<Policy?> FindPolicyAsync(long id, CancellationToken ct) =>
            failLookup ? throw new InvalidOperationException("P01_INTERNAL_SQL_SENTINEL") : Task.FromResult(policy);

        public Task<Claim> CreateClaimAsync(long policyId, DateTime incidentDate, decimal amount, string description, CancellationToken ct)
        {
            if (failCreate) throw new InvalidOperationException("P01_INTERNAL_SQL_SENTINEL");
            Created = true;
            return Task.FromResult(new Claim(2000, policyId, incidentDate, new DateTime(2026, 12, 31), amount, "OPEN", description));
        }

        public Task<Claim?> FindClaimAsync(long id, CancellationToken ct) => throw new NotSupportedException();
        public Task<IReadOnlyList<Claim>> ListClaimsAsync(string? status, long? policyId, CancellationToken ct) => throw new NotSupportedException();
        public Task<bool> IsHealthyAsync(CancellationToken ct) => throw new NotSupportedException();
        public Task<ClaimsSummary?> GetClaimsSummaryAsync(long policyId, CancellationToken ct) => throw new NotSupportedException();
    }
}
