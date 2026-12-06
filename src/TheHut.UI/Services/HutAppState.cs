using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.JSInterop;
using TheHut.Shared.Abstractions;
using TheHut.Shared.Models;

namespace TheHut.UI.Services;

public class HutAppState : IAsyncDisposable
{
    private readonly IHutDataStore _store;
    private readonly IJSRuntime _js;
    private readonly HttpClient _http;
    private readonly IKioskModeService _kiosk;

    public IKioskModeService Kiosk => _kiosk;

    private CancellationTokenSource? _cts;
    private DotNetObjectReference<HutAppState>? _dotNetRef;

    public HutStateSnapshot State { get; private set; } = new();
    public WeatherSnapshot? Weather { get; private set; }
    public List<KitchenTimer> Timers { get; } = [];
    public bool IsInitialized { get; private set; }
    public bool IsScreensaverActive { get; private set; }
    public bool IsNightDimActive { get; private set; }
    public bool IsWifiModalOpen { get; private set; }
    public bool IsGiftVaultOpen { get; private set; }
    public bool IsMagicImportOpen { get; private set; }
    public bool IsAssistantOpen { get; private set; }
    public bool IsKidsModeActive { get; private set; }
    public bool IsOnboardingOpen { get; private set; }
    public bool ForceCleanSetupStep { get; private set; }
    public RoutinePreset? ActiveRoutine { get; private set; }
    public SmartDevice? ActiveDoorbellCamera { get; private set; }
    public bool WakeLockActive { get; private set; }
    public bool IsStandaloneMode => _store.IsStandaloneMode;
    public DateTime? LastPollAtLocal { get; private set; }
    public string? LastImmichStatus { get; private set; }
    public string? LastHomeAssistantStatus { get; private set; }
    public HutThemePack ThemePack => ThemePackProvider.Get(State.Settings.Theme);

    public event Action? Changed;

    public HutAppState(IHutDataStore store, IJSRuntime js, HttpClient http, IKioskModeService? kiosk = null)
    {
        _store = store;
        _js = js;
        _http = http;
        _kiosk = kiosk ?? new NoOpKioskModeService();
        _store.OnStateChanged += OnStoreStateChanged;
    }

    private async void OnStoreStateChanged()
    {
        if (IsInitialized)
        {
            try { State = await _store.GetSnapshotAsync(); } catch { }
        }
        NotifyChanged();
    }

    public async Task InitializeAsync()
    {
        if (IsInitialized) return;

        State = await _store.GetSnapshotAsync();
        var demo = TheHut.Shared.Services.DemoDataFactory.CreateDemoSnapshot();
        var migrated = false;
        if (State.SmartDevices.Count == 0) { State.SmartDevices = demo.SmartDevices; migrated = true; }
        if (State.BinReminders.Count == 0) { State.BinReminders = demo.BinReminders; migrated = true; }
        if (State.Routines.Count == 0) { State.Routines = demo.Routines; migrated = true; }
        if (State.MealFavorites.Count == 0) { State.MealFavorites = demo.MealFavorites; migrated = true; }
        if (State.Birthdays.Count == 0) { State.Birthdays = demo.Birthdays; migrated = true; }
        if (State.Settings.Features is null) { State.Settings.Features = new HutFeatureFlags(); migrated = true; }
        if (State.Settings.HomeWidgets is null) { State.Settings.HomeWidgets = new HomeWidgetConfig(); migrated = true; }
        foreach (var m in State.Members.Where(m => m.Role == MemberRole.Parent && string.IsNullOrWhiteSpace(m.PersonalPin)))
        {
            m.PersonalPin = m.Name.Equals("Sarah", StringComparison.OrdinalIgnoreCase) ? "2222" : "1111";
            migrated = true;
        }
        if (!State.Members.Any(m => m.IsOwner))
        {
            var firstParent = State.Members.FirstOrDefault(m => m.Role == MemberRole.Parent) ?? State.Members.FirstOrDefault();
            if (firstParent is not null) { firstParent.IsOwner = true; migrated = true; }
        }
        if (migrated) await _store.SaveSnapshotAsync(State);

        ApplyAutoSeasonalIfEnabled();
        if (!State.Settings.HasCompletedOnboarding)
            IsOnboardingOpen = true;
        IsInitialized = true;

        await ApplyThemeAndDeviceSettingsAsync();
        StartBackgroundLoops();
        _ = RefreshExternalDataAsync();
        NotifyChanged();
    }

