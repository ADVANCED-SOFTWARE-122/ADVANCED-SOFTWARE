using Qaryati.Domain.Enums;
using Qaryati.Domain.Heritage;

namespace Qaryati.Domain.UnitTests;

public class CulturalCharacteristicTests
{
    [Fact]
    public void Constructor_SetsProperties()
    {
        var characteristic = new CulturalCharacteristic(7, "Dabke", CulturalCharacteristicType.Music, "Traditional dance");

        Assert.Equal(7, characteristic.VillageId);
        Assert.Equal("Dabke", characteristic.Name);
        Assert.Equal(CulturalCharacteristicType.Music, characteristic.Type);
        Assert.Equal("Traditional dance", characteristic.Description);
    }

    [Fact]
    public void Constructor_NullDescription_Allowed()
    {
        var characteristic = new CulturalCharacteristic(1, "Food", CulturalCharacteristicType.Food);

        Assert.Null(characteristic.Description);
    }
}
