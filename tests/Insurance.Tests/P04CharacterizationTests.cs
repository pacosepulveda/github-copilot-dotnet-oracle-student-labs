using Insurance.Application;
using Xunit;

public class P04CharacterizationTests
{
    private static readonly Policy Sample = new(
        101, "POL-101", "CUSTOMER-A",
        new DateTime(2026, 1, 1),
        new DateTime(2026, 12, 31), "ACTIVE");

    [Theory]
    [InlineData(2026, 1, 1, 23, 59, 100, true)]
    [InlineData(2026, 12, 31, 23, 59, 100, true)]
    [InlineData(2026, 3, 1, 12, 0, 100, true)]
    [InlineData(2025, 12, 31, 12, 0, 100, false)]
    [InlineData(2027, 1, 1, 12, 0, 100, false)]
    [InlineData(2026, 3, 1, 12, 0, 0, false)]
    [InlineData(2026, 3, 1, 12, 0, -1, false)]
    public void BothLegacyMethodsFollowRegistrationRules(
        int year, int month, int day, int hour,
        int minute, int amount, bool expected)
    {
        var incidentDate = new DateTime(
            year, month, day, hour, minute, 0);

        Assert.Equal(expected,
            LegacyClaimValidator.CanRegisterClaim(
                Sample, incidentDate, amount));

        Assert.Equal(expected,
            LegacyClaimValidator.IsClaimValid(
                Sample, incidentDate, amount));
    }

    [Fact]
    public void BothLegacyMethodsRejectSuspendedPolicies()
    {
        var suspended = Sample with { Status = "SUSPENDED" };
        var incidentDate = new DateTime(2026, 3, 1);

        Assert.False(LegacyClaimValidator.CanRegisterClaim(
            suspended, incidentDate, 100m));

        Assert.False(LegacyClaimValidator.IsClaimValid(
            suspended, incidentDate, 100m));
    }
}