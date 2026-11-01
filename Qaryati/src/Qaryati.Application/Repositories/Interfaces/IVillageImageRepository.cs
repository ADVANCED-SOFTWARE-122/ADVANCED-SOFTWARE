using Qaryati.Domain.Villages;

namespace Qaryati.Application.Villages.Interfaces;

public interface IVillageImageRepository
{
    Task<List<VillageImage>> GetAllAsync(int villageId);
    Task<VillageImage?> GetByIdAsync(int id);
    Task AddAsync(VillageImage image);
    Task<bool> DeleteAsync(int id);
    Task SaveChangesAsync();
    Task<bool> VillageExistsAsync(int villageId);
}
