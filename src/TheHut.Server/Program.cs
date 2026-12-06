using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.StaticFiles;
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

// Ensure all Blazor WASM asset types (.wasm, .dat, .blat, .webmanifest) serve cleanly directly from wwwroot
var contentTypes = new FileExtensionContentTypeProvider();
contentTypes.Mappings[".wasm"] = "application/wasm";
contentTypes.Mappings[".dat"] = "application/octet-stream";
contentTypes.Mappings[".blat"] = "application/octet-stream";
contentTypes.Mappings[".dll"] = "application/octet-stream";
contentTypes.Mappings[".pdb"] = "application/octet-stream";
contentTypes.Mappings[".webmanifest"] = "application/manifest+json";
contentTypes.Mappings[".mjs"] = "text/javascript";

app.UseDefaultFiles();
app.UseStaticFiles(new StaticFileOptions
{
    ContentTypeProvider = contentTypes,
    ServeUnknownFileTypes = true,
    OnPrepareResponse = ctx =>
    {
        if (ctx.File.Name.Equals("index.html", StringComparison.OrdinalIgnoreCase))
        {
            ctx.Context.Response.Headers.CacheControl = "no-cache, no-store, must-revalidate";
        }
    }
});

app.UseRouting();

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
