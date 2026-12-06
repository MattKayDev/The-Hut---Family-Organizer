namespace TheHut.Shared.Models;

public enum MemberRole { Parent, Kid }
public enum EventRecurrence { None, Daily, Weekly, Monthly, Yearly }
public enum CalendarSourceProvider { Local, Google, AppleCalDav, IcsFeed }
public enum ChoreCadence { Recurring, OneTime, OnDemand }
public enum RoutineTimeOfDay { Anytime, Morning, Afternoon, Evening }
public enum MealSlot { Breakfast, Lunch, Dinner, Snack }
public enum SharedListType { Grocery, Todo, Packing }
public enum PhotoSourceProvider { Demo, LocalUpload, Immich, GooglePhotos }
public enum HutThemeMode
{
    Warm, Light, Dark, Forest, Ocean, Lavender, Midnight, Sunset,
    Christmas, Halloween, Easter, Valentines, Summer, Autumn,
    Wizarding
}

public enum SmartDeviceType { LightBulb, LightSwitch, SmartPlug, Camera, Thermostat }
public enum SmartDeviceProvider { Demo, TapoDirect, HomeAssistant }
public enum MagicImportProvider { BuiltInOffline, Gemini, LocalOllama }

public class Household
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = "The Hut";
    public string Timezone { get; set; } = "Europe/London";
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}

public class FamilyMember
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid HouseholdId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Avatar { get; set; } = "🙂";
    public string ColorHex { get; set; } = "#D97757";
    public MemberRole Role { get; set; } = MemberRole.Parent;
    public bool IsOwner { get; set; }
    public string? PersonalPin { get; set; }
    public int StarsBalance { get; set; }
    public bool ShowInCalendar { get; set; } = true;
}

public class CalendarEvent
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid HouseholdId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Location { get; set; }
    public DateTime StartLocal { get; set; } = DateTime.Today.AddHours(9);
    public DateTime EndLocal { get; set; } = DateTime.Today.AddHours(10);
    public bool IsAllDay { get; set; }
    public Guid? MemberId { get; set; }
    public string? CustomColorHex { get; set; }
    public EventRecurrence Recurrence { get; set; } = EventRecurrence.None;
    public bool ShowCountdown { get; set; }
    public CalendarSourceProvider SourceProvider { get; set; } = CalendarSourceProvider.Local;
    public string? ExternalId { get; set; }
}

public class Room
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid HouseholdId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Icon { get; set; } = "🏠";
    public string ColorHex { get; set; } = "#5B8E7D";
}

public class ChoreItem
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid HouseholdId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public Guid? AssignedMemberId { get; set; }
    public Guid? RoomId { get; set; }
    public ChoreCadence Cadence { get; set; } = ChoreCadence.Recurring;
    public int IntervalDays { get; set; } = 1;
    public RoutineTimeOfDay TimeOfDay { get; set; } = RoutineTimeOfDay.Anytime;
    public int StarReward { get; set; } = 1;
    public DateOnly? DueDate { get; set; }
    public DateTime? LastCompletedUtc { get; set; }
    public Guid? LastCompletedByMemberId { get; set; }
    public int TotalCompletions { get; set; }
    public bool IsCompletedForCycle { get; set; }
}

public class RewardItem
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid HouseholdId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Icon { get; set; } = "🎁";
    public int StarCost { get; set; } = 10;
    public string? Description { get; set; }
}

