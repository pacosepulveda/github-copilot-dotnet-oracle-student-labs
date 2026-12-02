using Insurance.Application;
using System.Text;

namespace Insurance.Api;

public sealed record RegisterClaimRequest(long PolicyId, DateTime IncidentDate, decimal Amount, string? Description);

public static class ClaimRegistrationEndpoint
{
    public static async Task<IResult> RegisterAsync(RegisterClaimRequest request, IClaimsRepository repo,
        ILoggerFactory loggerFactory, CancellationToken ct)
    {
        if (request.PolicyId <= 0 || request.IncidentDate == default ||
            request.Amount <= 0 || request.Amount > 9999999999.99m ||
            decimal.Round(request.Amount, 2) != request.Amount ||
            string.IsNullOrWhiteSpace(request.Description) ||
            Encoding.UTF8.GetByteCount(request.Description.Trim()) > 200)
        {
            // Return a BadRequest response with a message explaining
            // that the claim request contains invalid data.
            return Results.BadRequest("Invalid claim registration request.");
        }

        try
        {
            var policy = await repo.FindPolicyAsync(request.PolicyId, ct);
            if (policy is null)
            {
                // TODO P01: a missing policy must return HTTP 404.
                return Results.NotFound();
            }

            // TODO P01: use your completed ClaimValidationService method here.
            if (request.IncidentDate > policy.ActiveTo ||
                !ClaimValidationService.CanRegisterClaim(policy, request.IncidentDate, request.Amount))
            {
                // TODO P01: a claim outside active coverage must return HTTP 400.
                return Results.BadRequest("Claim is outside active coverage.");
            }

            var claim = await repo.CreateClaimAsync(request.PolicyId, request.IncidentDate,
                request.Amount, request.Description.Trim(), ct);

            // TODO P01: return HTTP 201 with the claim and Location /claims/{id}.
            return Results.Created($"/claims/{claim.Id}", claim);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            loggerFactory.CreateLogger("ClaimRegistration").LogError(
                "Claim registration failed: {ErrorType}", ex.GetType().Name);
            // TODO P01: return generic HTTP 500 Problem Details, never exception details.
            return Results.Problem("An unexpected error occurred.", statusCode: 500);
        }
    }
}
