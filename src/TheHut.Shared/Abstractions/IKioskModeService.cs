namespace TheHut.Shared.Abstractions;

public interface IKioskModeService
{
    bool IsSupported { get; }
    bool IsKioskEnabled { get; }
    Task SetKioskModeAsync(bool enabled);
    Task SetKeepScreenOnAsync(bool keepOn);
}

public class NoOpKioskModeService : IKioskModeService
{
    public bool IsSupported => false;
    public bool IsKioskEnabled => false;
    public Task SetKioskModeAsync(bool enabled) => Task.CompletedTask;
    public Task SetKeepScreenOnAsync(bool keepOn) => Task.CompletedTask;
}
