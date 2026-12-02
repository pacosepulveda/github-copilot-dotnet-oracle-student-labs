using Insurance.Api;
using Insurance.Application;
using Insurance.Tests.Fixtures;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

public class P05RegistrationTests
{
    private static readonly Policy Sample = new(102, "POL-102", "CUSTOMER-B",
        new DateTime(2026, 1, 1), new DateTime(2026, 6, 30), "ACTIVE");

    [Theory]
    [InlineData(2026, 3, 15, 12, 45)]
    [InlineData(2026, 1, 1, 15, 30)]
    [InlineData(2026, 6, 30, 0, 0)]
    [InlineData(2026, 6, 30, 15, 30)]
    public async Task ValidRegistrationReturns201AndCreatedClaim(
        int year, int month, int day, int hour, int minute)
    {
        var incidentDate = new DateTime(year, month, day, hour, minute, 0);
        var request = new RegisterClaimRequest(
            Sample.Id, incidentDate, 10m, "  Synthetic P05 claim  ");
        var repo = new P05FakeClaimsRepository(Sample);

        var result = await Run(request, repo);

        Assert.Equal(201, Status(result));

        var claim = Assert.IsType<Claim>(
            Assert.IsAssignableFrom<IValueHttpResult>(result).Value);
        Assert.Equal(9001L, claim.Id);
        Assert.Equal(Sample.Id, claim.PolicyId);
        Assert.Equal(incidentDate.Date, claim.IncidentDate);
        Assert.Equal(10m, claim.Amount);
        Assert.Equal("OPEN", claim.Status);
        Assert.Equal("Synthetic P05 claim", claim.Description);

        Assert.Equal(1, repo.CreateCalls);
        Assert.Equal<long?>(Sample.Id, repo.LastPolicyId);
        Assert.Equal<DateTime?>(incidentDate, repo.LastIncidentDate);
        Assert.Equal<decimal?>(10m, repo.LastAmount);
    }

    [Theory]
    [InlineData(2025, 12, 31, 23, 59)]
    [InlineData(2026, 7, 1, 0, 0)]
    public async Task DateOutsideCoverageReturns400WithoutCreatingClaim(
        int year, int month, int day, int hour, int minute)
    {
        var request = new RegisterClaimRequest(
            Sample.Id, new DateTime(year, month, day, hour, minute, 0), 10m, "Synthetic P05 claim");
        var repo = new P05FakeClaimsRepository(Sample);

        var result = await Run(request, repo);

        Assert.Equal(400, Status(result));
        Assert.Equal(0, repo.CreateCalls);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task NonPositiveAmountReturns400WithoutCreatingClaim(int amount)
    {
        var request = new RegisterClaimRequest(
            Sample.Id, new DateTime(2026, 3, 15), amount, "Synthetic P05 claim");
        var repo = new P05FakeClaimsRepository(Sample);

        var result = await Run(request, repo);

        Assert.Equal(400, Status(result));
        Assert.Equal(0, repo.CreateCalls);
    }

    [Fact]
    public async Task SuspendedPolicyReturns400WithoutCreatingClaim()
    {
        var request = new RegisterClaimRequest(
            Sample.Id, new DateTime(2026, 3, 15), 10m, "Synthetic P05 claim");
        var repo = new P05FakeClaimsRepository(Sample with { Status = "SUSPENDED" });

        var result = await Run(request, repo);

        Assert.Equal(400, Status(result));
        Assert.Equal(0, repo.CreateCalls);
    }

    private static Task<IResult> Run(RegisterClaimRequest request, P05FakeClaimsRepository repo) =>
        ClaimRegistrationEndpoint.RegisterAsync(request, repo,
            NullLoggerFactory.Instance, CancellationToken.None);

    private static int? Status(IResult result) =>
        Assert.IsAssignableFrom<IStatusCodeHttpResult>(result).StatusCode;
}
