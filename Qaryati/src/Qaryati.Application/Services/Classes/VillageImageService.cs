using Microsoft.AspNetCore.Http;
using Qaryati.Application.Services.Interfaces;
using Qaryati.Application.Villages.Interfaces;
using Qaryati.Application.Villages.Mappers;
using Qaryati.Application.Villages.Validation;
using Qaryati.Contracts.DTO.Responses.VillageImages;
using Qaryati.Domain.Villages;

namespace Qaryati.Application.Services.Classes;

public class VillageImageService(
    IVillageImageRepository repository,
    IVillageImageStorage storage) : IVillageImageService
{
    public async Task<List<VillageImageResponse>> GetAllAsync(int villageId)
    {
        var images = await repository.GetAllAsync(villageId);
        return images.Select(VillageImageMapper.ToResponse).ToList();
    }

    public async Task<VillageImageResponse?> GetByIdAsync(int villageId, int id)
    {
        var image = await repository.GetByIdAsync(id);
        if (image is null || image.VillageId != villageId) return null;
        return VillageImageMapper.ToResponse(image);
    }

    public async Task<VillageImageResponse?> UploadAsync(int villageId, IFormFile file, string title, string? description)
    {
        var extension = VillageImageValidator.Validate(file);
        VillageImageValidator.ValidateTitle(title);
        VillageImageValidator.ValidateDescription(description);
        if (!await repository.VillageExistsAsync(villageId)) return null;
        var fileName = await storage.SaveAsync(file.OpenReadStream(), extension);
        try
        {
            var image = new VillageImage
            {
                VillageId = villageId,
                Title = title.Trim(),
                Description = description?.Trim(),
                FileName = fileName,
                ContentType = file.ContentType,
                FileSize = file.Length,
                CreatedAtUtc = DateTime.UtcNow
            };

            await repository.AddAsync(image);
            await repository.SaveChangesAsync();
            return VillageImageMapper.ToResponse(image);
        }
        catch
        {
            await storage.DeleteAsync(fileName);
            throw;
        }
    }

    public async Task<(Stream File, string ContentType)?> GetFileAsync(int villageId, int id)
    {
        var image = await repository.GetByIdAsync(id);
        if (image is null || image.VillageId != villageId) return null;
        var file = await storage.OpenReadAsync(image.FileName);
        if (file is null) return null;
        return (file, image.ContentType);
    }

    public async Task<bool> DeleteAsync(int villageId, int id)
    {
        var image = await repository.GetByIdAsync(id);
        if (image is null || image.VillageId != villageId) return false;
        var deleted = await repository.DeleteAsync(id);
        if (!deleted) return false;
        await repository.SaveChangesAsync();
        await storage.DeleteAsync(image.FileName);
        return true;
    }
}