public class MealEntry
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid HouseholdId { get; set; }
    public DateOnly Date { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    public MealSlot Slot { get; set; } = MealSlot.Dinner;
    public string Title { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public string? IngredientsCsv { get; set; }
}

public class SharedListItem
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid HouseholdId { get; set; }
    public SharedListType ListType { get; set; } = SharedListType.Grocery;
    public string Category { get; set; } = "General";
    public string Title { get; set; } = string.Empty;
    public bool IsChecked { get; set; }
    public Guid? AddedByMemberId { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}

public class CorkboardNote
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid HouseholdId { get; set; }
    public Guid? AuthorMemberId { get; set; }
    public string Content { get; set; } = string.Empty;
    public string ColorHex { get; set; } = "#FEF3C7";
    public string? DrawingDataUrl { get; set; }
    public bool IsPinned { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}

public class PhotoItem
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid HouseholdId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Caption { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public PhotoSourceProvider Source { get; set; } = PhotoSourceProvider.Demo;
    public string AlbumName { get; set; } = "Family Memories";
    public DateTime? TakenAt { get; set; }
}

public class KitchenTimer
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Label { get; set; } = "Timer";
    public int TotalSeconds { get; set; }
    public int RemainingSeconds { get; set; }
    public bool IsRunning { get; set; }
    public bool IsFinished => RemainingSeconds <= 0;
}

public class WeatherSnapshot
{
    public double TemperatureC { get; set; }
    public int WeatherCode { get; set; }
    public string Summary { get; set; } = "Clear";
    public string Icon { get; set; } = "☀️";
    public double HighC { get; set; }
    public double LowC { get; set; }
    public DateTime UpdatedAtLocal { get; set; } = DateTime.Now;
}

public class SmartDevice
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid HouseholdId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string RoomName { get; set; } = "Living Room";
    public SmartDeviceType DeviceType { get; set; } = SmartDeviceType.LightBulb;
    public SmartDeviceProvider Provider { get; set; } = SmartDeviceProvider.Demo;
    public string? Model { get; set; }
    public string? ExternalEntityId { get; set; }
    public string? LocalIpAddress { get; set; }
    public bool IsOn { get; set; }
    public int BrightnessPercent { get; set; } = 80;
    public string? StreamOrSnapshotUrl { get; set; }
    public bool IsOnline { get; set; } = true;
}

public class BinReminder
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid HouseholdId { get; set; }
    public string Label { get; set; } = "Recycling & General Waste";
    public string Icon { get; set; } = "♻️";
    public string ColorHex { get; set; } = "#10B981";
    public DayOfWeek CollectionDay { get; set; } = DayOfWeek.Wednesday;
    public bool RemindEveningBefore { get; set; } = true;
}

public class RoutinePreset
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid HouseholdId { get; set; }
    public string Title { get; set; } = "Morning School Routine";
    public string Icon { get; set; } = "🎒";
    public int TargetMinutes { get; set; } = 20;
    public List<string> Steps { get; set; } = [];
}

public class SavedMealFavorite
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid HouseholdId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? IngredientsCsv { get; set; }
    public string Tag { get; set; } = "Family Favorite";
}

public class BirthdayEntry
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid HouseholdId { get; set; }
    public string PersonName { get; set; } = string.Empty;
    public int Month { get; set; } = 1;
    public int Day { get; set; } = 1;
    public int? BirthYear { get; set; }
    public List<PrivateGiftIdea> PrivateGiftIdeas { get; set; } = [];
}

public class PrivateGiftIdea
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid OwnerMemberId { get; set; }
    public string Idea { get; set; } = string.Empty;
    public bool IsPurchased { get; set; }
}

public class FamilyPing
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid HouseholdId { get; set; }
    public Guid? SenderMemberId { get; set; }
    public string Message { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}

public class HutFeatureFlags
{
    public bool EnableBinReminders { get; set; } = true;
    public bool EnableKidsRoutineMode { get; set; } = true;
    public bool EnableDinnerSpinner { get; set; } = true;
    public bool EnableNightDimMode { get; set; } = true;
    public bool EnableAutoSeasonalTheme { get; set; } = false;
    public bool EnableGuestWifiQr { get; set; } = true;
    public bool EnableBirthdaysAndGifts { get; set; } = true;
    public bool EnableQuickPings { get; set; } = true;
    public bool EnableMorningBriefing { get; set; } = true;
    public bool EnableMagicImport { get; set; } = true;
    public bool EnableFamilyAssistant { get; set; } = true;
    public bool EnableKidsMode { get; set; } = true;
}

