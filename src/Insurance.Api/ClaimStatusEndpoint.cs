using Insurance.Application;

namespace Insurance.Api;

public sealed record UpdateClaimStatusRequest(string? Status, string? Reason);

public static class ClaimStatusEndpoint
{
    public static async Task<IResult> UpdateAsync(
        long id,
        UpdateClaimStatusRequest request,
        HttpContext context,
        ClaimStatusService service,
        ILoggerFactory loggerFactory,
        CancellationToken ct)
    {
        var identities = context.Request.Headers["X-Lab-Identity"];
        if (identities.Count != 1 ||
            (identities[0] != "CUSTOMER-A" && identities[0] != "CUSTOMER-B"))
        {
            return Results.Unauthorized();
        }

        try
        {
            var result = await service.TransitionAsync(
                id,
                identities[0]!,
                request.Status,
                request.Reason,
                ct);

            return result switch
            {
                ClaimStatusResult.Updated => Results.NoContent(),
                ClaimStatusResult.InvalidRequest => Results.BadRequest("Invalid status or reason."),
                ClaimStatusResult.NotFound => Results.NotFound(),
                ClaimStatusResult.Conflict => Results.Conflict(),
                _ => throw new InvalidOperationException("Unknown claim status result.")
            };
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            loggerFactory.CreateLogger("P07ClaimStatus").LogError(
                "Claim status update failed: {ErrorType}", ex.GetType().Name);
            return Results.Problem("An unexpected error occurred while updating the claim status.");
        }
    }
}
