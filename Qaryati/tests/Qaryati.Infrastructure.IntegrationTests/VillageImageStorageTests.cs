using Microsoft.Extensions.Configuration;
using Moq;
using Qaryati.Infrastructure.Storage;

namespace Qaryati.Infrastructure.IntegrationTests;

public class VillageImageStorageTests : IDisposable
{
    private readonly string _directory =
        Path.Combine(Path.GetTempPath(), "qaryati-storage-" + Guid.NewGuid().ToString("N"));

    private VillageImageStorage CreateStorage()
    {
        var configuration = new Mock<IConfiguration>();
        configuration.Setup(c => c["FileStorage:VillageImagesPath"]).Returns(_directory);
        return new VillageImageStorage(configuration.Object);
    }

    public void Dispose()
    {
        if (Directory.Exists(_directory))
        {
            Directory.Delete(_directory, true);
        }
    }

    [Fact]
    public async Task SaveAsync_WritesFileAndReturnsGeneratedName()
    {
        var storage = CreateStorage();
        var bytes = new byte[] { 0x89, 0x50, 0x4E, 0x47, 1, 2, 3 };

        string fileName;
        await using (var stream = new MemoryStream(bytes))
        {
            fileName = await storage.SaveAsync(stream, ".png");
        }

        Assert.EndsWith(".png", fileName);
        Assert.True(File.Exists(Path.Combine(_directory, fileName)));
        Assert.Equal(bytes, await File.ReadAllBytesAsync(Path.Combine(_directory, fileName)));
    }

    [Fact]
    public async Task OpenReadAsync_ReturnsTheSavedBytes()
    {
        var storage = CreateStorage();
        var bytes = "fake image body"u8.ToArray();

        string fileName;
        await using (var stream = new MemoryStream(bytes))
        {
            fileName = await storage.SaveAsync(stream, ".jpg");
        }

        await using var opened = await storage.OpenReadAsync(fileName)!;
        using var memory = new MemoryStream();
        await opened!.CopyToAsync(memory);

        Assert.Equal(bytes, memory.ToArray());
    }

    [Fact]
    public async Task OpenReadAsync_UnknownFile_ReturnsNull()
    {
        var storage = CreateStorage();

        Assert.Null(await storage.OpenReadAsync("does-not-exist.png"));
    }

    [Fact]
    public async Task DeleteAsync_RemovesTheFile_AndIgnoresUnknownFiles()
    {
        var storage = CreateStorage();
        string fileName;
        await using (var stream = new MemoryStream([1, 2, 3, 4]))
        {
            fileName = await storage.SaveAsync(stream, ".webp");
        }

        await storage.DeleteAsync(fileName);

        Assert.False(File.Exists(Path.Combine(_directory, fileName)));
        await storage.DeleteAsync(fileName);
    }
}
