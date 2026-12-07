using Qaryati.Domain.Geography;

namespace Qaryati.Domain.UnitTests;

public class VillageLocationTests
{
    [Fact]
    public void NewVillageLocation_Defaults_AreExpected()
    {
        var location = new VillageLocation();

        Assert.Equal(0, location.VillageId);
        Assert.Null(location.Latitude);
        Assert.Null(location.Longitude);
        Assert.Null(location.Description);
        Assert.Null(location.Elevation);
        Assert.Null(location.Area);
    }
}
