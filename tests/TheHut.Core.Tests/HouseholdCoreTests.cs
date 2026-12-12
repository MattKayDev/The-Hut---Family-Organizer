using TheHut.Shared.Models;
using TheHut.Shared.Services;
using TheHut.UI.Services;

namespace TheHut.Core.Tests;

public class HouseholdCoreTests
{
    [Fact]
    public void DemoSnapshot_HasConsistentHouseholdScoping_AndOwnerConfigured()
    {
        var snap = DemoDataFactory.CreateDemoSnapshot();

        Assert.NotEqual(Guid.Empty, snap.Household.Id);
        Assert.True(snap.Members.Count >= 4);
        Assert.Single(snap.Members, m => m.IsOwner);
        Assert.All(snap.Members, m => Assert.Equal(snap.Household.Id, m.HouseholdId));
        Assert.All(snap.Events, e => Assert.Equal(snap.Household.Id, e.HouseholdId));
        Assert.All(snap.Chores, c => Assert.Equal(snap.Household.Id, c.HouseholdId));
        Assert.All(snap.SmartDevices, d => Assert.Equal(snap.Household.Id, d.HouseholdId));
    }

    [Fact]
    public void DemoSnapshot_PrivateGiftIdeas_AreIsolatedPerParent()
    {
        var snap = DemoDataFactory.CreateDemoSnapshot();
        var matt = snap.Members.Single(m => m.Name == "Matt");
        var sarah = snap.Members.Single(m => m.Name == "Sarah");

        Assert.NotEqual(matt.PersonalPin, sarah.PersonalPin);

        var sarahBirthday = snap.Birthdays.Single(b => b.PersonName == "Sarah");
        var mattGiftIdeasForSarah = sarahBirthday.PrivateGiftIdeas.Where(g => g.OwnerMemberId == matt.Id).ToList();
        var sarahOwnGiftIdeasForSarah = sarahBirthday.PrivateGiftIdeas.Where(g => g.OwnerMemberId == sarah.Id).ToList();

        Assert.NotEmpty(mattGiftIdeasForSarah);
        Assert.Empty(sarahOwnGiftIdeasForSarah);
    }

    [Fact]
    public void ThemePackProvider_ReturnsValidPackForEveryThemeMode()
    {
        foreach (var mode in Enum.GetValues<HutThemeMode>())
        {
            var pack = ThemePackProvider.Get(mode);
            Assert.False(string.IsNullOrWhiteSpace(pack.BrandIcon));
            Assert.False(string.IsNullOrWhiteSpace(pack.TodayLabel));
            Assert.False(string.IsNullOrWhiteSpace(pack.SmartHomeLabel));
            Assert.False(string.IsNullOrWhiteSpace(pack.CurrencyName));
        }

        var wiz = ThemePackProvider.Get(HutThemeMode.Wizarding);
        Assert.Equal("Marauder's Map", wiz.SmartHomeLabel);
        Assert.Equal("The Owlery", wiz.CorkboardLabel);
        Assert.Equal("Galleons", wiz.CurrencyName);
    }

    [Fact]
    public void DaysUntilBirthday_HandlesTodayAndFutureDates()
    {
        var today = DateTime.Today;
        var bToday = new BirthdayEntry { PersonName = "Today", Month = today.Month, Day = today.Day };
        Assert.Equal(0, HutAppState.DaysUntilBirthday(bToday));

        var inTenDays = today.AddDays(10);
        var bFuture = new BirthdayEntry { PersonName = "Future", Month = inTenDays.Month, Day = inTenDays.Day };
        Assert.Equal(10, HutAppState.DaysUntilBirthday(bFuture));
    }

    [Fact]
    public void DemoSnapshot_IncludesAllReleaseLifeImprovementCollections()
    {
        var snap = DemoDataFactory.CreateDemoSnapshot();
        Assert.NotEmpty(snap.BinReminders);
        Assert.NotEmpty(snap.Routines);
        Assert.NotEmpty(snap.MealFavorites);
        Assert.NotEmpty(snap.Birthdays);
        Assert.NotEmpty(snap.Rewards);
        Assert.NotEmpty(snap.Photos);
    }
}
