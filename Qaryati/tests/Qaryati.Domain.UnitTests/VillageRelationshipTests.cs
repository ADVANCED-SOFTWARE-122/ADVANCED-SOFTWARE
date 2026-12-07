using Qaryati.Domain.Enums;
using Qaryati.Domain.Villages;

namespace Qaryati.Domain.UnitTests;

public class VillageRelationshipTests
{
    [Fact]
    public void NewVillageRelationship_Defaults_AreExpected()
    {
        var relationship = new VillageRelationship();

        Assert.Equal(0, relationship.VillageId);
        Assert.Equal(0, relationship.RelatedVillageId);
        Assert.Equal(default(VillageRelationshipType), relationship.Type);
    }
}