    public async Task SaveAsync()
    {
        NotifyChanged();
        await ApplyThemeAndDeviceSettingsAsync();
        await _store.SaveSnapshotAsync(State);
        NotifyChanged();
    }

    public async Task ResetDemoAsync()
    {
        await _store.ResetToDemoDataAsync();
        State = await _store.GetSnapshotAsync();
        await ApplyThemeAndDeviceSettingsAsync();
        NotifyChanged();
    }

    public async Task ExportBackupAsync()
    {
        var json = await _store.ExportJsonAsync();
        var fileName = $"the-hut-backup-{DateTime.Now:yyyyMMdd-HHmm}.json";
        await _js.InvokeVoidAsync("hutInterop.downloadFile", fileName, json);
    }

    public async Task ImportBackupAsync(string json)
    {
        await _store.ImportJsonAsync(json);
        State = await _store.GetSnapshotAsync();
        await ApplyThemeAndDeviceSettingsAsync();
        NotifyChanged();
    }

    public async Task ApplyThemeAndDeviceSettingsAsync()
    {
        try
        {
            await _js.InvokeVoidAsync("hutInterop.setTheme", State.Settings.Theme.ToString());
            WakeLockActive = await _js.InvokeAsync<bool>("hutInterop.setWakeLock", State.Settings.KeepScreenAwake);
            if (_kiosk.IsSupported)
            {
                await _kiosk.SetKioskModeAsync(State.Settings.AndroidKioskModeEnabled);
                await _kiosk.SetKeepScreenOnAsync(State.Settings.KeepScreenAwake);
                WakeLockActive = State.Settings.KeepScreenAwake;
            }
            _dotNetRef ??= DotNetObjectReference.Create(this);
            await _js.InvokeVoidAsync("hutInterop.configureIdle", _dotNetRef, State.Settings.ScreensaverIdleMinutes);
        }
        catch
        {
            // Ignore during prerender or restricted contexts
        }
    }

    [JSInvokable]
    public void OnIdleTimeoutReached()
    {
        if (State.Photos.Count > 0 && !IsScreensaverActive)
        {
            IsScreensaverActive = true;
            NotifyChanged();
        }
    }

    public void OpenScreensaver()
    {
        IsScreensaverActive = true;
        NotifyChanged();
    }

    public void CloseScreensaver()
    {
        IsScreensaverActive = false;
        NotifyChanged();
    }

    public void ToggleNightDim(bool? active = null)
    {
        IsNightDimActive = active ?? !IsNightDimActive;
        NotifyChanged();
    }

    public void SetWifiModal(bool open) { IsWifiModalOpen = open; NotifyChanged(); }
    public void SetGiftVault(bool open) { IsGiftVaultOpen = open; NotifyChanged(); }
    public void SetMagicImport(bool open) { IsMagicImportOpen = open; NotifyChanged(); }
    public void SetAssistant(bool open) { IsAssistantOpen = open; NotifyChanged(); }
    public void SetKidsMode(bool active) { IsKidsModeActive = active; NotifyChanged(); }

    public void OpenExitDemoWizard()
    {
        ForceCleanSetupStep = true;
        IsOnboardingOpen = true;
        NotifyChanged();
    }

    public async Task StartDemoModeAsync()
    {
        var demo = TheHut.Shared.Services.DemoDataFactory.CreateDemoSnapshot();
        demo.Settings.IsDemoMode = true;
        demo.Settings.HasCompletedOnboarding = true;
        State = demo;
        ForceCleanSetupStep = false;
        IsOnboardingOpen = false;
        await SaveAsync();
    }

