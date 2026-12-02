using Insurance.Application;
using Insurance.Api;
using Insurance.Infrastructure;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOpenApi();
builder.Services.AddSingleton<IClaimsRepository>(_ => new OracleClaimsRepository(LabConnection.FromEnvironment()));
var p07Lab = builder.Environment.IsEnvironment("P07Lab");
if (p07Lab)
{
    if (Environment.GetEnvironmentVariable("P07_LAB_ENABLED") != "1")
        throw new InvalidOperationException("P07Lab requires explicit local opt-in.");
    builder.WebHost.ConfigureKestrel(options => options.ListenLocalhost(18087));
    builder.Services.AddSingleton<ClaimStatusService>();
    builder.Services.AddSingleton<IClaimStatusRepository>(services =>
        (IClaimStatusRepository)services.GetRequiredService<IClaimsRepository>());
}
// P06: explicit, loopback-only teaching mode. Never expose or forward its port.
var p06Lab = builder.Environment.IsEnvironment("P06Lab");
if (p06Lab)
{
    if (Environment.GetEnvironmentVariable("P06_LAB_ENABLED") != "1")
        throw new InvalidOperationException("P06Lab requires explicit local opt-in.");
    builder.WebHost.ConfigureKestrel(options => options.ListenLocalhost(18086));
    if (string.IsNullOrWhiteSpace(builder.Configuration["P06Lab:ExampleToken"]))
        throw new InvalidOperationException("Missing P06 example configuration.");
    builder.Services.AddSingleton(_ => new P06ClaimsQuery(LabConnection.FromEnvironment()));
}
var app = builder.Build();
if (p07Lab)
{
    app.MapGet("/health", async (IClaimsRepository repo, CancellationToken ct) =>
    {
        try
        {
            return await repo.IsHealthyAsync(ct)
                ? Results.Ok(new { status = "healthy", database = "oracle", mode = "P07Lab" })
                : Results.StatusCode(503);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            return Results.StatusCode(503);
        }
    });
    app.MapPatch("/claims/{id:long}/status", ClaimStatusEndpoint.UpdateAsync)
        .Produces(204)
        .Produces(400)
        .Produces(401)
        .Produces(404)
        .Produces(409)
        .ProducesProblem(500);
    app.Run();
    return;
}
if (p06Lab)
{
    app.MapGet("/health", async (IClaimsRepository repo, CancellationToken ct) =>
    {
        try
        {
            return await repo.IsHealthyAsync(ct)
                ? Results.Ok(new { status = "healthy", database = "oracle", mode = "P06Lab" })
                : Results.StatusCode(503);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            return Results.StatusCode(503);
        }
    });
    app.MapGet("/lab/p06/policies/{policyId:long}/claims", P06LabEndpoints.ListAsync);
    app.Run();
    return;
}
app.MapOpenApi();
app.MapGet("/health", async (IClaimsRepository repo, CancellationToken ct) =>
{
    try { return await repo.IsHealthyAsync(ct) ? Results.Ok(new { status = "healthy", database = "oracle" }) : Results.StatusCode(503); }
    catch (Exception ex) when (ex is not OperationCanceledException) { return Results.StatusCode(503); }
});
app.MapGet("/policies/{id:long}", async (long id, IClaimsRepository repo, CancellationToken ct) =>
{
    var result = await repo.FindPolicyAsync(id, ct);
    return result is null ? Results.NotFound() : Results.Ok(result);
});
app.MapGet("/claims/{id:long}", async (long id, IClaimsRepository repo, CancellationToken ct) =>
{
    var result = await repo.FindClaimAsync(id, ct);
    return result is null ? Results.NotFound() : Results.Ok(result);
});
app.MapGet("/claims", ClaimListEndpoint.ListAsync)
    .Produces<IReadOnlyList<Claim>>(200)
    .Produces(400);
app.MapPost("/claims", ClaimRegistrationEndpoint.RegisterAsync)
    .Produces<Claim>(201)
    .Produces(400)
    .Produces(404)
    .ProducesProblem(500);
app.MapGet("/policies/{id:long}/claims/summary", ClaimSummaryEndpoint.GetAsync)
    .Produces<ClaimsSummary>(200)
    .Produces(404);
app.Run();
