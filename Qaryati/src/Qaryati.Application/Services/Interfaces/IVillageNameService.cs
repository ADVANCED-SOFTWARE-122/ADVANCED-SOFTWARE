
using Qaryati.Contracts.DTO.Requests.VillageNames;
using Qaryati.Contracts.DTO.Responses.VillageNames;

namespace Qaryati.Application.Services.Interfaces;

public interface IVillageNameService
{
    Task<List<VillageNameResponse>> GetAllAsync(int villageId);
    Task<VillageNameResponse?> GetByIdAsync(int id);
    Task<VillageNameResponse> CreateAsync(int villageId, CreateVillageNameRequest request);
    Task<VillageNameResponse?> UpdateAsync(int id, UpdateVillageNameRequest request);
    Task<bool> DeleteAsync(int id);
}
