using Qaryati.Contracts.DTO.Responses.Villages;
namespace Qaryati.Application.Services.Interfaces;

public interface IVillageService
{
    Task<List<VillageResponse>> GetAllAsync();  
    Task<VillageResponse?> GetByIdAsync(int id);
}