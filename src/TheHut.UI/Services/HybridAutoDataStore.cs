using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.JSInterop;
using TheHut.Shared.Abstractions;
using TheHut.Shared.Models;

namespace TheHut.UI.Services;

/// <summary>
/// Automatically detects whether TheHut.Server is hosting this app (CasaOS / Docker / Raspberry Pi).
/// If a server is present, uses SQLite API + SignalR live sync across all family devices.
/// Otherwise falls back cleanly to LocalBrowserDataStore (Standalone GitHub Pages PWA mode).
/// </summary>
public class HybridAutoDataStore : IHutDataStore, IAsyncDisposable
{
    private readonly HttpClient _http;
    private readonly LocalBrowserDataStore _local;
    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true
    };

    private bool _probed;
    private bool _useServer;
    private HutStateSnapshot? _serverCache;
    private HubConnection? _hub;
    private DateTime _lastLocalSaveUtc = DateTime.MinValue;

    public HybridAutoDataStore(HttpClient http, IJSRuntime js)
    {
        _http = http;
        _local = new LocalBrowserDataStore(js);
        _local.OnStateChanged += () => OnStateChanged?.Invoke();
    }

    public bool IsStandaloneMode => !_useServer;
    public event Action? OnStateChanged;

    private async Task ProbeServerOnceAsync()
    {
        if (_probed) return;
        _probed = true;

        try
        {
            if (_http.BaseAddress is null || _http.BaseAddress.Host.EndsWith("github.io", StringComparison.OrdinalIgnoreCase))
            {
                _useServer = false;
                return;
            }

            using var cts = new CancellationTokenSource(TimeSpan.FromMilliseconds(1500));
            using var resp = await _http.GetAsync("health", cts.Token);
            if (resp.IsSuccessStatusCode)
            {
                var body = await resp.Content.ReadAsStringAsync(cts.Token);
                if (body.Contains("The Hut", StringComparison.OrdinalIgnoreCase))
                {
                    _useServer = true;
                    _ = StartSignalRAsync();
                }
            }
        }
        catch
        {
            _useServer = false;
        }
    }

    private async Task StartSignalRAsync()
    {
        try
        {
            var hubUrl = new Uri(_http.BaseAddress!, "hubs/hut");
            _hub = new HubConnectionBuilder()
                .WithUrl(hubUrl)
                .WithAutomaticReconnect()
                .Build();

            _hub.On("SnapshotUpdated", async () =>
            {
                if ((DateTime.UtcNow - _lastLocalSaveUtc).TotalMilliseconds < 800) return;
                try
                {
                    var fresh = await _http.GetFromJsonAsync<HutStateSnapshot>("api/household/snapshot", _jsonOptions);
                    if (fresh is not null)
                    {
                        _serverCache = fresh;
                        OnStateChanged?.Invoke();
                    }
                }
                catch { }
            });

            await _hub.StartAsync();
            await _hub.InvokeAsync("JoinHousehold", "default");
        }
        catch
        {
            // SignalR optional if proxy blocks WebSockets; REST API still works
        }
    }

    public async Task<HutStateSnapshot> GetSnapshotAsync()
    {
        await ProbeServerOnceAsync();
        if (!_useServer) return await _local.GetSnapshotAsync();

        if (_serverCache is not null) return _serverCache;
        _serverCache = await _http.GetFromJsonAsync<HutStateSnapshot>("api/household/snapshot", _jsonOptions)
            ?? await _local.GetSnapshotAsync();
        return _serverCache;
    }

    public async Task SaveSnapshotAsync(HutStateSnapshot snapshot)
    {
        await ProbeServerOnceAsync();
        if (!_useServer)
        {
            await _local.SaveSnapshotAsync(snapshot);
            return;
        }

        _serverCache = snapshot;
        _lastLocalSaveUtc = DateTime.UtcNow;
        await _http.PutAsJsonAsync("api/household/snapshot", snapshot, _jsonOptions);
        OnStateChanged?.Invoke();
    }

    public async Task ResetToDemoDataAsync()
    {
        await ProbeServerOnceAsync();
        if (!_useServer)
        {
            await _local.ResetToDemoDataAsync();
            return;
        }

        using var resp = await _http.PostAsync("api/household/reset-demo", null);
        resp.EnsureSuccessStatusCode();
        _serverCache = await resp.Content.ReadFromJsonAsync<HutStateSnapshot>(_jsonOptions);
        OnStateChanged?.Invoke();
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

    public async ValueTask DisposeAsync()
    {
        if (_hub is not null)
        {
            try { await _hub.DisposeAsync(); } catch { }
        }
    }
}
