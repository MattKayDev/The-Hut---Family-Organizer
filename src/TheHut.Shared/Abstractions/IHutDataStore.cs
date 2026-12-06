using TheHut.Shared.Models;

namespace TheHut.Shared.Abstractions;

public interface IHutDataStore
{
    bool IsStandaloneMode { get; }
    event Action? OnStateChanged;

    Task<HutStateSnapshot> GetSnapshotAsync();
    Task SaveSnapshotAsync(HutStateSnapshot snapshot);
    Task ResetToDemoDataAsync();
    Task<string> ExportJsonAsync();
    Task ImportJsonAsync(string json);
}
