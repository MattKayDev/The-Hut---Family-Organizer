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

public class HutSettings
{
    public string HouseholdName { get; set; } = "The Hut";
    public HutThemeMode Theme { get; set; } = HutThemeMode.Warm;
    public bool EnableSeasonalEffects { get; set; } = true;
    public bool KeepScreenAwake { get; set; } = true;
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
}