    public async Task StartCleanHouseholdAsync(string householdName, string firstParentName, string firstParentPin, string? secondMemberName, MemberRole secondRole)
    {
        var hhId = Guid.NewGuid();
        var clean = new HutStateSnapshot
        {
            Household = new Household { Id = hhId, Name = string.IsNullOrWhiteSpace(householdName) ? "The Hut" : householdName.Trim() },
            Settings = new HutSettings
            {
                HouseholdName = string.IsNullOrWhiteSpace(householdName) ? "The Hut" : householdName.Trim(),
                IsDemoMode = false,
                HasCompletedOnboarding = true,
                Theme = State.Settings.Theme
            },
            Rooms =
            [
                new Room { HouseholdId = hhId, Name = "Kitchen", Icon = "🍳", ColorHex = "#D97757" },
                new Room { HouseholdId = hhId, Name = "Living Room", Icon = "🛋️", ColorHex = "#5B8E7D" },
                new Room { HouseholdId = hhId, Name = "Bedrooms", Icon = "🛏️", ColorHex = "#8B5CF6" }
            ],
            Routines = TheHut.Shared.Services.DemoDataFactory.CreateDemoSnapshot().Routines
        };

        clean.Members.Add(new FamilyMember
        {
            HouseholdId = hhId,
            Name = string.IsNullOrWhiteSpace(firstParentName) ? "Parent" : firstParentName.Trim(),
            Avatar = "🙂",
            ColorHex = "#3B82F6",
            Role = MemberRole.Parent,
            IsOwner = true,
            PersonalPin = string.IsNullOrWhiteSpace(firstParentPin) ? "1111" : firstParentPin.Trim()
        });

        if (!string.IsNullOrWhiteSpace(secondMemberName))
        {
            clean.Members.Add(new FamilyMember
            {
                HouseholdId = hhId,
                Name = secondMemberName.Trim(),
                Avatar = secondRole == MemberRole.Kid ? "🦊" : "👩",
                ColorHex = secondRole == MemberRole.Kid ? "#F59E0B" : "#EC4899",
                Role = secondRole,
                PersonalPin = secondRole == MemberRole.Parent ? "2222" : null
            });
        }

        State = clean;
        ForceCleanSetupStep = false;
        IsOnboardingOpen = false;
        await SaveAsync();
    }

    public void CloseOnboarding()
    {
        ForceCleanSetupStep = false;
        IsOnboardingOpen = false;
        NotifyChanged();
    }
    public void StartRoutine(RoutinePreset? routine) { ActiveRoutine = routine; NotifyChanged(); }

    public async Task TriggerDoorbellAlertAsync(SmartDevice camera)
    {
        ActiveDoorbellCamera = camera;
        try { await _js.InvokeVoidAsync("hutInterop.playChime"); } catch { }
        NotifyChanged();
    }

    public void DismissDoorbellAlert()
    {
        ActiveDoorbellCamera = null;
        NotifyChanged();
    }

    public async Task SendQuickPingAsync(Guid? senderId, string message)
    {
        if (string.IsNullOrWhiteSpace(message)) return;
        State.Pings.Insert(0, new FamilyPing
        {
            HouseholdId = State.Household.Id,
            SenderMemberId = senderId,
            Message = message.Trim()
        });
        if (State.Pings.Count > 10) State.Pings.RemoveRange(10, State.Pings.Count - 10);
        try { await _js.InvokeVoidAsync("hutInterop.playChime"); } catch { }
        await SaveAsync();
    }

    public async Task DismissPingAsync(Guid pingId)
    {
        State.Pings.RemoveAll(p => p.Id == pingId);
        await SaveAsync();
    }

