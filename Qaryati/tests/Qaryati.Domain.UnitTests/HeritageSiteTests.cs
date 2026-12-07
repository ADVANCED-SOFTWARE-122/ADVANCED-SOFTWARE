using Qaryati.Domain.Enums;
using Qaryati.Domain.Heritage;

namespace Qaryati.Domain.UnitTests;

public class HeritageSiteTests
{
    [Fact]
    public void NewHeritageSite_Defaults_AreExpected()
    {
        var site = new HeritageSite();

        Assert.Equal(string.Empty, site.Name);
        Assert.Null(site.Description);
        Assert.Equal(default(HeritageSiteType), site.Type);
        Assert.Null(site.Latitude);
        Assert.Null(site.Longitude);
    }
}
