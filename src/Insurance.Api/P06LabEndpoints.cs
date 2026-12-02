using Insurance.Application;
using Insurance.Infrastructure;

namespace Insurance.Api;

public sealed record P06ClaimResponse(
    long Id,
    long PolicyId,
    DateTime IncidentDate,
    decimal Amount,
    string Status);

// Isolated fictional training scenario. Identity header is not real authentication.
public static class P06LabEndpoints
{
    public static async Task<IResult> ListAsync(
        long policyId, string? status, string? search, HttpContext context,
        IClaimsRepository repo, P06ClaimsQuery query, ILoggerFactory loggerFactory,
        CancellationToken ct)
    {
        var identities = context.Request.Headers["X-Lab-Identity"];
        if (identities.Count != 1 ||
            (identities[0] != "CUSTOMER-A" && identities[0] != "CUSTOMER-B"))
            return Results.Unauthorized();

        try
        {
            var policy = await repo.FindPolicyAsync(policyId, ct);
            if (policy is null ||
                !string.Equals(policy.CustomerRef, identities[0], StringComparison.Ordinal))
                return Results.NotFound();

            var normalizedStatus = status?.Trim().ToUpperInvariant();
            if (normalizedStatus is not null &&
                normalizedStatus is not ("OPEN" or "IN_REVIEW" or "APPROVED" or "REJECTED"))
                return Results.BadRequest();

            var claims = await query.ListAsync(policyId, normalizedStatus, search, ct);
            var response = claims
                .Select(claim => new P06ClaimResponse(
                    claim.Id,
                    claim.PolicyId,
                    claim.IncidentDate,
                    claim.Amount,
                    claim.Status))
                .ToArray();

            return Results.Ok(response);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            loggerFactory.CreateLogger("P06Lab").LogError(
                "Lab query failed: {ErrorType}", ex.GetType().Name);
            return Results.Problem("An unexpected error occurred while processing the query.");
        }
    }
}
