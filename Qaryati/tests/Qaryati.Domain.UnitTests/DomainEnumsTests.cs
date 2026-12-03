using Qaryati.Domain.Enums;

namespace Qaryati.Domain.UnitTests;

public class DomainEnumsTests
{
    [Fact]
    public void AuditAction_HasExpectedValues()
    {
        Assert.Equal(new[] { 0, 1, 2, 3, 4 }, Enum.GetValues<AuditAction>().Cast<int>().ToArray());
    }

    [Fact]
    public void VillageNameType_ContainsExpectedMembers()
    {
        Assert.Contains(VillageNameType.Alternative, Enum.GetValues<VillageNameType>());
        Assert.Contains(VillageNameType.Historical, Enum.GetValues<VillageNameType>());
    }

    [Fact]
    public void VillageRelationshipType_ContainsExpectedMembers()
    {
        var values = Enum.GetValues<VillageRelationshipType>();
        Assert.Contains(VillageRelationshipType.Nearby, values);
        Assert.Contains(VillageRelationshipType.Administrative, values);
    }

    [Fact]
    public void DomainEnums_AreDefined()
    {
        Assert.True(Enum.IsDefined(EconomicActivityType.Agriculture));
        Assert.True(Enum.IsDefined(FacilityType.School));
        Assert.True(Enum.IsDefined(HeritageSiteType.Archaeological));
        Assert.True(Enum.IsDefined(CulturalCharacteristicType.Music));
    }
}
