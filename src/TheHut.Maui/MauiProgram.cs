using Microsoft.Extensions.Logging;
using TheHut.Maui.Services;
using TheHut.Shared.Abstractions;
using TheHut.UI.Services;

namespace TheHut.Maui;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
            });

        builder.Services.AddMauiBlazorWebView();
        builder.Services.AddScoped(_ => new HttpClient());
        builder.Services.AddSingleton<IHutDataStore, MauiLocalFileDataStore>();
        builder.Services.AddSingleton<IKioskModeService, MauiKioskModeService>();
        builder.Services.AddScoped<HutAppState>();

#if DEBUG
        builder.Services.AddBlazorWebViewDeveloperTools();
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
