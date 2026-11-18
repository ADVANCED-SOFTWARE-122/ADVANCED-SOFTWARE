
using Qaryati.Domain.Economy;

namespace Qaryati.Application.Economy.Interfaces;

public interface IEconomicActivityRepository
{
    Task<List<EconomicActivity>> GetByVillageAsync(int villageId);

    Task<EconomicActivity?> GetByIdAsync(int villageId, int id);

    Task AddAsync(EconomicActivity activity);

    Task DeleteAsync(EconomicActivity activity);

    Task SaveChangesAsync();
}