    public async Task SpeakMorningBriefingAsync()
    {
        var todayEvents = State.Events
            .Where(e => e.StartLocal.Date == DateTime.Today)
            .OrderBy(e => e.StartLocal)
            .ToList();
        var todayDate = DateOnly.FromDateTime(DateTime.Today);
        var dinner = State.Meals.FirstOrDefault(m => m.Date == todayDate && m.Slot == MealSlot.Dinner);
        var bins = GetActiveBinReminders();

        var greeting = DateTime.Now.Hour < 12 ? "Good morning" : DateTime.Now.Hour < 18 ? "Good afternoon" : "Good evening";
        var parts = new List<string> { $"{greeting} from {State.Settings.HouseholdName}!" };

        if (Weather is not null)
            parts.Add($"It is currently {Weather.TemperatureC} degrees and {Weather.Summary} in {State.Settings.WeatherLocationName}.");

        parts.Add(todayEvents.Count == 0
            ? "Your calendar is clear today."
            : $"You have {todayEvents.Count} {(todayEvents.Count == 1 ? "event" : "events")} today, starting with {todayEvents[0].Title} at {todayEvents[0].StartLocal:HH:mm}.");

        if (dinner is not null)
            parts.Add($"Tonight's dinner is {dinner.Title}.");

        if (bins.Count > 0)
            parts.Add($"Reminder: {string.Join(" and ", bins.Select(b => b.Label))} go out tonight!");

        try { await _js.InvokeAsync<bool>("hutInterop.speakText", string.Join(" ", parts)); } catch { }
    }

    public List<BinReminder> GetActiveBinReminders()
    {
        if (!State.Settings.Features.EnableBinReminders) return [];
        var todayDow = DateTime.Today.DayOfWeek;
        var tomorrowDow = DateTime.Today.AddDays(1).DayOfWeek;
        return State.BinReminders
            .Where(b => b.CollectionDay == todayDow || (b.RemindEveningBefore && b.CollectionDay == tomorrowDow))
            .ToList();
    }

    public void ApplyAutoSeasonalIfEnabled()
    {
        if (!State.Settings.Features.EnableAutoSeasonalTheme) return;
        var now = DateTime.Today;
        State.Settings.Theme = (now.Month, now.Day) switch
        {
            (12, >= 1 and <= 26) => HutThemeMode.Christmas,
            (10, >= 20) or (11, 1) => HutThemeMode.Halloween,
            (2, >= 10 and <= 16) => HutThemeMode.Valentines,
            (3, >= 20) or (4, <= 25) => HutThemeMode.Easter,
            (6 or 7 or 8, _) => HutThemeMode.Summer,
            (9 or 10 or 11, _) => HutThemeMode.Autumn,
            _ => State.Settings.Theme
        };
    }

    public static int DaysUntilBirthday(BirthdayEntry b)
    {
        var today = DateTime.Today;
        var safeDay = Math.Min(b.Day, DateTime.DaysInMonth(today.Year, b.Month));
        var next = new DateTime(today.Year, b.Month, safeDay);
        if (next < today)
        {
            var nextYearDay = Math.Min(b.Day, DateTime.DaysInMonth(today.Year + 1, b.Month));
            next = new DateTime(today.Year + 1, b.Month, nextYearDay);
        }
        return (next - today).Days;
    }

    public void AddTimer(string label, int minutes)
    {
        var total = Math.Max(10, minutes * 60);
        Timers.Add(new KitchenTimer
        {
            Label = string.IsNullOrWhiteSpace(label) ? $"{minutes}m Timer" : label.Trim(),
            TotalSeconds = total,
            RemainingSeconds = total,
            IsRunning = true
        });
        NotifyChanged();
    }

    public void ToggleTimer(Guid id)
    {
        var t = Timers.FirstOrDefault(x => x.Id == id);
        if (t is null) return;
        if (t.IsFinished)
        {
            t.RemainingSeconds = t.TotalSeconds;
            t.IsRunning = true;
        }
        else
        {
            t.IsRunning = !t.IsRunning;
        }
        NotifyChanged();
    }

    public void RemoveTimer(Guid id)
    {
        Timers.RemoveAll(x => x.Id == id);
        NotifyChanged();
    }

    public FamilyMember? GetMember(Guid? id) => id is null ? null : State.Members.FirstOrDefault(m => m.Id == id);
    public FamilyMember? GetOwner() => State.Members.FirstOrDefault(m => m.IsOwner) ?? State.Members.FirstOrDefault(m => m.Role == MemberRole.Parent);
    public Room? GetRoom(Guid? id) => id is null ? null : State.Rooms.FirstOrDefault(r => r.Id == id);

