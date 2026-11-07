using Microsoft.Extensions.Configuration;
using Qaryati.Application.Villages.Interfaces;

namespace Qaryati.Infrastructure.Storage;

public class VillageImageStorage : IVillageImageStorage
{
    private readonly string _directory;

    public VillageImageStorage(IConfiguration configuration)
    {
        _directory = Path.GetFullPath(configuration["FileStorage:VillageImagesPath"] ?? "uploads/village-images");
        Directory.CreateDirectory(_directory);
    }

    public async Task<string> SaveAsync(Stream stream, string extension)
    {
        var fileName = $"{Guid.NewGuid():N}{extension}";
        var path = Path.Combine(_directory, fileName);
        await using var file = File.Create(path);
        await stream.CopyToAsync(file);
        return fileName;
    }

    public Task<Stream?> OpenReadAsync(string fileName)
    {
        var path = Path.Combine(_directory, fileName);
        if (!File.Exists(path)) return Task.FromResult<Stream?>(null);
        return Task.FromResult<Stream?>(File.OpenRead(path));
    }

    public Task DeleteAsync(string fileName)
    {
        var path = Path.Combine(_directory, fileName);
        if (File.Exists(path)) File.Delete(path);
        return Task.CompletedTask;
    }
}
