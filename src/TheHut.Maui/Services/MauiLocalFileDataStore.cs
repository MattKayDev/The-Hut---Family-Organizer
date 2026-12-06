using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.SignalR.Client;
using TheHut.Shared.Abstractions;
using TheHut.Shared.Models;
using TheHut.Shared.Services;

namespace TheHut.Maui.Services;

/// <summary>
/// Native Android/MAUI data store: persists locally in AppDataDirectory AND seamlessly syncs
/// live via REST + SignalR whenever Settings.ServerUrl points to a CasaOS / Raspberry Pi TheHut.Server.
/// </summary>
public class MauiLocalFileDataStore : IHutDataStore, IAsyncDisposable
{
    private readonly string _filePath = Path.Combine(FileSystem.AppDataDirectory, "thehut-state-v1.json");
    private readonly string _serverUrlFile = Path.Combine(FileSystem.AppDataDirectory, "thehut-server-url.txt");
    private readonly HttpClient _http = new() { Timeout = TimeSpan.FromSeconds(8) };
    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true
    };

    private HutStateSnapshot? _cache;
    private string? _connectedServerUrl;
    private HubConnection? _hub;

    public bool IsStandaloneMode => string.IsNullOrWhiteSpace(_connectedServerUrl);
    public event Action? OnStateChanged;

    public async Task<HutStateSnapshot> GetSnapshotAsync()
    {
        if (_cache is not null) return _cache;

        var savedUrl = LoadSavedServerUrl();
        if (!string.IsNullOrWhiteSpace(savedUrl))
        {
            var remote = await TryFetchFromServerAsync(savedUrl);
            if (remote is not null)
            {
                _connectedServerUrl = savedUrl;
                remote.Settings.ServerUrl = savedUrl;
                _cache = remote;
                _ = EnsureSignalRAsync(savedUrl);
                return _cache;
            }
        }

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
        catch { }

        _cache = DemoDataFactory.CreateDemoSnapshot();
        await SaveLocalOnlyAsync(_cache);
        return _cache;
    }

    public async Task SaveSnapshotAsync(HutStateSnapshot snapshot)
    {
        _cache = snapshot;
        await SaveLocalOnlyAsync(snapshot);

        var targetUrl = NormalizeUrl(snapshot.Settings.ServerUrl);
        SaveServerUrlPreference(targetUrl);

        if (!string.IsNullOrWhiteSpace(targetUrl))
        {
            try
            {
                using var resp = await _http.PutAsJsonAsync($"{targetUrl}/api/household/snapshot", snapshot, _jsonOptions);
                if (resp.IsSuccessStatusCode)
                {
                    _connectedServerUrl = targetUrl;
                    _ = EnsureSignalRAsync(targetUrl);
                }
            }
            catch { }
        }
        else
        {
            _connectedServerUrl = null;
        }

        OnStateChanged?.Invoke();
    }

    public async Task ResetToDemoDataAsync()
    {
        var demo = DemoDataFactory.CreateDemoSnapshot();
        demo.Settings.ServerUrl = _connectedServerUrl;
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

    private async Task<HutStateSnapshot?> TryFetchFromServerAsync(string baseUrl)
    {
        try
        {
            return await _http.GetFromJsonAsync<HutStateSnapshot>($"{baseUrl}/api/household/snapshot", _jsonOptions);
        }
        catch { return null; }
    }

    private async Task EnsureSignalRAsync(string baseUrl)
    {
        if (_hub is not null && _hub.State == HubConnectionState.Connected) return;
        try
        {
            if (_hub is not null) await _hub.DisposeAsync();
            _hub = new HubConnectionBuilder()
                .WithUrl($"{baseUrl}/hubs/hut")
                .WithAutomaticReconnect()
                .Build();

            _hub.On("SnapshotUpdated", async () =>
            {
                var fresh = await TryFetchFromServerAsync(baseUrl);
                if (fresh is not null)
                {
                    fresh.Settings.ServerUrl = baseUrl;
                    _cache = fresh;
                    await SaveLocalOnlyAsync(fresh);
                    OnStateChanged?.Invoke();
                }
            });

            await _hub.StartAsync();
            await _hub.InvokeAsync("JoinHousehold", "default");
        }
        catch { }
    }

    private async Task SaveLocalOnlyAsync(HutStateSnapshot snapshot)
    {
        var json = JsonSerializer.Serialize(snapshot, _jsonOptions);
        await File.WriteAllTextAsync(_filePath, json);
    }

    private string? LoadSavedServerUrl()
    {
        try
        {
            return File.Exists(_serverUrlFile) ? NormalizeUrl(File.ReadAllText(_serverUrlFile)) : null;
        }
        catch { return null; }
    }

    private void SaveServerUrlPreference(string? url)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(url))
            {
                if (File.Exists(_serverUrlFile)) File.Delete(_serverUrlFile);
            }
            else
            {
                File.WriteAllText(_serverUrlFile, url);
            }
        }
        catch { }
    }

    private static string? NormalizeUrl(string? url) =>
        string.IsNullOrWhiteSpace(url) ? null : url.Trim().TrimEnd('/');

    public async ValueTask DisposeAsync()
    {
        if (_hub is not null)
        {
            try { await _hub.DisposeAsync(); } catch { }
        }
    }
}
