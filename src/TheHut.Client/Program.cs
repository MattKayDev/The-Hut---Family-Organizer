using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using TheHut.Client;
using TheHut.Shared.Abstractions;
using TheHut.UI.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });
builder.Services.AddScoped<IHutDataStore, HybridAutoDataStore>();
builder.Services.AddSingleton<IKioskModeService, NoOpKioskModeService>();
builder.Services.AddScoped<HutAppState>();

await builder.Build().RunAsync();