    public async Task ToggleChoreAsync(ChoreItem chore)
    {
        chore.IsCompletedForCycle = !chore.IsCompletedForCycle;
        var member = GetMember(chore.AssignedMemberId);

        if (chore.IsCompletedForCycle)
        {
            chore.LastCompletedUtc = DateTime.UtcNow;
            chore.LastCompletedByMemberId = chore.AssignedMemberId;
            chore.TotalCompletions++;
            if (member is not null && chore.StarReward > 0)
                member.StarsBalance += chore.StarReward;
        }
        else
        {
            if (chore.TotalCompletions > 0)
                chore.TotalCompletions--;
            if (member is not null && chore.StarReward > 0)
                member.StarsBalance = Math.Max(0, member.StarsBalance - chore.StarReward);
        }

        await SaveAsync();
    }

    public async Task<bool> RedeemRewardAsync(FamilyMember member, RewardItem reward)
    {
        if (member.StarsBalance < reward.StarCost) return false;
        member.StarsBalance -= reward.StarCost;
        await SaveAsync();
        return true;
    }

    public async Task PushMealIngredientsToGroceryAsync(MealEntry meal)
    {
        if (string.IsNullOrWhiteSpace(meal.IngredientsCsv)) return;
        var items = meal.IngredientsCsv.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        foreach (var item in items)
        {
            var exists = State.ListItems.Any(x =>
                x.ListType == SharedListType.Grocery &&
                !x.IsChecked &&
                x.Title.Equals(item, StringComparison.OrdinalIgnoreCase));
            if (!exists)
            {
                State.ListItems.Add(new SharedListItem
                {
                    HouseholdId = State.Household.Id,
                    ListType = SharedListType.Grocery,
                    Category = meal.Title,
                    Title = item
                });
            }
        }
        await SaveAsync();
    }

    public async Task ToggleSmartDeviceAsync(SmartDevice device)
    {
        device.IsOn = !device.IsOn;
        await SaveAsync();

        if (device.Provider == SmartDeviceProvider.HomeAssistant
            && !string.IsNullOrWhiteSpace(State.Settings.HomeAssistantUrl)
            && !string.IsNullOrWhiteSpace(State.Settings.HomeAssistantToken)
            && !string.IsNullOrWhiteSpace(device.ExternalEntityId))
        {
            try
            {
                var domain = device.ExternalEntityId.Split('.')[0];
                var service = device.IsOn ? "turn_on" : "turn_off";
                var baseUrl = State.Settings.HomeAssistantUrl.TrimEnd('/');
                using var req = new HttpRequestMessage(HttpMethod.Post, $"{baseUrl}/api/services/{domain}/{service}");
                req.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", State.Settings.HomeAssistantToken);
                req.Content = JsonContent.Create(new { entity_id = device.ExternalEntityId });
                var resp = await _http.SendAsync(req);
                LastHomeAssistantStatus = resp.IsSuccessStatusCode
                    ? $"Toggled {device.Name} via Home Assistant."
                    : $"Home Assistant returned {(int)resp.StatusCode}.";
            }
            catch (Exception ex)
            {
                LastHomeAssistantStatus = $"HA direct toggle failed (check HA CORS or connect CasaOS server): {ex.Message}";
            }
            NotifyChanged();
        }
    }

    public async Task SetSmartDeviceBrightnessAsync(SmartDevice device, int brightness)
    {
        device.BrightnessPercent = Math.Clamp(brightness, 1, 100);
        device.IsOn = true;
        await SaveAsync();
    }

