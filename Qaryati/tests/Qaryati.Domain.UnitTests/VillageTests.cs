using Qaryati.Domain.Villages;

namespace Qaryati.Domain.UnitTests;

public class VillageTests
{
    [Fact]
    public void NewVillage_InitializesCollections()
    {
        var village = new Village();

        Assert.NotNull(village.AlternativeNames);
        Assert.NotNull(village.Locations);
        Assert.NotNull(village.Relationships);
        Assert.NotNull(village.PopulationRecords);
        Assert.NotNull(village.HistoricalEvents);
        Assert.NotNull(village.HeritageSites);
        Assert.NotNull(village.CulturalCharacteristics);
        Assert.NotNull(village.EconomicActivities);
        Assert.NotNull(village.PublicFacilities);
        Assert.NotNull(village.Images);
        Assert.Empty(village.AlternativeNames);
        Assert.Empty(village.Images);
    }

    [Fact]
    public void NewVillage_DefaultStringProperties_AreEmpty()
    {
        var village = new Village();

        Assert.Equal(string.Empty, village.Name);
        Assert.Equal(string.Empty, village.Slug);
        Assert.Equal(string.Empty, village.Governorate);
        Assert.Null(village.Description);
    }
}
