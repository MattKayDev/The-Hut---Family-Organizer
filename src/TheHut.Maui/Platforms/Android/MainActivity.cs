using Android.App;
using Android.Content.PM;
using Android.OS;
using Android.Views;
using AndroidX.Activity;
using AndroidX.Core.View;

namespace TheHut.Maui;

[Activity(
    Theme = "@style/Maui.SplashTheme",
    MainLauncher = true,
    ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
public class MainActivity : MauiAppCompatActivity
{
    private bool _kioskEnabled = true;

    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);

        ApplyKeepScreenOn(true);
        ApplyKioskMode(_kioskEnabled);

        OnBackPressedDispatcher.AddCallback(this, new KioskBackCallback(this));
    }

    public override void OnWindowFocusChanged(bool hasFocus)
    {
        base.OnWindowFocusChanged(hasFocus);
        if (hasFocus && _kioskEnabled)
        {
            ApplyKioskMode(true);
        }
    }

    public void ApplyKeepScreenOn(bool keepOn)
    {
        if (Window is null) return;
        if (keepOn)
            Window.AddFlags(WindowManagerFlags.KeepScreenOn);
        else
            Window.ClearFlags(WindowManagerFlags.KeepScreenOn);
    }

    public void ApplyKioskMode(bool enabled)
    {
        _kioskEnabled = enabled;
        if (Window is null) return;

        WindowCompat.SetDecorFitsSystemWindows(Window, !enabled);
        var controller = WindowCompat.GetInsetsController(Window, Window.DecorView);
        if (controller is not null)
        {
            if (enabled)
            {
                controller.SystemBarsBehavior = WindowInsetsControllerCompat.BehaviorShowTransientBarsBySwipe;
                controller.Hide(WindowInsetsCompat.Type.SystemBars());
            }
            else
            {
                controller.Show(WindowInsetsCompat.Type.SystemBars());
            }
        }
    }

    private sealed class KioskBackCallback(MainActivity activity) : OnBackPressedCallback(true)
    {
        public override void HandleOnBackPressed()
        {
            // When Kiosk Mode is enabled, block accidental Back button exits
            if (!activity._kioskEnabled)
            {
                Enabled = false;
                activity.OnBackPressedDispatcher.OnBackPressed();
                Enabled = true;
            }
        }
    }
}
