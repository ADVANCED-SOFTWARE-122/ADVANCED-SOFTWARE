using Qaryati.Domain.Population;

namespace Qaryati.Domain.UnitTests;

public class PopulationRecordTests
{
    [Fact]
    public void NewPopulationRecord_Defaults_AreExpected()
    {
        var record = new PopulationRecord();

        Assert.Equal(0, record.VillageId);
        Assert.Equal(0, record.Population);
        Assert.Equal(0, record.ReferenceYear);
        Assert.Null(record.SourceId);
        Assert.Null(record.Source);
        Assert.Null(record.Notes);
    }
}
