using Insurance.Api;
using Insurance.Application;
using Microsoft.AspNetCore.Http;
using Xunit;

public class ClaimListEndpointTests
{
    private static readonly IReadOnlyList<Claim> Claims =
    [
        new Claim(1001, 101, new DateTime(2026, 3, 1), new DateTime(2026, 3, 2), 500m, "OPEN", "Synthetic claim A"),
        new Claim(1002, 101, new DateTime(2026, 4, 1), new DateTime(2026, 4, 2), 1000m, "IN_REVIEW", "Synthetic claim B"),
        new Claim(1003, 102, new DateTime(2026, 6, 30), new DateTime(2026, 7, 1), 250m, "APPROVED", "Synthetic claim C"),
        new Claim(1004, 104, new DateTime(2026, 8, 1), new DateTime(2026, 8, 2), 300m, "OPEN", "Synthetic claim D")
    ];

    [Fact]
    public async Task NoFiltersReturns200WithAllClaims()
    {
        var repo = new FakeRepo(Claims);

        var result = await Run(null, null, repo);

        Assert.Equal(200, Status(result));
        var payload = ClaimsFrom(result);
        Assert.Equal(4, payload.Count);
        Assert.Equal(1, repo.ListCalls);
        Assert.Null(repo.LastStatus);
        Assert.Null(repo.LastPolicyId);
    }

    [Fact]
    public async Task StatusOpenFilterReturns200WithOpenClaims()
    {
        var repo = new FakeRepo(Claims);

        var result = await Run("OPEN", null, repo);

        Assert.Equal(200, Status(result));
        var payload = ClaimsFrom(result);
        Assert.Equal(2, payload.Count);
        Assert.All(payload, c => Assert.Equal("OPEN", c.Status));
        Assert.Equal(1, repo.ListCalls);
        Assert.Equal("OPEN", repo.LastStatus);
        Assert.Null(repo.LastPolicyId);
    }

    [Fact]
    public async Task PolicyId101FilterReturns200WithPolicyClaims()
    {
        var repo = new FakeRepo(Claims);

        var result = await Run(null, 101, repo);

        Assert.Equal(200, Status(result));
        var payload = ClaimsFrom(result);
        Assert.Equal(2, payload.Count);
        Assert.All(payload, c => Assert.Equal(101L, c.PolicyId));
        Assert.Equal(1, repo.ListCalls);
        Assert.Null(repo.LastStatus);
        Assert.Equal(101L, repo.LastPolicyId);
    }

    [Fact]
    public async Task CombinedFiltersReturn200WithAndSemantics()
    {
        var repo = new FakeRepo(Claims);

        var result = await Run("OPEN", 101, repo);

        Assert.Equal(200, Status(result));
        var payload = ClaimsFrom(result);
        var claim = Assert.Single(payload);
        Assert.Equal(1001L, claim.Id);
        Assert.Equal("OPEN", claim.Status);
        Assert.Equal(101L, claim.PolicyId);
        Assert.Equal(1, repo.ListCalls);
        Assert.Equal("OPEN", repo.LastStatus);
        Assert.Equal(101L, repo.LastPolicyId);
    }

    [Fact]
    public async Task StatusIsNormalizedFromOpenWithSpaces()
    {
        var repo = new FakeRepo(Claims);

        var result = await Run(" open ", null, repo);

        Assert.Equal(200, Status(result));
        var payload = ClaimsFrom(result);
        Assert.Equal(2, payload.Count);
        Assert.Equal(1, repo.ListCalls);
        Assert.Equal("OPEN", repo.LastStatus);
        Assert.Null(repo.LastPolicyId);
    }

    [Fact]
    public async Task InvalidStatusReturns400AndDoesNotQueryRepository()
    {
        var repo = new FakeRepo(Claims);

        var result = await Run("NOT_VALID", null, repo);

        Assert.Equal(400, Status(result));
        Assert.Equal(0, repo.ListCalls);
    }

    [Fact]
    public async Task ActiveStatusReturns400AndDoesNotQueryRepository()
    {
        var repo = new FakeRepo(Claims);

        var result = await Run("ACTIVE", null, repo);

        Assert.Equal(400, Status(result));
        Assert.Equal(0, repo.ListCalls);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task NonPositivePolicyIdReturns400AndDoesNotQueryRepository(long policyId)
    {
        var repo = new FakeRepo(Claims);

        var result = await Run(null, policyId, repo);

        Assert.Equal(400, Status(result));
        Assert.Equal(0, repo.ListCalls);
    }

    [Fact]
    public async Task NoMatchesReturns200WithEmptyCollection()
    {
        var repo = new FakeRepo(Claims);

        var result = await Run("REJECTED", null, repo);

        Assert.Equal(200, Status(result));
        var payload = ClaimsFrom(result);
        Assert.Empty(payload);
        Assert.Equal(1, repo.ListCalls);
        Assert.Equal("REJECTED", repo.LastStatus);
        Assert.Null(repo.LastPolicyId);
    }

    private static Task<IResult> Run(string? status, long? policyId, FakeRepo repo) =>
        ClaimListEndpoint.ListAsync(status, policyId, repo, CancellationToken.None);

    private static int? Status(IResult result) =>
        Assert.IsAssignableFrom<IStatusCodeHttpResult>(result).StatusCode;

    private static IReadOnlyList<Claim> ClaimsFrom(IResult result) =>
        Assert.IsAssignableFrom<IReadOnlyList<Claim>>(Assert.IsAssignableFrom<IValueHttpResult>(result).Value);

    private sealed class FakeRepo(IReadOnlyList<Claim> claims) : IClaimsRepository
    {
        private readonly IReadOnlyList<Claim> _claims = claims;

        public int ListCalls { get; private set; }
        public string? LastStatus { get; private set; }
        public long? LastPolicyId { get; private set; }

        public Task<IReadOnlyList<Claim>> ListClaimsAsync(string? status, long? policyId, CancellationToken ct)
        {
            ListCalls++;
            LastStatus = status;
            LastPolicyId = policyId;

            IEnumerable<Claim> query = _claims;
            if (status is not null)
            {
                query = query.Where(c => c.Status == status);
            }

            if (policyId.HasValue)
            {
                query = query.Where(c => c.PolicyId == policyId.Value);
            }

            return Task.FromResult<IReadOnlyList<Claim>>(query.OrderBy(c => c.Id).ToList());
        }

        public Task<Policy?> FindPolicyAsync(long id, CancellationToken ct) => throw new NotSupportedException();
        public Task<Claim?> FindClaimAsync(long id, CancellationToken ct) => throw new NotSupportedException();
        public Task<Claim> CreateClaimAsync(long policyId, DateTime incidentDate, decimal amount, string description, CancellationToken ct) => throw new NotSupportedException();
        public Task<bool> IsHealthyAsync(CancellationToken ct) => throw new NotSupportedException();
        public Task<ClaimsSummary?> GetClaimsSummaryAsync(long policyId, CancellationToken ct) => throw new NotSupportedException();
    }
}