    public async Task SyncHomeAssistantAsync()
    {
        if (string.IsNullOrWhiteSpace(State.Settings.HomeAssistantUrl) ||
            string.IsNullOrWhiteSpace(State.Settings.HomeAssistantToken))
        {
            LastHomeAssistantStatus = "Enter your Home Assistant URL and Long-Lived Access Token first.";
            NotifyChanged();
            return;
        }

        try
        {
            var baseUrl = State.Settings.HomeAssistantUrl.TrimEnd('/');
            using var req = new HttpRequestMessage(HttpMethod.Get, $"{baseUrl}/api/states");
            req.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", State.Settings.HomeAssistantToken);
            using var resp = await _http.SendAsync(req);
            if (!resp.IsSuccessStatusCode)
            {
                LastHomeAssistantStatus = $"Home Assistant returned {(int)resp.StatusCode} (check token / CORS).";
                NotifyChanged();
                return;
            }

            using var doc = await JsonDocument.ParseAsync(await resp.Content.ReadAsStreamAsync());
            State.SmartDevices.RemoveAll(d => d.Provider == SmartDeviceProvider.HomeAssistant);
            var added = 0;

            foreach (var entity in doc.RootElement.EnumerateArray())
            {
                var entityId = entity.GetProperty("entity_id").GetString() ?? string.Empty;
                var state = entity.GetProperty("state").GetString() ?? "off";
                var attrs = entity.GetProperty("attributes");
                var friendly = attrs.TryGetProperty("friendly_name", out var fn) ? fn.GetString() ?? entityId : entityId;

                SmartDeviceType? type = entityId.Split('.')[0] switch
                {
                    "light" => SmartDeviceType.LightBulb,
                    "switch" => SmartDeviceType.LightSwitch,
                    "camera" => SmartDeviceType.Camera,
                    _ => null
                };
                if (type is null) continue;

                State.SmartDevices.Add(new SmartDevice
                {
                    HouseholdId = State.Household.Id,
                    Name = friendly,
                    RoomName = "Home Assistant",
                    DeviceType = type.Value,
                    Provider = SmartDeviceProvider.HomeAssistant,
                    Model = "Home Assistant",
                    ExternalEntityId = entityId,
                    IsOn = state is "on" or "streaming" or "idle",
                    StreamOrSnapshotUrl = type == SmartDeviceType.Camera && attrs.TryGetProperty("entity_picture", out var pic)
                        ? $"{baseUrl}{pic.GetString()}"
                        : null
                });
                added++;
                if (added >= 40) break;
            }

            LastHomeAssistantStatus = $"Synced {added} Home Assistant devices.";
            await SaveAsync();
        }
        catch (Exception ex)
        {
            LastHomeAssistantStatus = $"Home Assistant fetch failed (enable cors_allowed_origins in HA or use CasaOS server): {ex.Message}";
            NotifyChanged();
        }
    }

    public async Task RefreshExternalDataAsync()
    {
        await FetchWeatherAsync();
        if (!string.IsNullOrWhiteSpace(State.Settings.ImmichServerUrl) &&
            !string.IsNullOrWhiteSpace(State.Settings.ImmichApiKey) &&
            !string.IsNullOrWhiteSpace(State.Settings.ImmichAlbumId))
        {
            await SyncImmichAlbumAsync();
        }
        LastPollAtLocal = DateTime.Now;
        NotifyChanged();
    }

    private async Task FetchWeatherAsync()
    {
        try
        {
            var lat = State.Settings.WeatherLatitude.ToString(System.Globalization.CultureInfo.InvariantCulture);
            var lon = State.Settings.WeatherLongitude.ToString(System.Globalization.CultureInfo.InvariantCulture);
            var url = $"https://api.open-meteo.com/v1/forecast?latitude={lat}&longitude={lon}&current=temperature_2m,weather_code&daily=temperature_2m_max,temperature_2m_min&timezone=auto&forecast_days=1";
            using var doc = await _http.GetFromJsonAsync<JsonDocument>(url);
            if (doc is null) return;

            var current = doc.RootElement.GetProperty("current");
            var daily = doc.RootElement.GetProperty("daily");
            var code = current.GetProperty("weather_code").GetInt32();
            var (summary, icon) = MapWmoCode(code);

            Weather = new WeatherSnapshot
            {
                TemperatureC = Math.Round(current.GetProperty("temperature_2m").GetDouble(), 1),
                WeatherCode = code,
                Summary = summary,
                Icon = icon,
                HighC = Math.Round(daily.GetProperty("temperature_2m_max")[0].GetDouble(), 1),
                LowC = Math.Round(daily.GetProperty("temperature_2m_min")[0].GetDouble(), 1),
                UpdatedAtLocal = DateTime.Now
            };
        }
        catch
        {
            // Offline or network blocked; keep previous weather snapshot
        }
    }

