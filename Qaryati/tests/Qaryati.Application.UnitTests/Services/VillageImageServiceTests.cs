
using Moq;
using Xunit;
using Qaryati.Application.Services.Classes;
using Qaryati.Application.Villages.Interfaces;
using Qaryati.Domain.Villages;
using Microsoft.AspNetCore.Http;

namespace Qaryati.Application.UnitTests.Services;

public class VillageImageServiceTests
{
    private readonly Mock<IVillageImageRepository> _repository = new();
    private readonly Mock<IVillageImageStorage> _storage = new();

    private Mock<IFormFile> CreateFile(string fileName = "village.jpg", string contentType = "image/jpeg", long length = 2048)
    {
        var file = new Mock<IFormFile>();

        file.Setup(x => x.FileName).Returns(fileName);
        file.Setup(x => x.ContentType).Returns(contentType);
        file.Setup(x => x.Length).Returns(length);
        file.Setup(x => x.OpenReadStream()).Returns(() => new MemoryStream(new byte[10]));

        return file;
    }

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


    [Fact]
    public async Task UploadAsync_VillageDoesNotExist_ReturnsNull()
    {
        int villageId = 1;
        var file = CreateFile();

        _repository.Setup(x => x.VillageExistsAsync(villageId)).ReturnsAsync(false);

        var result = await Create().UploadAsync(villageId, file.Object, "Village View", "Description");

        Assert.Null(result);

        _repository.Verify(x => x.VillageExistsAsync(villageId), Times.Once);
        _repository.VerifyNoOtherCalls();
        _storage.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task UploadAsync_ValidFile_UploadsSuccessfully()
    {
        int villageId = 1;
        var file = CreateFile();

        _repository.Setup(x => x.VillageExistsAsync(villageId)).ReturnsAsync(true);
        _storage.Setup(x => x.SaveAsync(It.IsAny<Stream>(), ".jpg")).ReturnsAsync("saved-village.jpg");
        _repository.Setup(x => x.AddAsync(It.IsAny<VillageImage>())).Callback<VillageImage>(image => image.Id = 10).Returns(Task.CompletedTask);
        _repository.Setup(x => x.SaveChangesAsync()).Returns(Task.CompletedTask);

        var result = await Create().UploadAsync(villageId, file.Object, "  Village View  ", "  Beautiful village  ");

        Assert.NotNull(result);
        Assert.Equal(10, result.Id);
        Assert.Equal(villageId, result.VillageId);
        Assert.Equal("Village View", result.Title);
        Assert.Equal("Beautiful village", result.Description);
        Assert.Equal("image/jpeg", result.ContentType);
        Assert.Equal(2048, result.FileSize);

        _repository.Verify(x => x.VillageExistsAsync(villageId), Times.Once);
        _repository.Verify(x => x.AddAsync(It.Is<VillageImage>(i => i.Id == 10 && i.VillageId == villageId && i.Title == "Village View" && i.Description == "Beautiful village" && i.FileName == "saved-village.jpg" && i.ContentType == "image/jpeg" && i.FileSize == 2048)), Times.Once);
        _repository.Verify(x => x.SaveChangesAsync(), Times.Once);
        _repository.VerifyNoOtherCalls();
        _storage.Verify(x => x.SaveAsync(It.IsAny<Stream>(), ".jpg"), Times.Once);
        _storage.Verify(x => x.DeleteAsync(It.IsAny<string>()), Times.Never);
        _storage.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task UploadAsync_NullDescription_UploadsSuccessfully()
    {
        int villageId = 1;
        var file = CreateFile("village.png", "image/png");

        _repository.Setup(x => x.VillageExistsAsync(villageId)).ReturnsAsync(true);
        _storage.Setup(x => x.SaveAsync(It.IsAny<Stream>(), ".png")).ReturnsAsync("saved-village.png");
        _repository.Setup(x => x.AddAsync(It.IsAny<VillageImage>())).Callback<VillageImage>(image => image.Id = 11).Returns(Task.CompletedTask);
        _repository.Setup(x => x.SaveChangesAsync()).Returns(Task.CompletedTask);

        var result = await Create().UploadAsync(villageId, file.Object, "Village View", null);

        Assert.NotNull(result);
        Assert.Equal(11, result.Id);
        Assert.Null(result.Description);

        _repository.Verify(x => x.VillageExistsAsync(villageId), Times.Once);
        _repository.Verify(x => x.AddAsync(It.Is<VillageImage>(i => i.Description == null && i.FileName == "saved-village.png")), Times.Once);
        _repository.Verify(x => x.SaveChangesAsync(), Times.Once);
        _repository.VerifyNoOtherCalls();
        _storage.Verify(x => x.SaveAsync(It.IsAny<Stream>(), ".png"), Times.Once);
        _storage.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task UploadAsync_NullFile_ThrowsException()
    {
        int villageId = 1;

        var exception = await Assert.ThrowsAsync<ArgumentException>(() => Create().UploadAsync(villageId, null!, "Village View", null));

        Assert.Equal("Image file is required.", exception.Message);

        _repository.VerifyNoOtherCalls();
        _storage.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task UploadAsync_EmptyFile_ThrowsException()
    {
        int villageId = 1;
        var file = CreateFile(length: 0);

        var exception = await Assert.ThrowsAsync<ArgumentException>(() => Create().UploadAsync(villageId, file.Object, "Village View", null));

        Assert.Equal("Image file is required.", exception.Message);

        _repository.VerifyNoOtherCalls();
        _storage.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task UploadAsync_FileTooLarge_ThrowsException()
    {
        int villageId = 1;
        var file = CreateFile(length: 5 * 1024 * 1024 + 1);

        var exception = await Assert.ThrowsAsync<ArgumentException>(() => Create().UploadAsync(villageId, file.Object, "Village View", null));

        Assert.Equal("Image size must not exceed 5 MB.", exception.Message);

        _repository.VerifyNoOtherCalls();
        _storage.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task UploadAsync_InvalidExtension_ThrowsException()
    {
        int villageId = 1;
        var file = CreateFile("document.pdf", "application/pdf");

        var exception = await Assert.ThrowsAsync<ArgumentException>(() => Create().UploadAsync(villageId, file.Object, "Village View", null));

        Assert.Equal("Only JPG, PNG and WEBP images are allowed.", exception.Message);

        _repository.VerifyNoOtherCalls();
        _storage.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task UploadAsync_InvalidContentType_ThrowsException()
    {
        int villageId = 1;
        var file = CreateFile("village.jpg", "image/png");

        var exception = await Assert.ThrowsAsync<ArgumentException>(() => Create().UploadAsync(villageId, file.Object, "Village View", null));

        Assert.Equal("Invalid image content type.", exception.Message);

        _repository.VerifyNoOtherCalls();
        _storage.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task UploadAsync_InvalidTitle_ThrowsException()
    {
        int villageId = 1;
        var file = CreateFile();

        var exception = await Assert.ThrowsAsync<ArgumentException>(() => Create().UploadAsync(villageId, file.Object, "   ", null));

        Assert.Equal("Image title is required.", exception.Message);

        _repository.VerifyNoOtherCalls();
        _storage.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task UploadAsync_TitleTooLong_ThrowsException()
    {
        int villageId = 1;
        var file = CreateFile();
        string title = new string('A', 301);

        var exception = await Assert.ThrowsAsync<ArgumentException>(() => Create().UploadAsync(villageId, file.Object, title, null));

        Assert.Equal("Image title must not exceed 300 characters.", exception.Message);

        _repository.VerifyNoOtherCalls();
        _storage.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task UploadAsync_DescriptionTooLong_ThrowsException()
    {
        int villageId = 1;
        var file = CreateFile();
        string description = new string('A', 2001);

        var exception = await Assert.ThrowsAsync<ArgumentException>(() => Create().UploadAsync(villageId, file.Object, "Village View", description));

        Assert.Equal("Image description must not exceed 2000 characters.", exception.Message);

        _repository.VerifyNoOtherCalls();
        _storage.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task UploadAsync_SaveFails_DeletesUploadedFile()
    {
        int villageId = 1;
        var file = CreateFile();

        _repository.Setup(x => x.VillageExistsAsync(villageId)).ReturnsAsync(true);
        _storage.Setup(x => x.SaveAsync(It.IsAny<Stream>(), ".jpg")).ReturnsAsync("saved-village.jpg");
        _repository.Setup(x => x.AddAsync(It.IsAny<VillageImage>())).Returns(Task.CompletedTask);
        _repository.Setup(x => x.SaveChangesAsync()).ThrowsAsync(new Exception("Database error"));
        _storage.Setup(x => x.DeleteAsync("saved-village.jpg")).Returns(Task.CompletedTask);

        var exception = await Assert.ThrowsAsync<Exception>(() => Create().UploadAsync(villageId, file.Object, "Village View", null));

        Assert.Equal("Database error", exception.Message);

        _repository.Verify(x => x.VillageExistsAsync(villageId), Times.Once);
        _repository.Verify(x => x.AddAsync(It.IsAny<VillageImage>()), Times.Once);
        _repository.Verify(x => x.SaveChangesAsync(), Times.Once);
        _repository.VerifyNoOtherCalls();
        _storage.Verify(x => x.SaveAsync(It.IsAny<Stream>(), ".jpg"), Times.Once);
        _storage.Verify(x => x.DeleteAsync("saved-village.jpg"), Times.Once);
        _storage.VerifyNoOtherCalls();
    }


    [Fact]
    public async Task GetFileAsync_ImageDoesNotExist_ReturnsNull()
    {
        int villageId = 1;
        int id = 2;

        _repository.Setup(x => x.GetByIdAsync(id)).ReturnsAsync((VillageImage?)null);

        var result = await Create().GetFileAsync(villageId, id);

        Assert.Null(result);

        _repository.Verify(x => x.GetByIdAsync(id), Times.Once);
        _repository.VerifyNoOtherCalls();
        _storage.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task GetFileAsync_ImageBelongsToDifferentVillage_ReturnsNull()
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

        var result = await Create().GetFileAsync(villageId, id);

        Assert.Null(result);

        _repository.Verify(x => x.GetByIdAsync(id), Times.Once);
        _repository.VerifyNoOtherCalls();
        _storage.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task GetFileAsync_FileDoesNotExist_ReturnsNull()
    {
        int villageId = 1;
        int id = 2;

        var image = new VillageImage
        {
            Id = id,
            VillageId = villageId,
            Title = "Village View",
            FileName = "village.jpg",
            ContentType = "image/jpeg",
            FileSize = 2048
        };

        _repository.Setup(x => x.GetByIdAsync(id)).ReturnsAsync(image);
        _storage.Setup(x => x.OpenReadAsync(image.FileName)).ReturnsAsync((Stream?)null);

        var result = await Create().GetFileAsync(villageId, id);

        Assert.Null(result);

        _repository.Verify(x => x.GetByIdAsync(id), Times.Once);
        _repository.VerifyNoOtherCalls();
        _storage.Verify(x => x.OpenReadAsync(image.FileName), Times.Once);
        _storage.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task GetFileAsync_FileExists_ReturnsFileSuccessfully()
    {
        int villageId = 1;
        int id = 2;

        var image = new VillageImage
        {
            Id = id,
            VillageId = villageId,
            Title = "Village View",
            FileName = "village.jpg",
            ContentType = "image/jpeg",
            FileSize = 2048
        };

        using var stream = new MemoryStream(new byte[] { 1, 2, 3, 4, 5 });

        _repository.Setup(x => x.GetByIdAsync(id)).ReturnsAsync(image);
        _storage.Setup(x => x.OpenReadAsync(image.FileName)).ReturnsAsync(stream);

        var result = await Create().GetFileAsync(villageId, id);

        Assert.NotNull(result);
        Assert.Same(stream, result.Value.File);
        Assert.Equal("image/jpeg", result.Value.ContentType);

        _repository.Verify(x => x.GetByIdAsync(id), Times.Once);
        _repository.VerifyNoOtherCalls();
        _storage.Verify(x => x.OpenReadAsync(image.FileName), Times.Once);
        _storage.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task DeleteAsync_ImageDoesNotExist_ReturnsFalse()
    {
        int villageId = 1;
        int id = 2;

        _repository.Setup(x => x.GetByIdAsync(id)).ReturnsAsync((VillageImage?)null);

        var result = await Create().DeleteAsync(villageId, id);

        Assert.False(result);

        _repository.Verify(x => x.GetByIdAsync(id), Times.Once);
        _repository.Verify(x => x.DeleteAsync(It.IsAny<int>()), Times.Never);
        _repository.Verify(x => x.SaveChangesAsync(), Times.Never);
        _repository.VerifyNoOtherCalls();
        _storage.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task DeleteAsync_ImageBelongsToDifferentVillage_ReturnsFalse()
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

        var result = await Create().DeleteAsync(villageId, id);

        Assert.False(result);

        _repository.Verify(x => x.GetByIdAsync(id), Times.Once);
        _repository.Verify(x => x.DeleteAsync(It.IsAny<int>()), Times.Never);
        _repository.Verify(x => x.SaveChangesAsync(), Times.Never);
        _repository.VerifyNoOtherCalls();
        _storage.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task DeleteAsync_RepositoryDeleteFails_ReturnsFalse()
    {
        int villageId = 1;
        int id = 2;

        var image = new VillageImage
        {
            Id = id,
            VillageId = villageId,
            Title = "Village View",
            FileName = "village.jpg",
            ContentType = "image/jpeg",
            FileSize = 2048
        };

        _repository.Setup(x => x.GetByIdAsync(id)).ReturnsAsync(image);
        _repository.Setup(x => x.DeleteAsync(id)).ReturnsAsync(false);

        var result = await Create().DeleteAsync(villageId, id);

        Assert.False(result);

        _repository.Verify(x => x.GetByIdAsync(id), Times.Once);
        _repository.Verify(x => x.DeleteAsync(id), Times.Once);
        _repository.Verify(x => x.SaveChangesAsync(), Times.Never);
        _repository.VerifyNoOtherCalls();
        _storage.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task DeleteAsync_ImageExists_DeletesSuccessfully()
    {
        int villageId = 1;
        int id = 2;

        var image = new VillageImage
        {
            Id = id,
            VillageId = villageId,
            Title = "Village View",
            FileName = "village.jpg",
            ContentType = "image/jpeg",
            FileSize = 2048
        };

        _repository.Setup(x => x.GetByIdAsync(id)).ReturnsAsync(image);
        _repository.Setup(x => x.DeleteAsync(id)).ReturnsAsync(true);
        _repository.Setup(x => x.SaveChangesAsync()).Returns(Task.CompletedTask);
        _storage.Setup(x => x.DeleteAsync(image.FileName)).Returns(Task.CompletedTask);

        var result = await Create().DeleteAsync(villageId, id);

        Assert.True(result);

        _repository.Verify(x => x.GetByIdAsync(id), Times.Once);
        _repository.Verify(x => x.DeleteAsync(id), Times.Once);
        _repository.Verify(x => x.SaveChangesAsync(), Times.Once);
        _repository.VerifyNoOtherCalls();
        _storage.Verify(x => x.DeleteAsync(image.FileName), Times.Once);
        _storage.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task DeleteAsync_StorageDeleteFails_ThrowsException()
    {
        int villageId = 1;
        int id = 2;

        var image = new VillageImage
        {
            Id = id,
            VillageId = villageId,
            Title = "Village View",
            FileName = "village.jpg",
            ContentType = "image/jpeg",
            FileSize = 2048
        };

        _repository.Setup(x => x.GetByIdAsync(id)).ReturnsAsync(image);
        _repository.Setup(x => x.DeleteAsync(id)).ReturnsAsync(true);
        _repository.Setup(x => x.SaveChangesAsync()).Returns(Task.CompletedTask);
        _storage.Setup(x => x.DeleteAsync(image.FileName)).ThrowsAsync(new Exception("Storage error"));

        var exception = await Assert.ThrowsAsync<Exception>(() => Create().DeleteAsync(villageId, id));

        Assert.Equal("Storage error", exception.Message);

        _repository.Verify(x => x.GetByIdAsync(id), Times.Once);
        _repository.Verify(x => x.DeleteAsync(id), Times.Once);
        _repository.Verify(x => x.SaveChangesAsync(), Times.Once);
        _repository.VerifyNoOtherCalls();
        _storage.Verify(x => x.DeleteAsync(image.FileName), Times.Once);
        _storage.VerifyNoOtherCalls();
    }

}
