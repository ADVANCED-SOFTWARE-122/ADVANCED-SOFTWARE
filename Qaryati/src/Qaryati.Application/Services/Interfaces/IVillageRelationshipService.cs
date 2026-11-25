
using Qaryati.Contracts.DTO.Requests.VillageRelationships;
using Qaryati.Contracts.DTO.Responses.VillageRelationships;

namespace Qaryati.Application.Villages.Interfaces;

public interface IVillageRelationshipService
{
    Task<List<VillageRelationshipResponse>> GetAllAsync(int villageId);
    Task<VillageRelationshipResponse> GetByIdAsync(int villageId, int id);
    Task<VillageRelationshipResponse> CreateAsync(int villageId, CreateVillageRelationshipRequest request);
    Task<VillageRelationshipResponse> UpdateAsync(int villageId, int id, UpdateVillageRelationshipRequest request);
    Task DeleteAsync(int villageId, int id);
}
