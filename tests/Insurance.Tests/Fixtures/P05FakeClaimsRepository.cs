using Insurance.Application;

namespace Insurance.Tests.Fixtures;

// A controlled test double: no SQL, no Oracle, no business-rule implementation.
public sealed class P05FakeClaimsRepository(Policy? policy) : IClaimsRepository
{
    public int LookupCalls { get; private set; }
    public int CreateCalls { get; private set; }
    public long? LastPolicyId { get; private set; }
    public DateTime? LastIncidentDate { get; private set; }
    public decimal? LastAmount { get; private set; }

    public Task<Policy?> FindPolicyAsync(long id, CancellationToken ct)
    {
        LookupCalls++;
        return Task.FromResult(policy?.Id == id ? policy : null);
    }

    public Task<Claim> CreateClaimAsync(long policyId, DateTime incidentDate,
        decimal amount, string description, CancellationToken ct)
    {
        CreateCalls++;
        LastPolicyId = policyId;
        LastIncidentDate = incidentDate;
        LastAmount = amount;
        return Task.FromResult(new Claim(9001, policyId, incidentDate.Date,
            new DateTime(2026, 7, 1), amount, "OPEN", description));
    }

    public Task<Claim?> FindClaimAsync(long id, CancellationToken ct) => throw new NotSupportedException();
    public Task<IReadOnlyList<Claim>> ListClaimsAsync(string? status, long? policyId, CancellationToken ct) => throw new NotSupportedException();
    public Task<bool> IsHealthyAsync(CancellationToken ct) => throw new NotSupportedException();
    public Task<ClaimsSummary?> GetClaimsSummaryAsync(long policyId, CancellationToken ct) => throw new NotSupportedException();
}
