using Qaryati.Domain.Sources;

namespace Qaryati.Domain.UnitTests;

public class InformationSourceTests
{
    [Fact]
    public void NewInformationSource_DefaultsAndCollections_AreExpected()
    {
        var source = new InformationSource();

        Assert.Equal(string.Empty, source.Title);
        Assert.Null(source.Publisher);
        Assert.Null(source.Url);
        Assert.Null(source.PublishedAtUtc);
        Assert.Equal(default, source.AccessedAtUtc);
        Assert.Null(source.Notes);
        Assert.NotNull(source.VillageNames);
        Assert.NotNull(source.PopulationRecords);
        Assert.Empty(source.VillageNames);
        Assert.Empty(source.PopulationRecords);
    }
}
