using TheHut.Shared.Abstractions;

namespace TheHut.Maui.Services;

public class MauiKioskModeService : IKioskModeService
{
#if ANDROID
    public bool IsSupported => true;
#else
    public bool IsSupported => false;
#endif

    public bool IsKioskEnabled { get; private set; } = true;

    public Task SetKioskModeAsync(bool enabled)
    {
        IsKioskEnabled = enabled;
#if ANDROID
        MainThread.BeginInvokeOnMainThread(() =>
        {
            if (Platform.CurrentActivity is MainActivity activity)
            {
                activity.ApplyKioskMode(enabled);
            }
        });
#endif
        return Task.CompletedTask;
    }

    public Task SetKeepScreenOnAsync(bool keepOn)
    {
#if ANDROID
        MainThread.BeginInvokeOnMainThread(() =>
        {
            if (Platform.CurrentActivity is MainActivity activity)
            {
                activity.ApplyKeepScreenOn(keepOn);
            }
        });
#endif
        return Task.CompletedTask;
    }
}
