
using Qaryati.Domain.Geography;

namespace Qaryati.Application.Repositories.Interfaces;

public interface IVillageLocationRepository
{
    Task<bool> VillageExistsAsync(int villageId);
    Task<List<VillageLocation>> GetAllAsync(int villageId);
    Task<VillageLocation?> GetByIdAsync(int villageId, int id);
    Task AddAsync(VillageLocation location);
    Task DeleteAsync(VillageLocation location);
    Task SaveChangesAsync();
}
