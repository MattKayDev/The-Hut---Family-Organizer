using TheHut.Shared.Models;

namespace TheHut.UI.Services;

public record HutThemePack(
    string BrandIcon,
    string TodayLabel,
    string CalendarLabel,
    string ChoresLabel,
    string MealsLabel,
    string CorkboardLabel,
    string PhotosLabel,
    string SmartHomeLabel,
    string CurrencyIcon,
    string CurrencyName,
    string Subtitle);

public static class ThemePackProvider
{
    public static HutThemePack Get(HutThemeMode mode) => mode switch
    {
        HutThemeMode.Wizarding => new(
            BrandIcon: "🦉",
            TodayLabel: "Great Hall",
            CalendarLabel: "Time-Turner",
            ChoresLabel: "House Duties",
            MealsLabel: "Great Feast",
            CorkboardLabel: "The Owlery",
            PhotosLabel: "The Pensieve",
            SmartHomeLabel: "Marauder's Map",
            CurrencyIcon: "🪙",
            CurrencyName: "Galleons",
            Subtitle: "Parchment, gold leaf, Owlery & Marauder's Map"),

        HutThemeMode.Christmas => new(
            BrandIcon: "🎅",
            TodayLabel: "Today",
            CalendarLabel: "Advent Cal",
            ChoresLabel: "Elf Duties",
            MealsLabel: "Feast & Lists",
            CorkboardLabel: "Wish Board",
            PhotosLabel: "Memories",
            SmartHomeLabel: "Smart Home",
            CurrencyIcon: "🎁",
            CurrencyName: "Nice Points",
            Subtitle: "Pixel snow, fairy lights & Santa"),

        HutThemeMode.Halloween => new(
            BrandIcon: "🎃",
            TodayLabel: "Tonight",
            CalendarLabel: "Calendar",
            ChoresLabel: "Spooky Tasks",
            MealsLabel: "Cauldron",
            CorkboardLabel: "Spell Board",
            PhotosLabel: "Photos",
            SmartHomeLabel: "Haunted Home",
            CurrencyIcon: "🍬",
            CurrencyName: "Treats",
            Subtitle: "Twilight purple, bats, ghosts & pumpkins"),

        HutThemeMode.Easter => new(
            BrandIcon: "🐰",
            TodayLabel: "Today",
            CalendarLabel: "Calendar",
            ChoresLabel: "Chores",
            MealsLabel: "Meals & Lists",
            CorkboardLabel: "Corkboard",
            PhotosLabel: "Photos",
            SmartHomeLabel: "Smart Home",
            CurrencyIcon: "🥚",
            CurrencyName: "Eggs",
            Subtitle: "Spring pastels, bunnies & blossoms"),

        HutThemeMode.Valentines => new(
            BrandIcon: "💘",
            TodayLabel: "Today",
            CalendarLabel: "Calendar",
            ChoresLabel: "Chores",
            MealsLabel: "Meals & Lists",
            CorkboardLabel: "Love Notes",
            PhotosLabel: "Memories",
            SmartHomeLabel: "Smart Home",
            CurrencyIcon: "💖",
            CurrencyName: "Hearts",
            Subtitle: "Blush rose, love notes & roses"),

        HutThemeMode.Summer => new(
            BrandIcon: "☀️",
            TodayLabel: "Today",
            CalendarLabel: "Calendar",
            ChoresLabel: "Chores",
            MealsLabel: "Meals & Lists",
            CorkboardLabel: "Corkboard",
            PhotosLabel: "Photos",
            SmartHomeLabel: "Smart Home",
            CurrencyIcon: "🌟",
            CurrencyName: "Sun Stars",
            Subtitle: "Sunny coastal sky, palms & beach vibes"),

        HutThemeMode.Autumn => new(
            BrandIcon: "🍁",
            TodayLabel: "Today",
            CalendarLabel: "Calendar",
            ChoresLabel: "Chores",
            MealsLabel: "Harvest Plan",
            CorkboardLabel: "Corkboard",
            PhotosLabel: "Photos",
            SmartHomeLabel: "Smart Home",
            CurrencyIcon: "🌰",
            CurrencyName: "Acorns",
            Subtitle: "Harvest amber & falling leaves"),

        _ => new(
            BrandIcon: "🏡",
            TodayLabel: "Today",
            CalendarLabel: "Calendar",
            ChoresLabel: "Chores",
            MealsLabel: "Meals & Lists",
            CorkboardLabel: "Corkboard",
            PhotosLabel: "Photos",
            SmartHomeLabel: "Smart Home",
            CurrencyIcon: "⭐",
            CurrencyName: "Stars",
            Subtitle: "Cozy family organizer")
    };
}
