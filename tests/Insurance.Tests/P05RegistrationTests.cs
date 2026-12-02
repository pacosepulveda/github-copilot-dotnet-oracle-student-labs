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

    private static readonly RegisterClaimRequest Request = new(
        102, new DateTime(2026, 6, 30, 15, 30, 0), 10m, "Synthetic P05 claim");

    [Fact]
    public async Task RegistrationDoesNotReturnServerError()
    {
        var repo = new P05FakeClaimsRepository(Sample);
        var result = await Run(Request, repo);

        // Starter assertion: review what this actually proves.
        Assert.NotEqual(500, Status(result));
    }

    private static Task<IResult> Run(RegisterClaimRequest request, P05FakeClaimsRepository repo) =>
        ClaimRegistrationEndpoint.RegisterAsync(request, repo,
            NullLoggerFactory.Instance, CancellationToken.None);

    private static int? Status(IResult result) =>
        Assert.IsAssignableFrom<IStatusCodeHttpResult>(result).StatusCode;
}
