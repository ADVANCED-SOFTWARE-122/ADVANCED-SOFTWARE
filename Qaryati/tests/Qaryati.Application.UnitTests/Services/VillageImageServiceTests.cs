
using Moq;
using Xunit;
using Qaryati.Application.Services.Classes;
using Qaryati.Application.Villages.Interfaces;
using Qaryati.Domain.Villages;

namespace Qaryati.Application.UnitTests.Services;

public class VillageImageServiceTests
{
    private readonly Mock<IVillageImageRepository> _repository = new();
    private readonly Mock<IVillageImageStorage> _storage = new();

    private VillageImageService Create()
    {
        return new VillageImageService(_repository.Object, _storage.Object);
    }

    [Fact]
    public async Task GetAllAsync_NoImages_ReturnsEmptyList()
    {
        int villageId = 1;

        _repository.Setup(x => x.GetAllAsync(villageId)).ReturnsAsync(new List<VillageImage>());

        var result = await Create().GetAllAsync(villageId);

        Assert.NotNull(result);
        Assert.Empty(result);

        _repository.Verify(x => x.GetAllAsync(villageId), Times.Once);
        _repository.VerifyNoOtherCalls();
        _storage.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task GetAllAsync_OneImage_ReturnsImage()
    {
        int villageId = 1;

        var image = new VillageImage
        {
            Id = 1,
            VillageId = villageId,
            Title = "Village View",
            Description = "A beautiful village view",
            FileName = "village.jpg",
            ContentType = "image/jpeg",
            FileSize = 2048,
            CreatedAtUtc = DateTime.UtcNow
        };

        _repository.Setup(x => x.GetAllAsync(villageId)).ReturnsAsync(new List<VillageImage> { image });

        var result = await Create().GetAllAsync(villageId);

        Assert.Single(result);
        Assert.Equal(image.Id, result[0].Id);
        Assert.Equal(image.VillageId, result[0].VillageId);
        Assert.Equal(image.Title, result[0].Title);
        Assert.Equal(image.Description, result[0].Description);
        Assert.Equal(image.ContentType, result[0].ContentType);
        Assert.Equal(image.FileSize, result[0].FileSize);
        Assert.Equal(image.CreatedAtUtc, result[0].CreatedAtUtc);

        _repository.Verify(x => x.GetAllAsync(villageId), Times.Once);
        _repository.VerifyNoOtherCalls();
        _storage.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task GetAllAsync_MultipleImages_ReturnsAllImages()
    {
        int villageId = 1;

        var images = new List<VillageImage>
        {
            new VillageImage
            {
                Id = 1,
                VillageId = villageId,
                Title = "Village View",
                FileName = "village1.jpg",
                ContentType = "image/jpeg",
                FileSize = 2048
            },
            new VillageImage
            {
                Id = 2,
                VillageId = villageId,
                Title = "Village Street",
                FileName = "village2.png",
                ContentType = "image/png",
                FileSize = 4096
            },
            new VillageImage
            {
                Id = 3,
                VillageId = villageId,
                Title = "Village Houses",
                FileName = "village3.jpg",
                ContentType = "image/jpeg",
                FileSize = 3072
            }
        };

        _repository.Setup(x => x.GetAllAsync(villageId)).ReturnsAsync(images);

        var result = await Create().GetAllAsync(villageId);

        Assert.Equal(3, result.Count);

        Assert.Equal(1, result[0].Id);
        Assert.Equal("Village View", result[0].Title);

        Assert.Equal(2, result[1].Id);
        Assert.Equal("Village Street", result[1].Title);

        Assert.Equal(3, result[2].Id);
        Assert.Equal("Village Houses", result[2].Title);

        _repository.Verify(x => x.GetAllAsync(villageId), Times.Once);
        _repository.VerifyNoOtherCalls();
        _storage.VerifyNoOtherCalls();
    }


    [Fact]
    public async Task GetByIdAsync_ImageDoesNotExist_ReturnsNull()
    {
        int villageId = 1;
        int id = 2;

        _repository.Setup(x => x.GetByIdAsync(id)).ReturnsAsync((VillageImage?)null);

        var result = await Create().GetByIdAsync(villageId, id);

        Assert.Null(result);

        _repository.Verify(x => x.GetByIdAsync(id), Times.Once);
        _repository.VerifyNoOtherCalls();
        _storage.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task GetByIdAsync_ImageBelongsToDifferentVillage_ReturnsNull()
    {
        int villageId = 1;
        int id = 2;

        var image = new VillageImage
        {
            Id = id,
            VillageId = 3,
            Title = "Village View",
            FileName = "village.jpg",
            ContentType = "image/jpeg",
            FileSize = 2048
        };

        _repository.Setup(x => x.GetByIdAsync(id)).ReturnsAsync(image);

        var result = await Create().GetByIdAsync(villageId, id);

        Assert.Null(result);

        _repository.Verify(x => x.GetByIdAsync(id), Times.Once);
        _repository.VerifyNoOtherCalls();
        _storage.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task GetByIdAsync_ImageExists_ReturnsImage()
    {
        int villageId = 1;
        int id = 2;

        var image = new VillageImage
        {
            Id = id,
            VillageId = villageId,
            Title = "Village View",
            Description = "A beautiful village view",
            FileName = "village.jpg",
            ContentType = "image/jpeg",
            FileSize = 2048,
            CreatedAtUtc = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
        };

        _repository.Setup(x => x.GetByIdAsync(id)).ReturnsAsync(image);

        var result = await Create().GetByIdAsync(villageId, id);

        Assert.NotNull(result);
        Assert.Equal(image.Id, result.Id);
        Assert.Equal(image.VillageId, result.VillageId);
        Assert.Equal(image.Title, result.Title);
        Assert.Equal(image.Description, result.Description);
        Assert.Equal(image.ContentType, result.ContentType);
        Assert.Equal(image.FileSize, result.FileSize);
        Assert.Equal(image.CreatedAtUtc, result.CreatedAtUtc);

        _repository.Verify(x => x.GetByIdAsync(id), Times.Once);
        _repository.VerifyNoOtherCalls();
        _storage.VerifyNoOtherCalls();
    }

}
