using Microsoft.AspNetCore.SignalR;
using TheHut.Server.Hubs;
using TheHut.Server.Services;
using TheHut.Shared.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSignalR(o => o.MaximumReceiveMessageSize = 10 * 1024 * 1024);
builder.Services.AddSingleton<SqliteHouseholdRepository>();
builder.Services.AddHttpClient();
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyHeader().AllowAnyMethod().SetIsOriginAllowed(_ => true).AllowCredentials());
});

var app = builder.Build();

app.UseCors();
app.UseStaticFiles();
app.UseRouting();
app.MapStaticAssets();

app.MapGet("/health", () => Results.Ok(new
{
    status = "healthy",
    service = "The Hut - Family Organizer",
    utc = DateTime.UtcNow
}));

app.MapGet("/api/household/snapshot", async (SqliteHouseholdRepository repo, string? household) =>
{
    var snap = await repo.GetSnapshotAsync(string.IsNullOrWhiteSpace(household) ? "default" : household);
    return Results.Ok(snap);
});

app.MapPut("/api/household/snapshot", async (
    HutStateSnapshot snapshot,
    SqliteHouseholdRepository repo,
    IHubContext<HutSyncHub> hub,
    string? household) =>
{
    var key = string.IsNullOrWhiteSpace(household) ? "default" : household;
    await repo.SaveSnapshotAsync(snapshot, key);
    await hub.Clients.Group(key).SendAsync("SnapshotUpdated");
    return Results.Ok(new { saved = true, utc = DateTime.UtcNow });
});

app.MapPost("/api/household/reset-demo", async (
    SqliteHouseholdRepository repo,
    IHubContext<HutSyncHub> hub,
    string? household) =>
{
    var key = string.IsNullOrWhiteSpace(household) ? "default" : household;
    var demo = await repo.ResetToDemoAsync(key);
    await hub.Clients.Group(key).SendAsync("SnapshotUpdated");
    return Results.Ok(demo);
});

app.MapHub<HutSyncHub>("/hubs/hut");
app.MapFallbackToFile("index.html");

app.Run();
