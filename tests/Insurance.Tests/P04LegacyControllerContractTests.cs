using Insurance.Tests.Fixtures;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Xunit;

public class P04LegacyControllerContractTests
{
    [Fact]
    public void StatusActionReturnsOkWithReadyPayload()
    {
        object result = new LegacyClaimController().GetStatus();

        var mvcResult = result switch
        {
            IActionResult actionResult => actionResult,
            IConvertToActionResult convertible => convertible.Convert(),
            _ => throw new InvalidOperationException(
                "Controller returned an unsupported action result.")
        };

        var response = Assert.IsAssignableFrom<ObjectResult>(mvcResult);

        Assert.Equal(200, response.StatusCode);
        Assert.Equal(
            new LegacyClaimStatusResponse("ready"),
            Assert.IsType<LegacyClaimStatusResponse>(response.Value));
    }
}