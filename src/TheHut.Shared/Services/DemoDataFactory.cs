using TheHut.Shared.Models;

namespace TheHut.Shared.Services;

public static class DemoDataFactory
{
    public static HutStateSnapshot CreateDemoSnapshot()
    {
        var today = DateTime.Today;
        var todayDate = DateOnly.FromDateTime(today);
        var household = new Household
        {
            Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
            Name = "The Hut",
            Timezone = "Europe/London"
        };

        var dad = new FamilyMember
        {
            Id = Guid.Parse("22222222-2222-2222-2222-222222222201"),
            HouseholdId = household.Id,
            Name = "Matt",
            Avatar = "🧔",
            ColorHex = "#3B82F6",
            Role = MemberRole.Parent,
            IsOwner = true,
            PersonalPin = "1111",
            StarsBalance = 0
        };
        var mom = new FamilyMember
        {
            Id = Guid.Parse("22222222-2222-2222-2222-222222222202"),
            HouseholdId = household.Id,
            Name = "Sarah",
            Avatar = "👩",
            ColorHex = "#EC4899",
            Role = MemberRole.Parent,
            PersonalPin = "2222",
            StarsBalance = 0
        };
        var leo = new FamilyMember
        {
            Id = Guid.Parse("22222222-2222-2222-2222-222222222203"),
            HouseholdId = household.Id,
            Name = "Leo",
            Avatar = "🦊",
            ColorHex = "#F59E0B",
            Role = MemberRole.Kid,
            StarsBalance = 14
        };
        var maya = new FamilyMember
        {
            Id = Guid.Parse("22222222-2222-2222-2222-222222222204"),
            HouseholdId = household.Id,
            Name = "Maya",
            Avatar = "🦋",
            ColorHex = "#10B981",
            Role = MemberRole.Kid,
            StarsBalance = 18
        };

        var kitchen = new Room { Id = Guid.Parse("33333333-3333-3333-3333-333333333301"), HouseholdId = household.Id, Name = "Kitchen", Icon = "🍳", ColorHex = "#D97757" };
        var livingRoom = new Room { Id = Guid.Parse("33333333-3333-3333-3333-333333333302"), HouseholdId = household.Id, Name = "Living Room", Icon = "🛋️", ColorHex = "#5B8E7D" };
        var bathroom = new Room { Id = Guid.Parse("33333333-3333-3333-3333-333333333303"), HouseholdId = household.Id, Name = "Bathroom", Icon = "🛁", ColorHex = "#4F86C6" };
        var bedrooms = new Room { Id = Guid.Parse("33333333-3333-3333-3333-333333333304"), HouseholdId = household.Id, Name = "Bedrooms", Icon = "🛏️", ColorHex = "#8B5CF6" };

        return new HutStateSnapshot
        {
            Household = household,
            Settings = new HutSettings
            {
                HouseholdName = "The Hut",
                Theme = HutThemeMode.Warm,
                KeepScreenAwake = true,
                ScreensaverIdleMinutes = 5,
                PollingIntervalSeconds = 300,
                WeatherLocationName = "London",
                WeatherLatitude = 51.5072,
                WeatherLongitude = -0.1276,
                IsDemoMode = true
            },
            Members = [dad, mom, leo, maya],
            Rooms = [kitchen, livingRoom, bathroom, bedrooms],
            Events =
            [
                new CalendarEvent
                {
                    HouseholdId = household.Id,
                    Title = "School Drop-off",
                    Location = "Oakwood Primary",
                    StartLocal = today.AddHours(8).AddMinutes(20),
                    EndLocal = today.AddHours(8).AddMinutes(50),
                    MemberId = dad.Id,
                    Recurrence = EventRecurrence.Daily
                },
                new CalendarEvent
                {
                    HouseholdId = household.Id,
                    Title = "Football Practice",
                    Location = "Greenfield Park",
                    StartLocal = today.AddHours(16).AddMinutes(30),
                    EndLocal = today.AddHours(17).AddMinutes(45),
                    MemberId = leo.Id,
                    Recurrence = EventRecurrence.Weekly
                },
                new CalendarEvent
                {
                    HouseholdId = household.Id,
                    Title = "Dentist Checkup",
                    Location = "High Street Dental",
                    StartLocal = today.AddDays(1).AddHours(10).AddMinutes(30),
                    EndLocal = today.AddDays(1).AddHours(11).AddMinutes(15),
                    MemberId = mom.Id
                },
                new CalendarEvent
                {
                    HouseholdId = household.Id,
                    Title = "Piano Lesson",
                    Location = "Community Music Room",
                    StartLocal = today.AddDays(2).AddHours(15).AddMinutes(45),
                    EndLocal = today.AddDays(2).AddHours(16).AddMinutes(30),
                    MemberId = maya.Id,
                    Recurrence = EventRecurrence.Weekly
                },
                new CalendarEvent
                {
                    HouseholdId = household.Id,
                    Title = "Family Movie Night",
                    Description = "Popcorn & blankets in the living room!",
                    StartLocal = today.AddDays(3).AddHours(19),
                    EndLocal = today.AddDays(3).AddHours(21),
                    CustomColorHex = "#D97757"
                },
                new CalendarEvent
                {
                    HouseholdId = household.Id,
                    Title = "Lake District Cabin Trip",
                    Description = "Weekend cabin getaway",
                    StartLocal = today.AddDays(12),
                    EndLocal = today.AddDays(14),
                    IsAllDay = true,
                    ShowCountdown = true,
                    CustomColorHex = "#0EA5E9"
                },
                new CalendarEvent
                {
                    HouseholdId = household.Id,
                    Title = "Maya's Birthday Party",
                    Location = "Home & Garden",
                    StartLocal = today.AddDays(24).AddHours(13),
                    EndLocal = today.AddDays(24).AddHours(16),
                    MemberId = maya.Id,
                    ShowCountdown = true
                }
            ],
            Chores =
            [
                new ChoreItem
                {
                    HouseholdId = household.Id,
                    Title = "Make bed & tidy desk",
                    AssignedMemberId = leo.Id,
                    RoomId = bedrooms.Id,
                    Cadence = ChoreCadence.Recurring,
                    IntervalDays = 1,
                    TimeOfDay = RoutineTimeOfDay.Morning,
                    StarReward = 2,
                    DueDate = todayDate,
                    TotalCompletions = 12
                },
                new ChoreItem
                {
                    HouseholdId = household.Id,
                    Title = "Brush teeth & pack backpack",
                    AssignedMemberId = maya.Id,
                    RoomId = bedrooms.Id,
                    Cadence = ChoreCadence.Recurring,
                    IntervalDays = 1,
                    TimeOfDay = RoutineTimeOfDay.Morning,
                    StarReward = 2,
                    DueDate = todayDate,
                    IsCompletedForCycle = true,
                    LastCompletedUtc = DateTime.UtcNow.AddHours(-2),
                    LastCompletedByMemberId = maya.Id,
                    TotalCompletions = 19
                },
                new ChoreItem
                {
                    HouseholdId = household.Id,
                    Title = "Practice piano (15 mins)",
                    AssignedMemberId = maya.Id,
                    RoomId = livingRoom.Id,
                    Cadence = ChoreCadence.Recurring,
                    IntervalDays = 1,
                    TimeOfDay = RoutineTimeOfDay.Afternoon,
                    StarReward = 3,
                    DueDate = todayDate,
                    TotalCompletions = 8
                },
                new ChoreItem
                {
                    HouseholdId = household.Id,
                    Title = "Empty the dishwasher",
                    AssignedMemberId = dad.Id,
                    RoomId = kitchen.Id,
                    Cadence = ChoreCadence.OnDemand,
                    StarReward = 0,
                    TotalCompletions = 21,
                    LastCompletedUtc = DateTime.UtcNow.AddDays(-1),
                    LastCompletedByMemberId = dad.Id
                },
                new ChoreItem
                {
                    HouseholdId = household.Id,
                    Title = "Wipe kitchen counters & hob",
                    AssignedMemberId = mom.Id,
                    RoomId = kitchen.Id,
                    Cadence = ChoreCadence.Recurring,
                    IntervalDays = 1,
                    TimeOfDay = RoutineTimeOfDay.Evening,
                    StarReward = 0,
                    DueDate = todayDate,
                    TotalCompletions = 24,
                    LastCompletedUtc = DateTime.UtcNow.AddDays(-1),
                    LastCompletedByMemberId = mom.Id
                },
                new ChoreItem
                {
                    HouseholdId = household.Id,
                    Title = "Vacuum living room rug",
                    RoomId = livingRoom.Id,
                    Cadence = ChoreCadence.Recurring,
                    IntervalDays = 7,
                    StarReward = 0,
                    DueDate = todayDate.AddDays(2),
                    TotalCompletions = 6,
                    LastCompletedUtc = DateTime.UtcNow.AddDays(-5),
                    LastCompletedByMemberId = dad.Id
                },
                new ChoreItem
                {
                    HouseholdId = household.Id,
                    Title = "Clean bathroom mirrors & sink",
                    RoomId = bathroom.Id,
                    Cadence = ChoreCadence.Recurring,
                    IntervalDays = 7,
                    StarReward = 0,
                    DueDate = todayDate.AddDays(-1),
                    TotalCompletions = 5,
                    LastCompletedUtc = DateTime.UtcNow.AddDays(-8),
                    LastCompletedByMemberId = mom.Id
                },
                new ChoreItem
                {
                    HouseholdId = household.Id,
                    Title = "Mount tablet charger cable neatly",
                    AssignedMemberId = dad.Id,
                    RoomId = kitchen.Id,
                    Cadence = ChoreCadence.OneTime,
                    StarReward = 0,
                    DueDate = todayDate.AddDays(3)
                }
            ],
            Rewards =
            [
                new RewardItem { HouseholdId = household.Id, Title = "Pick Friday Movie", Icon = "🎬", StarCost = 10, Description = "You hold the remote!" },
                new RewardItem { HouseholdId = household.Id, Title = "30 Min Extra Gaming", Icon = "🎮", StarCost = 12, Description = "Weekend bonus screen time" },
                new RewardItem { HouseholdId = household.Id, Title = "Ice Cream Trip", Icon = "🍦", StarCost = 20, Description = "Family trip to the ice cream shop" },
                new RewardItem { HouseholdId = household.Id, Title = "Stay Up 30 Mins Late", Icon = "🌙", StarCost = 15, Description = "Friday or Saturday night" }
            ],
            Meals =
            [
                new MealEntry { HouseholdId = household.Id, Date = todayDate, Slot = MealSlot.Breakfast, Title = "Oats, Berries & Honey" },
                new MealEntry { HouseholdId = household.Id, Date = todayDate, Slot = MealSlot.Dinner, Title = "Honey Garlic Salmon & Rice", IngredientsCsv = "Salmon fillets, Jasmine rice, Broccoli, Garlic, Honey, Soy sauce" },
                new MealEntry { HouseholdId = household.Id, Date = todayDate.AddDays(1), Slot = MealSlot.Dinner, Title = "Taco Tuesday", IngredientsCsv = "Tortillas, Minced beef, Cheddar cheese, Avocado, Salsa, Lettuce" },
                new MealEntry { HouseholdId = household.Id, Date = todayDate.AddDays(2), Slot = MealSlot.Dinner, Title = "Creamy Tomato Pasta", IngredientsCsv = "Penne pasta, Passata, Double cream, Fresh basil, Parmesan" },
                new MealEntry { HouseholdId = household.Id, Date = todayDate.AddDays(3), Slot = MealSlot.Dinner, Title = "Homemade Pizza Night", IngredientsCsv = "Pizza dough, Mozzarella, Pepperoni, Olives, Tomato sauce" },
                new MealEntry { HouseholdId = household.Id, Date = todayDate.AddDays(4), Slot = MealSlot.Dinner, Title = "Roast Chicken & Veggies", IngredientsCsv = "Whole chicken, Potatoes, Carrots, Rosemary" }
            ],
            ListItems =
            [
                new SharedListItem { HouseholdId = household.Id, ListType = SharedListType.Grocery, Category = "Dairy", Title = "Whole Milk (2L)", AddedByMemberId = mom.Id },
                new SharedListItem { HouseholdId = household.Id, ListType = SharedListType.Grocery, Category = "Produce", Title = "Bananas & Apples", AddedByMemberId = dad.Id },
                new SharedListItem { HouseholdId = household.Id, ListType = SharedListType.Grocery, Category = "Produce", Title = "Broccoli & Avocados", AddedByMemberId = mom.Id },
                new SharedListItem { HouseholdId = household.Id, ListType = SharedListType.Grocery, Category = "Bakery", Title = "Sourdough Loaf", IsChecked = true, AddedByMemberId = dad.Id },
                new SharedListItem { HouseholdId = household.Id, ListType = SharedListType.Todo, Category = "Home", Title = "Book car MOT for next month", AddedByMemberId = dad.Id },
                new SharedListItem { HouseholdId = household.Id, ListType = SharedListType.Todo, Category = "School", Title = "Sign Leo's field trip form", AddedByMemberId = mom.Id },
                new SharedListItem { HouseholdId = household.Id, ListType = SharedListType.Packing, Category = "Cabin Trip", Title = "Hiking boots & rain jackets", AddedByMemberId = dad.Id }
            ],
            Notes =
            [
                new CorkboardNote
                {
                    HouseholdId = household.Id,
                    AuthorMemberId = mom.Id,
                    Content = "Don't forget Leo's football kit is washed and hanging by the back door! ⚽",
                    ColorHex = "#FEF3C7",
                    IsPinned = true
                },
                new CorkboardNote
                {
                    HouseholdId = household.Id,
                    AuthorMemberId = dad.Id,
                    Content = "Welcome to The Hut! Tap any chore to check it off, or leave a doodle on the Corkboard. 🏡",
                    ColorHex = "#DBEAFE",
                    IsPinned = false
                }
            ],
            Photos =
            [
                new PhotoItem
                {
                    HouseholdId = household.Id,
                    Title = "Autumn Forest Walk",
                    Caption = "Sunday morning trail",
                    AlbumName = "Family Adventures",
                    Source = PhotoSourceProvider.Demo,
                    ImageUrl = "https://images.unsplash.com/photo-1507525428034-b723cf961d3e?auto=format&fit=crop&w=1400&q=80",
                    TakenAt = today.AddDays(-20)
                },
                new PhotoItem
                {
                    HouseholdId = household.Id,
                    Title = "Mountain Cabin Sunset",
                    Caption = "Golden hour over the valley",
                    AlbumName = "Family Adventures",
                    Source = PhotoSourceProvider.Demo,
                    ImageUrl = "https://images.unsplash.com/photo-1506744038136-46273834b3fb?auto=format&fit=crop&w=1400&q=80",
                    TakenAt = today.AddDays(-45)
                },
                new PhotoItem
                {
                    HouseholdId = household.Id,
                    Title = "Cozy Evening Lights",
                    Caption = "Warm winter night",
                    AlbumName = "Home Moments",
                    Source = PhotoSourceProvider.Demo,
                    ImageUrl = "https://images.unsplash.com/photo-1513694203232-719a280e022f?auto=format&fit=crop&w=1400&q=80",
                    TakenAt = today.AddDays(-10)
                }
            ],
            SmartDevices =
            [
                new SmartDevice
                {
                    HouseholdId = household.Id,
                    Name = "Kitchen Ceiling Lights",
                    RoomName = "Kitchen",
                    DeviceType = SmartDeviceType.LightSwitch,
                    Provider = SmartDeviceProvider.TapoDirect,
                    Model = "Tapo S500D",
                    LocalIpAddress = "192.168.1.101",
                    IsOn = true,
                    BrightnessPercent = 90
                },
                new SmartDevice
                {
                    HouseholdId = household.Id,
                    Name = "Living Room Floor Lamp",
                    RoomName = "Living Room",
                    DeviceType = SmartDeviceType.LightBulb,
                    Provider = SmartDeviceProvider.TapoDirect,
                    Model = "Tapo L530E",
                    LocalIpAddress = "192.168.1.102",
                    IsOn = true,
                    BrightnessPercent = 65
                },
                new SmartDevice
                {
                    HouseholdId = household.Id,
                    Name = "Coffee Machine Plug",
                    RoomName = "Kitchen",
                    DeviceType = SmartDeviceType.SmartPlug,
                    Provider = SmartDeviceProvider.TapoDirect,
                    Model = "Tapo P110",
                    LocalIpAddress = "192.168.1.103",
                    IsOn = false
                },
                new SmartDevice
                {
                    HouseholdId = household.Id,
                    Name = "Hallway Lamp",
                    RoomName = "Hallway",
                    DeviceType = SmartDeviceType.LightBulb,
                    Provider = SmartDeviceProvider.HomeAssistant,
                    Model = "HA Light",
                    ExternalEntityId = "light.hallway_lamp",
                    IsOn = false,
                    BrightnessPercent = 50
                },
                new SmartDevice
                {
                    HouseholdId = household.Id,
                    Name = "Front Door Camera",
                    RoomName = "Outdoor",
                    DeviceType = SmartDeviceType.Camera,
                    Provider = SmartDeviceProvider.TapoDirect,
                    Model = "Tapo C310",
                    LocalIpAddress = "192.168.1.110",
                    IsOn = true,
                    StreamOrSnapshotUrl = "https://images.unsplash.com/photo-1564013799919-ab600027ffc6?auto=format&fit=crop&w=900&q=80"
                },
                new SmartDevice
                {
                    HouseholdId = household.Id,
                    Name = "Garden & Patio Camera",
                    RoomName = "Outdoor",
                    DeviceType = SmartDeviceType.Camera,
                    Provider = SmartDeviceProvider.TapoDirect,
                    Model = "Tapo C210",
                    LocalIpAddress = "192.168.1.111",
                    IsOn = true,
                    StreamOrSnapshotUrl = "https://images.unsplash.com/photo-1558036117-15d82a90b9b1?auto=format&fit=crop&w=900&q=80"
                }
            ],
            BinReminders =
            [
                new BinReminder
                {
                    HouseholdId = household.Id,
                    Label = "Recycling & Food Waste Bins",
                    Icon = "♻️",
                    ColorHex = "#10B981",
                    CollectionDay = today.AddDays(1).DayOfWeek,
                    RemindEveningBefore = true
                },
                new BinReminder
                {
                    HouseholdId = household.Id,
                    Label = "Garden Waste Bin",
                    Icon = "🌿",
                    ColorHex = "#84CC16",
                    CollectionDay = today.AddDays(3).DayOfWeek,
                    RemindEveningBefore = true
                }
            ],
            Routines =
            [
                new RoutinePreset
                {
                    HouseholdId = household.Id,
                    Title = "Morning School Routine",
                    Icon = "🎒",
                    TargetMinutes = 20,
                    Steps = ["Brush teeth & wash face", "Get dressed", "Eat breakfast", "Pack school bag & water bottle", "Put on shoes & coat"]
                },
                new RoutinePreset
                {
                    HouseholdId = household.Id,
                    Title = "Bedtime Wind-Down",
                    Icon = "🌙",
                    TargetMinutes = 15,
                    Steps = ["Tidy up toys", "Put on pyjamas", "Brush teeth", "Pick a bedtime story", "Lights out & cozy"]
                }
            ],
            MealFavorites =
            [
                new SavedMealFavorite { HouseholdId = household.Id, Title = "Honey Garlic Salmon & Rice", IngredientsCsv = "Salmon fillets, Jasmine rice, Broccoli, Garlic, Honey, Soy sauce", Tag = "Healthy" },
                new SavedMealFavorite { HouseholdId = household.Id, Title = "Taco Tuesday", IngredientsCsv = "Tortillas, Minced beef, Cheddar cheese, Avocado, Salsa, Lettuce", Tag = "Quick" },
                new SavedMealFavorite { HouseholdId = household.Id, Title = "Homemade Pizza Night", IngredientsCsv = "Pizza dough, Mozzarella, Pepperoni, Olives, Tomato sauce", Tag = "Friday Fun" },
                new SavedMealFavorite { HouseholdId = household.Id, Title = "Creamy Chicken Pesto Pasta", IngredientsCsv = "Pasta, Chicken breast, Green pesto, Cherry tomatoes, Parmesan", Tag = "20 Min" },
                new SavedMealFavorite { HouseholdId = household.Id, Title = "Teriyaki Stir-Fry Noodles", IngredientsCsv = "Egg noodles, Bell peppers, Pak choi, Teriyaki sauce, Sesame seeds", Tag = "Quick" },
                new SavedMealFavorite { HouseholdId = household.Id, Title = "Sunday Roast Chicken", IngredientsCsv = "Whole chicken, Potatoes, Carrots, Gravy, Rosemary", Tag = "Comfort" }
            ],
            Birthdays =
            [
                new BirthdayEntry
                {
                    HouseholdId = household.Id,
                    PersonName = "Maya",
                    Month = today.AddDays(24).Month,
                    Day = today.AddDays(24).Day,
                    BirthYear = today.Year - 8,
                    PrivateGiftIdeas =
                    [
                        new PrivateGiftIdea { OwnerMemberId = dad.Id, Idea = "Lego Botanical Garden set" },
                        new PrivateGiftIdea { OwnerMemberId = mom.Id, Idea = "Watercolour art kit & sketchbook" }
                    ]
                },
                new BirthdayEntry
                {
                    HouseholdId = household.Id,
                    PersonName = "Sarah",
                    Month = today.AddDays(42).Month,
                    Day = today.AddDays(42).Day,
                    PrivateGiftIdeas =
                    [
                        new PrivateGiftIdea { OwnerMemberId = dad.Id, Idea = "Spa day voucher + noise-cancelling headphones (secret!)" }
                    ]
                },
                new BirthdayEntry
                {
                    HouseholdId = household.Id,
                    PersonName = "Matt",
                    Month = today.AddDays(65).Month,
                    Day = today.AddDays(65).Day,
                    PrivateGiftIdeas =
                    [
                        new PrivateGiftIdea { OwnerMemberId = mom.Id, Idea = "Raspberry Pi 5 case + specialty coffee beans (secret!)" }
                    ]
                }
            ]
        };
    }
}
