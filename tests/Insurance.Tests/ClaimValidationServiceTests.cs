using Insurance.Application;
using Xunit;

public class ClaimValidationServiceTests
{
    private static readonly Policy Sample = new(
        101, "POL-101", "CUSTOMER-A",
        new DateTime(2026, 1, 1), new DateTime(2026, 12, 31), "ACTIVE");

    [Theory]
    [InlineData(2026, 1, 1, 1, true)]
    [InlineData(2026, 12, 31, 1, true)]
    [InlineData(2025, 12, 31, 1, false)]
    [InlineData(2027, 1, 1, 1, false)]
    [InlineData(2026, 3, 1, 0, false)]
    [InlineData(2026, 3, 1, -1, false)]
    [InlineData(2026, 3, 1, 1, true)]
    public void RegistrationFollowsCoverageAndAmountRules(
        int year, int month, int day, int amount, bool expected)
    {
        Assert.Equal(expected, ClaimValidationService.CanRegisterClaim(
            Sample, new DateTime(year, month, day), amount));
    }

    [Fact]
    public void SuspendedPolicyCannotRegisterClaim()
    {
        Assert.False(ClaimValidationService.CanRegisterClaim(
            Sample with { Status = "SUSPENDED" }, new DateTime(2026, 3, 1), 100m));
    }
}