    public async Task SyncImmichAlbumAsync()
    {
        try
        {
            var baseUrl = State.Settings.ImmichServerUrl!.TrimEnd('/');
            using var req = new HttpRequestMessage(HttpMethod.Get, $"{baseUrl}/api/albums/{State.Settings.ImmichAlbumId}");
            req.Headers.Add("x-api-key", State.Settings.ImmichApiKey);
            using var resp = await _http.SendAsync(req);
            if (!resp.IsSuccessStatusCode)
            {
                LastImmichStatus = $"Immich returned {(int)resp.StatusCode} (check CORS / API key).";
                return;
            }

            using var doc = await JsonDocument.ParseAsync(await resp.Content.ReadAsStreamAsync());
            var albumName = doc.RootElement.TryGetProperty("albumName", out var an) ? an.GetString() ?? "Immich" : "Immich";
            if (!doc.RootElement.TryGetProperty("assets", out var assets)) return;

            State.Photos.RemoveAll(p => p.Source == PhotoSourceProvider.Immich);
            foreach (var asset in assets.EnumerateArray().Take(50))
            {
                var id = asset.GetProperty("id").GetString();
                if (string.IsNullOrWhiteSpace(id)) continue;
                State.Photos.Add(new PhotoItem
                {
                    HouseholdId = State.Household.Id,
                    Title = asset.TryGetProperty("originalFileName", out var fn) ? fn.GetString() ?? "Photo" : "Photo",
                    AlbumName = albumName,
                    Source = PhotoSourceProvider.Immich,
                    ImageUrl = $"{baseUrl}/api/assets/{id}/thumbnail?size=preview&key={Uri.EscapeDataString(State.Settings.ImmichApiKey!)}"
                });
            }
            LastImmichStatus = $"Synced {State.Photos.Count(p => p.Source == PhotoSourceProvider.Immich)} photos from {albumName}.";
            await SaveAsync();
        }
        catch (Exception ex)
        {
            LastImmichStatus = $"Immich direct fetch failed (likely CORS in standalone mode): {ex.Message}";
        }
    }

    private void StartBackgroundLoops()
    {
        _cts?.Cancel();
        _cts = new CancellationTokenSource();
        var token = _cts.Token;

        _ = Task.Run(async () =>
        {
            using var timer = new PeriodicTimer(TimeSpan.FromSeconds(1));
            var secondsElapsed = 0;
            try
            {
                while (await timer.WaitForNextTickAsync(token))
                {
                    var changed = false;
                    foreach (var t in Timers)
                    {
                        if (t.IsRunning && t.RemainingSeconds > 0)
                        {
                            t.RemainingSeconds--;
                            if (t.RemainingSeconds == 0) t.IsRunning = false;
                            changed = true;
                        }
                    }

                    secondsElapsed++;
                    var pollEvery = Math.Max(30, State.Settings.PollingIntervalSeconds);
                    if (secondsElapsed >= pollEvery)
                    {
                        secondsElapsed = 0;
                        _ = RefreshExternalDataAsync();
                    }

                    if (changed) NotifyChanged();
                }
            }
            catch (OperationCanceledException) { }
        }, token);
    }

    private static (string Summary, string Icon) MapWmoCode(int code) => code switch
    {
        0 => ("Clear Sky", "☀️"),
        1 or 2 => ("Partly Cloudy", "⛅"),
        3 => ("Overcast", "☁️"),
        45 or 48 => ("Foggy", "🌫️"),
        51 or 53 or 55 => ("Drizzle", "🌦️"),
        61 or 63 or 65 => ("Rain", "🌧️"),
        71 or 73 or 75 => ("Snow", "❄️"),
        80 or 81 or 82 => ("Showers", "🌦️"),
        95 or 96 or 99 => ("Thunderstorm", "⛈️"),
        _ => ("Mild", "🌤️")
    };

    private void NotifyChanged() => Changed?.Invoke();

    public ValueTask DisposeAsync()
    {
        _cts?.Cancel();
        _cts?.Dispose();
        _dotNetRef?.Dispose();
        _store.OnStateChanged -= OnStoreStateChanged;
        return ValueTask.CompletedTask;
    }
}
