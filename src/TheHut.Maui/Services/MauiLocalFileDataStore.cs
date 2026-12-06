using System.Text.Json;
using TheHut.Shared.Abstractions;
using TheHut.Shared.Models;
using TheHut.Shared.Services;

namespace TheHut.Maui.Services;

public class MauiLocalFileDataStore : IHutDataStore
{
    private readonly string _filePath = Path.Combine(FileSystem.AppDataDirectory, "thehut-state-v1.json");
    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true
    };

    private HutStateSnapshot? _cache;

    public bool IsStandaloneMode => true;
    public event Action? OnStateChanged;

    public async Task<HutStateSnapshot> GetSnapshotAsync()
    {
        if (_cache is not null) return _cache;

        try
        {
            if (File.Exists(_filePath))
            {
                var raw = await File.ReadAllTextAsync(_filePath);
                var parsed = JsonSerializer.Deserialize<HutStateSnapshot>(raw, _jsonOptions);
                if (parsed is not null)
                {
                    _cache = parsed;
                    return _cache;
                }
            }
        }
        catch
        {
            // Fall back to fresh snapshot
        }

        _cache = DemoDataFactory.CreateDemoSnapshot();
        await SaveSnapshotAsync(_cache);
        return _cache;
    }

    public async Task SaveSnapshotAsync(HutStateSnapshot snapshot)
    {
        _cache = snapshot;
        var json = JsonSerializer.Serialize(snapshot, _jsonOptions);
        await File.WriteAllTextAsync(_filePath, json);
        OnStateChanged?.Invoke();
    }

    public async Task ResetToDemoDataAsync()
    {
        var demo = DemoDataFactory.CreateDemoSnapshot();
        await SaveSnapshotAsync(demo);
    }

    public async Task<string> ExportJsonAsync()
    {
        var snap = await GetSnapshotAsync();
        return JsonSerializer.Serialize(snap, _jsonOptions);
    }

    public async Task ImportJsonAsync(string json)
    {
        var parsed = JsonSerializer.Deserialize<HutStateSnapshot>(json, _jsonOptions)
            ?? throw new InvalidOperationException("Invalid backup JSON file.");
        await SaveSnapshotAsync(parsed);
    }
}
