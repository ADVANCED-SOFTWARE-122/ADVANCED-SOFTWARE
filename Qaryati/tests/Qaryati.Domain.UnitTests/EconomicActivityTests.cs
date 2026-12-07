using Qaryati.Domain.Economy;
using Qaryati.Domain.Enums;

namespace Qaryati.Domain.UnitTests;

public class EconomicActivityTests
{
    [Fact]
    public void Constructor_SetsProperties()
    {
        var activity = new EconomicActivity(5, "Olive farming", EconomicActivityType.Agriculture, "Seasonal");

        Assert.Equal(5, activity.VillageId);
        Assert.Equal("Olive farming", activity.Name);
        Assert.Equal(EconomicActivityType.Agriculture, activity.Type);
        Assert.Equal("Seasonal", activity.Description);
    }

    [Fact]
    public void Update_ChangesMutableFields()
    {
        var activity = new EconomicActivity(1, "Old", EconomicActivityType.Other, "old");

        activity.Update("New", EconomicActivityType.Trade, "new");

        Assert.Equal("New", activity.Name);
        Assert.Equal(EconomicActivityType.Trade, activity.Type);
        Assert.Equal("new", activity.Description);
        Assert.Equal(1, activity.VillageId);
    }
}
