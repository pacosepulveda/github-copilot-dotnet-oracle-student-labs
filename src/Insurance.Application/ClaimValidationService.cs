namespace Insurance.Application;

public static class ClaimValidationService
{
    public static bool CanRegisterClaim(Policy policy, DateTime incidentDate, decimal amount)
    {
        // A claim requires an amount greater than zero.
        // Reuse the existing CoverageRules.IsCovered method
        // to validate policy status and inclusive coverage dates.
        // Do not duplicate existing business logic.
        return amount > 0 && CoverageRules.IsCovered(policy, incidentDate);
    }
}
