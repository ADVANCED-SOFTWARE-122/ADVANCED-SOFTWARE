using Qaryati.Domain.Enums;
using Qaryati.Domain.Villages;

namespace Qaryati.Domain.UnitTests;

public class VillageNameTests
{
    [Fact]
    public void NewVillageName_Defaults_AreExpected()
    {
        var name = new VillageName();

        Assert.Equal(string.Empty, name.Name);
        Assert.Equal(string.Empty, name.Language);
        Assert.Equal(default(VillageNameType), name.Type);
        Assert.Null(name.SourceId);
        Assert.Null(name.Source);
    }
}
