
using Qaryati.Domain.Heritage;

namespace Qaryati.Application.Heritage.Interfaces;

public interface IHeritageSiteRepository
{
    Task<List<HeritageSite>> GetByVillageAsync(int villageId); 
    Task<HeritageSite?> GetByIdAsync(int villageId, int id);
    Task AddAsync(HeritageSite site);
    Task DeleteAsync(HeritageSite site);
    Task SaveChangesAsync();
}
