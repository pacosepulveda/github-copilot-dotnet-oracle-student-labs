using Microsoft.AspNetCore.Mvc;

namespace Insurance.Tests.Fixtures;

public sealed record LegacyClaimStatusResponse(string Status);

public sealed class LegacyClaimController : ControllerBase
{
    public ActionResult<LegacyClaimStatusResponse> GetStatus() =>
        Ok(new LegacyClaimStatusResponse("ready"));
}