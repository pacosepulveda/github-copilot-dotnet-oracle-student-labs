using Insurance.Application;
using Xunit;

public class CoverageTests
{
    private static readonly Policy Sample = new(101, "POL-101", "CUSTOMER-A", new(2026,1,1), new(2026,12,31), "ACTIVE");

    [Theory]
    [InlineData(2026,1,1,true)]
    [InlineData(2026,12,31,true)]
    [InlineData(2027,1,1,false)]
    public void CoverageIncludesBoundary(int year, int month, int day, bool expected) =>
        Assert.Equal(expected, CoverageRules.IsCovered(Sample, new DateTime(year,month,day)));

    [Fact]
    public void SuspendedPolicyIsNotCovered() =>
        Assert.False(CoverageRules.IsCovered(Sample with { Status = "SUSPENDED" }, new DateTime(2026,3,1)));
}
