namespace Insurance.Application;

public sealed record Policy(long Id, string Number, string CustomerRef, DateTime ActiveFrom, DateTime ActiveTo, string Status);
public sealed record Claim(long Id, long PolicyId, DateTime IncidentDate, DateTime ReportedAt, decimal Amount, string Status, string Description);
public sealed record ClaimsSummary(long PolicyId, int ClaimCount, decimal TotalAmount, IReadOnlyDictionary<string, int> ByStatus);
public interface IClaimsRepository
{
    Task<Policy?> FindPolicyAsync(long id, CancellationToken ct);
    Task<Claim?> FindClaimAsync(long id, CancellationToken ct);
    Task<IReadOnlyList<Claim>> ListClaimsAsync(string? status, long? policyId, CancellationToken ct);
    Task<Claim> CreateClaimAsync(long policyId, DateTime incidentDate, decimal amount, string description, CancellationToken ct);
    Task<bool> IsHealthyAsync(CancellationToken ct);
    Task<ClaimsSummary?> GetClaimsSummaryAsync(long policyId, CancellationToken ct);
}

public enum ClaimStatusWriteOutcome
{
    Updated,
    NotFoundOrNotOwned,
    StatusConflict
}

public interface IClaimStatusRepository
{
    Task<ClaimStatusWriteOutcome> TransitionStatusAsync(
        long claimId,
        string customerRef,
        string expectedStatus,
        string targetStatus,
        string? reason,
        CancellationToken ct);
}

public static class CoverageRules
{
    public static bool IsCovered(Policy policy, DateTime incidentDate)
    {
        bool isPolicyActive = policy.Status == "ACTIVE";
        bool isIncidentDateWithinCoveragePeriod =
            incidentDate.Date >= policy.ActiveFrom.Date &&
            incidentDate.Date <= policy.ActiveTo.Date;

        return isPolicyActive && isIncidentDateWithinCoveragePeriod;
    }
}
