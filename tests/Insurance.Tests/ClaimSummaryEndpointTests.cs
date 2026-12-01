using Insurance.Api;
using Insurance.Application;
using Microsoft.AspNetCore.Http;
using Xunit;

public class ClaimSummaryEndpointTests
{
    [Fact]
    public async Task NonEmptySummaryReturns200WithClaimsSummary()
    {
        var expectedSummary = new ClaimsSummary(
            101,
            3,
            1250.75m,
            new Dictionary<string, int> { { "OPEN", 2 }, { "IN_REVIEW", 1 } }
        );
        var repo = new FakeRepo(expectedSummary);
        using var cts = new CancellationTokenSource();
        var ct = cts.Token;

        var result = await Run(101, repo, ct);

        Assert.Equal(200, Status(result));
        var payload = SummaryFrom(result);
        Assert.Same(expectedSummary, payload);
        Assert.Equal(101L, payload.PolicyId);
        Assert.Equal(3, payload.ClaimCount);
        Assert.Equal(1250.75m, payload.TotalAmount);
        Assert.Equal(2, payload.ByStatus.Count);
        Assert.Equal(2, payload.ByStatus["OPEN"]);
        Assert.Equal(1, payload.ByStatus["IN_REVIEW"]);
        Assert.Equal(1, repo.GetClaimsSummaryCalls);
        Assert.Equal(101L, repo.LastPolicyId);
        Assert.Equal(ct, repo.LastCancellationToken);
    }

    [Fact]
    public async Task EmptySummaryReturns200WithZeros()
    {
        var expectedSummary = new ClaimsSummary(104, 0, 0m, new Dictionary<string, int>());
        var repo = new FakeRepo(expectedSummary);
        using var cts = new CancellationTokenSource();
        var ct = cts.Token;

        var result = await Run(104, repo, ct);

        Assert.Equal(200, Status(result));
        var payload = SummaryFrom(result);
        Assert.Same(expectedSummary, payload);
        Assert.Equal(104L, payload.PolicyId);
        Assert.Equal(0, payload.ClaimCount);
        Assert.Equal(0m, payload.TotalAmount);
        Assert.Empty(payload.ByStatus);
        Assert.Equal(1, repo.GetClaimsSummaryCalls);
        Assert.Equal(104L, repo.LastPolicyId);
        Assert.Equal(ct, repo.LastCancellationToken);
    }

    [Fact]
    public async Task RepositoryReturnsNullReturns404()
    {
        var repo = new FakeRepo(null);
        using var cts = new CancellationTokenSource();
        var ct = cts.Token;

        var result = await Run(99999, repo, ct);

        Assert.Equal(404, Status(result));
        Assert.IsNotAssignableFrom<IValueHttpResult>(result);
        Assert.Equal(1, repo.GetClaimsSummaryCalls);
        Assert.Equal(99999L, repo.LastPolicyId);
        Assert.Equal(ct, repo.LastCancellationToken);
    }

    [Fact]
    public async Task RepositoryFailurePropagatesToCaller()
    {
        var repo = new FakeRepo(throwException: true);
        using var cts = new CancellationTokenSource();
        var ct = cts.Token;

        var ex = await Assert.ThrowsAsync<InvalidOperationException>(
            () => Run(101, repo, ct)
        );
        Assert.Equal("Repository failure", ex.Message);
        Assert.Equal(1, repo.GetClaimsSummaryCalls);
        Assert.Equal(101L, repo.LastPolicyId);
        Assert.Equal(ct, repo.LastCancellationToken);
    }

    [Fact]
    public async Task CancellationTokenIsPropagated()
    {
        var repo = new FakeRepo(new ClaimsSummary(101, 0, 0m, new Dictionary<string, int>()));
        using var cts = new CancellationTokenSource();
        cts.Cancel();
        var ct = cts.Token;

        var ex = await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => Run(101, repo, ct)
        );
        Assert.Equal(ct, ex.CancellationToken);
        Assert.Equal(1, repo.GetClaimsSummaryCalls);
        Assert.Equal(101L, repo.LastPolicyId);
        Assert.Equal(ct, repo.LastCancellationToken);
    }

    private static Task<IResult> Run(long id, FakeRepo repo, CancellationToken ct) =>
        ClaimSummaryEndpoint.GetAsync(id, repo, ct);

    private static int? Status(IResult result) =>
        Assert.IsAssignableFrom<IStatusCodeHttpResult>(result).StatusCode;

    private static ClaimsSummary SummaryFrom(IResult result) =>
        Assert.IsType<ClaimsSummary>(Assert.IsAssignableFrom<IValueHttpResult>(result).Value);

    private sealed class FakeRepo(ClaimsSummary? summary = null, bool throwException = false) : IClaimsRepository
    {
        public int GetClaimsSummaryCalls { get; private set; }
        public long? LastPolicyId { get; private set; }
        public CancellationToken LastCancellationToken { get; private set; }

        public Task<ClaimsSummary?> GetClaimsSummaryAsync(long policyId, CancellationToken ct)
        {
            GetClaimsSummaryCalls++;
            LastPolicyId = policyId;
            LastCancellationToken = ct;

            if (ct.IsCancellationRequested)
            {
                return Task.FromCanceled<ClaimsSummary?>(ct);
            }

            if (throwException)
            {
                throw new InvalidOperationException("Repository failure");
            }

            return Task.FromResult(summary);
        }

        public Task<Policy?> FindPolicyAsync(long id, CancellationToken ct) => throw new NotSupportedException();
        public Task<Claim?> FindClaimAsync(long id, CancellationToken ct) => throw new NotSupportedException();
        public Task<IReadOnlyList<Claim>> ListClaimsAsync(string? status, long? policyId, CancellationToken ct) => throw new NotSupportedException();
        public Task<Claim> CreateClaimAsync(long policyId, DateTime incidentDate, decimal amount, string description, CancellationToken ct) => throw new NotSupportedException();
        public Task<bool> IsHealthyAsync(CancellationToken ct) => throw new NotSupportedException();
    }
}