
using Qaryati.Contracts.DTO.Responses.VillageImages;
using Microsoft.AspNetCore.Http;
namespace Qaryati.Application.Services.Interfaces;

public interface IVillageImageService
{
    Task<List<VillageImageResponse>> GetAllAsync(int villageId);
    Task<VillageImageResponse?> GetByIdAsync(int villageId, int id);
    Task<VillageImageResponse?> UploadAsync(int villageId, IFormFile file, string title, string? description);
    Task<(Stream File, string ContentType)?> GetFileAsync(int villageId, int id);
    Task<bool> DeleteAsync(int villageId, int id);
}
