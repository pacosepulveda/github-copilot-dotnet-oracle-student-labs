using Insurance.Application;
using Insurance.Api;
using Insurance.Infrastructure;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOpenApi();
builder.Services.AddSingleton<IClaimsRepository>(_ => new OracleClaimsRepository(LabConnection.FromEnvironment()));
var app = builder.Build();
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
app.MapGet("/claims", async (IClaimsRepository repo, CancellationToken ct) => Results.Ok(await repo.ListClaimsAsync(ct)));
app.MapPost("/claims", ClaimRegistrationEndpoint.RegisterAsync)
    .Produces<Claim>(201)
    .Produces(400)
    .Produces(404)
    .ProducesProblem(500);
app.Run();
