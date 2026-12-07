
using Qaryati.Domain.Enums;
using Qaryati.Domain.Villages;

namespace Qaryati.Application.Villages.Interfaces;

public interface IVillageRelationshipRepository
{
    Task<List<VillageRelationship>> GetAllAsync(int villageId);
    Task<VillageRelationship?> GetByIdAsync(int villageId, int id);
    Task<bool> ExistsAsync(int villageId, int relatedVillageId, VillageRelationshipType type, int? excludeId = null);
    Task AddAsync(VillageRelationship relationship);
    void Delete(VillageRelationship relationship);
    Task SaveChangesAsync();
}
