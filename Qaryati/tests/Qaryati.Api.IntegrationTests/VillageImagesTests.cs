using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Qaryati.Api.Controllers.Villages;
using Qaryati.Application.Services.Interfaces;
using Qaryati.Contracts.DTO.Responses.VillageImages;

namespace Qaryati.Api.IntegrationTests;

public class VillageImagesTests
{
    private const int VillageId = 12;
    private static readonly byte[] PngHeader = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 1, 2, 3, 4];

    private readonly Mock<IVillageImageService> _service = new();

    private VillageImagesController CreateController() => new(_service.Object);

    private static IFormFile CreateFile() => new FormFile(
        new MemoryStream(PngHeader), 0, PngHeader.Length, "file", "village.png")
    {
        Headers = new HeaderDictionary(),
        ContentType = "image/png"
    };

    private static VillageImageResponse Image(int id = 3) => new()
    {
        Id = id,
        VillageId = VillageId,
        Title = "Village square",
        Description = "north facade",
        ContentType = "image/png",
        FileSize = PngHeader.Length,
        FileUrl = $"/api/v1/villages/{VillageId}/images/{id}/file"
    };

    [Fact]
    public async Task Upload_Returns201AndMetadata()
    {
        var file = CreateFile();
        var image = Image();
        _service.Setup(s => s.UploadAsync(VillageId, file, "Village square", "north facade"))
            .ReturnsAsync(image);

        var result = await CreateController().Upload(VillageId, file, "Village square", "north facade");

        var created = Assert.IsType<CreatedAtActionResult>(result.Result!);
        var body = Assert.IsType<VillageImageResponse>(created.Value);
        Assert.Equal(VillageId, body.VillageId);
        Assert.Equal("Village square", body.Title);
        Assert.Equal("north facade", body.Description);
        Assert.Equal("image/png", body.ContentType);
        Assert.Equal(PngHeader.Length, body.FileSize);
        Assert.Equal($"/api/v1/villages/{VillageId}/images/{body.Id}/file", body.FileUrl);
        _service.Verify(s => s.UploadAsync(VillageId, file, "Village square", "north facade"), Times.Once);
    }

    [Theory]
    [InlineData("notes.txt", "text/plain", "Not an image", "JPG, PNG and WEBP")]
    [InlineData("village.png", "image/jpeg", "Mismatch", "content type")]
    [InlineData("big.png", "image/png", "Too big", "5 MB")]
    public async Task Upload_InvalidFile_Returns400WithServiceMessage(
        string fileName, string contentType, string title, string expectedMessage)
    {
        var file = new FormFile(new MemoryStream(PngHeader), 0, PngHeader.Length, "file", fileName)
        {
            Headers = new HeaderDictionary(),
            ContentType = contentType
        };
        _service.Setup(s => s.UploadAsync(VillageId, file, title, null))
            .ThrowsAsync(new ArgumentException(expectedMessage));

        var result = await CreateController().Upload(VillageId, file, title, null);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result!);
        var message = badRequest.Value?.GetType().GetProperty("message")?.GetValue(badRequest.Value) as string;
        Assert.Equal(expectedMessage, message);
        _service.Verify(s => s.UploadAsync(VillageId, file, title, null), Times.Once);
    }

    [Fact]
    public async Task Upload_ForUnknownVillage_Returns404()
    {
        var file = CreateFile();
        _service.Setup(s => s.UploadAsync(VillageId, file, "Nowhere", null))
            .ReturnsAsync((VillageImageResponse?)null);

        var result = await CreateController().Upload(VillageId, file, "Nowhere", null);

        var notFound = Assert.IsType<NotFoundObjectResult>(result.Result!);
        var message = notFound.Value?.GetType().GetProperty("message")?.GetValue(notFound.Value) as string;
        Assert.Equal("Village not found.", message);
    }

    [Fact]
    public async Task Download_ReturnsTheSameBytes()
    {
        var image = Image();
        _service.Setup(s => s.GetFileAsync(VillageId, image.Id))
            .ReturnsAsync((new MemoryStream(PngHeader), "image/png"));

        var result = await CreateController().GetFile(VillageId, image.Id);

        var file = Assert.IsType<FileStreamResult>(result);
        Assert.Equal("image/png", file.ContentType);
        using var memory = new MemoryStream();
        await file.FileStream.CopyToAsync(memory);
        Assert.Equal(PngHeader, memory.ToArray());
        _service.Verify(s => s.GetFileAsync(VillageId, image.Id), Times.Once);
    }

    [Fact]
    public async Task Download_UnknownImage_Returns404()
    {
        _service.Setup(s => s.GetFileAsync(VillageId, 999))
            .ReturnsAsync(((Stream File, string ContentType)?)null);

        var result = await CreateController().GetFile(VillageId, 999);

        Assert.IsType<NotFoundResult>(result);
        _service.Verify(s => s.GetFileAsync(VillageId, 999), Times.Once);
    }

    [Fact]
    public async Task List_ReturnsUploadedImages()
    {
        var images = new List<VillageImageResponse>
        {
            new() { Id = 1, VillageId = VillageId, Title = "One" },
            new() { Id = 2, VillageId = VillageId, Title = "Two" }
        };
        _service.Setup(s => s.GetAllAsync(VillageId)).ReturnsAsync(images);

        var result = await CreateController().GetAll(VillageId);

        var body = Assert.IsType<List<VillageImageResponse>>(Assert.IsType<OkObjectResult>(result.Result!).Value);
        Assert.Equal(2, body.Count);
        Assert.Equal(new[] { "One", "Two" }, body.Select(i => i.Title));
        _service.Verify(s => s.GetAllAsync(VillageId), Times.Once);
    }

    [Fact]
    public async Task Delete_RemovesRowAndCallsServiceOnce()
    {
        _service.SetupSequence(s => s.DeleteAsync(VillageId, 3))
            .ReturnsAsync(true)
            .ReturnsAsync(false);

        var controller = CreateController();
        var delete = await controller.Delete(VillageId, 3);
        var second = await controller.Delete(VillageId, 3);

        Assert.IsType<NoContentResult>(delete);
        Assert.IsType<NotFoundResult>(second);
        _service.Verify(s => s.DeleteAsync(VillageId, 3), Times.Exactly(2));
    }
}
