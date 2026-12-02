using Qaryati.Domain.Enums;
using Qaryati.Domain.Facilities;

namespace Qaryati.Domain.UnitTests;

public class PublicFacilityTests
{
    [Fact]
    public void Constructor_SetsProperties()
    {
        var facility = new PublicFacility(3, "School", FacilityType.School, "desc", "center", 32.1, 35.2);

        Assert.Equal(3, facility.VillageId);
        Assert.Equal("School", facility.Name);
        Assert.Equal(FacilityType.School, facility.Type);
        Assert.Equal("desc", facility.Description);
        Assert.Equal("center", facility.LocationDescription);
        Assert.Equal(32.1, facility.Latitude);
        Assert.Equal(35.2, facility.Longitude);
    }

    [Fact]
    public void Update_ChangesMutableFields()
    {
        var facility = new PublicFacility(1, "Old", FacilityType.Other);

        facility.Update("Clinic", FacilityType.Clinic, "d", "loc", 1.1, 2.2);

        Assert.Equal("Clinic", facility.Name);
        Assert.Equal(FacilityType.Clinic, facility.Type);
        Assert.Equal("d", facility.Description);
        Assert.Equal("loc", facility.LocationDescription);
        Assert.Equal(1.1, facility.Latitude);
        Assert.Equal(2.2, facility.Longitude);
        Assert.Equal(1, facility.VillageId);
    }
}
