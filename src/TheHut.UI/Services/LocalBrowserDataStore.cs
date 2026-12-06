using System.Text.Json;
using Microsoft.JSInterop;
using TheHut.Shared.Abstractions;
using TheHut.Shared.Models;
using TheHut.Shared.Services;

namespace TheHut.UI.Services;

public class LocalBrowserDataStore : IHutDataStore
{
    private const string StorageKey = "thehut_state_v1";
    private readonly IJSRuntime _js;
    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true
    };

    private HutStateSnapshot? _cache;

    public LocalBrowserDataStore(IJSRuntime js)
    {
        _js = js;
    }

    public bool IsStandaloneMode => true;

    public event Action? OnStateChanged;

    public async Task<HutStateSnapshot> GetSnapshotAsync()
    {
        if (_cache is not null) return _cache;

        try
        {
            var raw = await _js.InvokeAsync<string?>("hutInterop.storageGet", StorageKey);
            if (!string.IsNullOrWhiteSpace(raw))
            {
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
            // Fall back to fresh demo data if storage is unavailable or corrupted
        }

        _cache = DemoDataFactory.CreateDemoSnapshot();
        await SaveSnapshotAsync(_cache);
        return _cache;
    }

    public async Task SaveSnapshotAsync(HutStateSnapshot snapshot)
    {
        _cache = snapshot;
        var json = JsonSerializer.Serialize(snapshot, _jsonOptions);
        await _js.InvokeAsync<bool>("hutInterop.storageSet", StorageKey, json);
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
