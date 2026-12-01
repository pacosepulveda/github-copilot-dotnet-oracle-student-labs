using Insurance.Application;

namespace Insurance.Api;

public static class ClaimListEndpoint
{
    private static readonly HashSet<string> AllowedStatuses = new(StringComparer.Ordinal)
    {
        "OPEN",
        "IN_REVIEW",
        "APPROVED",
        "REJECTED"
    };

    public static async Task<IResult> ListAsync(string? status, long? policyId, IClaimsRepository repo, CancellationToken ct)
    {
        if (policyId.HasValue && policyId.Value <= 0)
        {
            return Results.BadRequest("Invalid policyId filter.");
        }

        string? normalizedStatus = null;
        if (status is not null)
        {
            normalizedStatus = status.Trim().ToUpperInvariant();
            if (!AllowedStatuses.Contains(normalizedStatus))
            {
                return Results.BadRequest("Invalid status filter.");
            }
        }

        var claims = await repo.ListClaimsAsync(normalizedStatus, policyId, ct);
        return Results.Ok(claims);
    }
}