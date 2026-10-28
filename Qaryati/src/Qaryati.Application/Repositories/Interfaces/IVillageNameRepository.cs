
using Qaryati.Domain.Villages;

namespace Qaryati.Application.Villages.Interfaces;

public interface IVillageNameRepository
{
    Task<List<VillageName>> GetAllAsync(int villageId);
    Task<VillageName?> GetByIdAsync(int id);
    Task AddAsync(VillageName villageName);
    Task<bool> DeleteAsync(int id);
    Task SaveChangesAsync();
}
