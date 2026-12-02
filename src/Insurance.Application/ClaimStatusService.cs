using System.Text;

namespace Insurance.Application;

public enum ClaimStatusResult
{
    Updated,
    InvalidRequest,
    NotFound,
    Conflict
}

public static class ClaimStatusRules
{
    private static readonly HashSet<string> RecognizedStatuses = new(StringComparer.Ordinal)
    {
        "OPEN",
        "IN_REVIEW",
        "APPROVED",
        "REJECTED"
    };

    public static bool TryNormalizeTarget(string? status, out string normalized)
    {
        normalized = status?.Trim().ToUpperInvariant() ?? string.Empty;
        return RecognizedStatuses.Contains(normalized);
    }

    public static bool IsValidReason(string targetStatus, string? reason)
    {
        if (CountCharacters(reason) > 200)
        {
            return false;
        }

        return targetStatus != "REJECTED" || !string.IsNullOrWhiteSpace(reason);
    }

    public static bool IsAllowedTransition(string currentStatus, string targetStatus) =>
        (currentStatus, targetStatus) switch
        {
            ("OPEN", "IN_REVIEW") => true,
            ("IN_REVIEW", "APPROVED" or "REJECTED") => true,
            _ => false
        };

    private static int CountCharacters(string? value)
    {
        if (value is null)
        {
            return 0;
        }

        var count = 0;
        foreach (var _ in value.EnumerateRunes())
        {
            count++;
        }

        return count;
    }
}

public sealed class ClaimStatusService(
    IClaimsRepository claimsRepository,
    IClaimStatusRepository statusRepository)
{
    public async Task<ClaimStatusResult> TransitionAsync(
        long claimId,
        string customerRef,
        string? requestedStatus,
        string? reason,
        CancellationToken ct)
    {
        if (!ClaimStatusRules.TryNormalizeTarget(requestedStatus, out var targetStatus) ||
            !ClaimStatusRules.IsValidReason(targetStatus, reason))
        {
            return ClaimStatusResult.InvalidRequest;
        }

        var claim = await claimsRepository.FindClaimAsync(claimId, ct);
        if (claim is null)
        {
            return ClaimStatusResult.NotFound;
        }

        var policy = await claimsRepository.FindPolicyAsync(claim.PolicyId, ct);
        if (policy is null ||
            !string.Equals(policy.CustomerRef, customerRef, StringComparison.Ordinal))
        {
            return ClaimStatusResult.NotFound;
        }

        if (!ClaimStatusRules.IsAllowedTransition(claim.Status, targetStatus))
        {
            return ClaimStatusResult.Conflict;
        }

        var outcome = await statusRepository.TransitionStatusAsync(
            claimId,
            customerRef,
            claim.Status,
            targetStatus,
            reason,
            ct);

        return outcome switch
        {
            ClaimStatusWriteOutcome.Updated => ClaimStatusResult.Updated,
            ClaimStatusWriteOutcome.NotFoundOrNotOwned => ClaimStatusResult.NotFound,
            ClaimStatusWriteOutcome.StatusConflict => ClaimStatusResult.Conflict,
            _ => throw new InvalidOperationException("Unknown claim status write outcome.")
        };
    }
}
