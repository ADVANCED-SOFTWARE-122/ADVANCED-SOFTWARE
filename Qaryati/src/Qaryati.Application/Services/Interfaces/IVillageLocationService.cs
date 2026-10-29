
using Qaryati.Contracts.DTO.Requests.Geography;
using Qaryati.Contracts.DTO.Responses.Geography;

namespace Qaryati.Application.Services.Interfaces;

public interface IVillageLocationService
{
    Task<List<VillageLocationResponse>?> GetAllAsync(int villageId);
    Task<VillageLocationResponse?> GetByIdAsync(int villageId, int id);
    Task<VillageLocationResponse?> CreateAsync(int villageId, CreateVillageLocationRequest request);
    Task<VillageLocationResponse?> UpdateAsync(int villageId, int id, UpdateVillageLocationRequest request);
    Task<bool> DeleteAsync(int villageId, int id);
}
