namespace Insurance.Application;

public static class LegacyClaimValidator
{
    public static bool CanRegisterClaim(
        Policy policy, DateTime incidentDate, decimal amount) =>
        ClaimValidationService.CanRegisterClaim(policy, incidentDate, amount);

    public static bool IsClaimValid(
        Policy policy, DateTime incidentDate, decimal amount) =>
        ClaimValidationService.CanRegisterClaim(policy, incidentDate, amount);
}