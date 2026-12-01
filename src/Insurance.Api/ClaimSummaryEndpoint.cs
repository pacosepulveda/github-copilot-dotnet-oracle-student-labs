using Insurance.Application;

namespace Insurance.Api;

public static class ClaimSummaryEndpoint
{
    /// <summary>
    /// Retrieves a summary of claims for a specified policy.
    /// </summary>
    /// <param name="id">The policy identifier.</param>
    /// <param name="repo">The repository responsible for retrieving the claims summary.</param>
    /// <param name="ct">A cancellation token to cancel the operation.</param>
    /// <returns>
    /// An HTTP result that is:
    /// - 200 OK with a <see cref="ClaimsSummary"/> containing the total claim count,
    ///   total amount, and breakdown by status. The summary is returned even if the policy
    ///   has no claims (count and amount are zero, status breakdown is empty).
    /// - 404 Not Found if the specified policy does not exist (repository returns null).
    /// The cancellation token is propagated to the repository operation.
    /// </returns>
    public static async Task<IResult> GetAsync(long id, IClaimsRepository repo, CancellationToken ct)
    {
        var summary = await repo.GetClaimsSummaryAsync(id, ct);
        return summary is null ? Results.NotFound() : Results.Ok(summary);
    }
}