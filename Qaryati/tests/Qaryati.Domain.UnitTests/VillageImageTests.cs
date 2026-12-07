using Qaryati.Domain.Villages;

namespace Qaryati.Domain.UnitTests;

public class VillageImageTests
{
    [Fact]
    public void NewVillageImage_Defaults_AreExpected()
    {
        var image = new VillageImage();

        Assert.Equal(string.Empty, image.Title);
        Assert.Null(image.Description);
        Assert.Equal(string.Empty, image.FileName);
        Assert.Equal(string.Empty, image.ContentType);
        Assert.Equal(0, image.FileSize);
        Assert.Equal(default, image.CreatedAtUtc);
    }
}