public class HomeWidgetConfig
{
    public bool ShowSchedule { get; set; } = true;
    public bool ShowCountdowns { get; set; } = true;
    public bool ShowDinner { get; set; } = true;
    public bool ShowChores { get; set; } = true;
    public bool ShowKitchenTimers { get; set; } = true;
    public bool ShowRoutines { get; set; } = true;
    public bool ShowBirthdays { get; set; } = true;
    public bool ShowQuickPings { get; set; } = true;
    public bool ShowCorkboard { get; set; } = true;
}

public class HutSettings
{
    public string HouseholdName { get; set; } = "The Hut";
    public HutThemeMode Theme { get; set; } = HutThemeMode.Warm;
    public bool EnableSeasonalEffects { get; set; } = true;
    public bool KeepScreenAwake { get; set; } = true;
    public bool AndroidKioskModeEnabled { get; set; } = true;
    public int ScreensaverIdleMinutes { get; set; } = 5;
    public int PollingIntervalSeconds { get; set; } = 300;
    public bool VacationModeEnabled { get; set; }
    public DateOnly? VacationStartedDate { get; set; }
    public string WeatherLocationName { get; set; } = "London";
    public double WeatherLatitude { get; set; } = 51.5072;
    public double WeatherLongitude { get; set; } = -0.1276;
    public string? ImmichServerUrl { get; set; }
    public string? ImmichApiKey { get; set; }
    public string? ImmichAlbumId { get; set; }
    public string? HomeAssistantUrl { get; set; }
    public string? HomeAssistantToken { get; set; }
    public string? TapoAccountEmail { get; set; }
    public string? ServerUrl { get; set; }
    public string? ParentPin { get; set; } = "1234";
    public int NightDimStartHour { get; set; } = 22;
    public int NightDimEndHour { get; set; } = 6;
    public string? GuestWifiSsid { get; set; } = "TheHut-Guest";
    public string? GuestWifiPassword { get; set; } = "WelcomeToTheHut!";
    public string GuestWifiSecurity { get; set; } = "WPA";
    public MagicImportProvider MagicImportProvider { get; set; } = MagicImportProvider.Gemini;
    public string? GeminiApiKey { get; set; }
    public string GeminiModel { get; set; } = "gemini-2.5-flash";
    public string? LocalLlmUrl { get; set; } = "http://localhost:11434";
    public string LocalLlmModel { get; set; } = "llama3.2";
    public HutFeatureFlags Features { get; set; } = new();
    public HomeWidgetConfig HomeWidgets { get; set; } = new();
    public bool HasCompletedOnboarding { get; set; }
    public bool IsDemoMode { get; set; } = true;
}

public class HutStateSnapshot
{
    public int SchemaVersion { get; set; } = 1;
    public Household Household { get; set; } = new();
    public HutSettings Settings { get; set; } = new();
    public List<FamilyMember> Members { get; set; } = [];
    public List<CalendarEvent> Events { get; set; } = [];
    public List<Room> Rooms { get; set; } = [];
    public List<ChoreItem> Chores { get; set; } = [];
    public List<RewardItem> Rewards { get; set; } = [];
    public List<MealEntry> Meals { get; set; } = [];
    public List<SharedListItem> ListItems { get; set; } = [];
    public List<CorkboardNote> Notes { get; set; } = [];
    public List<PhotoItem> Photos { get; set; } = [];
    public List<SmartDevice> SmartDevices { get; set; } = [];
    public List<BinReminder> BinReminders { get; set; } = [];
    public List<RoutinePreset> Routines { get; set; } = [];
    public List<SavedMealFavorite> MealFavorites { get; set; } = [];
    public List<BirthdayEntry> Birthdays { get; set; } = [];
    public List<FamilyPing> Pings { get; set; } = [];
}
