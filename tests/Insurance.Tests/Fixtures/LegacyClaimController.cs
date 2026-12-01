using Microsoft.AspNetCore.Mvc;

namespace Insurance.Tests.Fixtures;

public sealed record LegacyClaimStatusResponse(string Status);

public sealed class LegacyClaimController : ControllerBase
{
    // Traditional MVC action convention: IActionResult with a ControllerBase helper.
    public IActionResult GetStatus() =>
        Ok(new LegacyClaimStatusResponse("ready"));
}