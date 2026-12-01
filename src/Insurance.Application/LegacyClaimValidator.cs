namespace Insurance.Application;

public static class LegacyClaimValidator
{
    public static bool CanRegisterClaim(
        Policy policy, DateTime incidentDate, decimal amount) =>
        amount > 0 &&
        policy.Status == "ACTIVE" &&
        incidentDate.Date >= policy.ActiveFrom.Date &&
        incidentDate.Date <= policy.ActiveTo.Date;

    public static bool IsClaimValid(
        Policy policy, DateTime incidentDate, decimal amount) =>
        amount > 0 &&
        policy.Status == "ACTIVE" &&
        incidentDate.Date >= policy.ActiveFrom.Date &&
        incidentDate.Date <= policy.ActiveTo.Date;
}