
using Qaryati.Domain.History;

namespace Qaryati.Application.Repositories.Interfaces;

public interface IHistoricalEventRepository
{
    Task<HistoricalEvent?> GetByIdAsync(int id);
    Task<List<HistoricalEvent>> GetByVillageIdAsync(int villageId);
    Task AddAsync(HistoricalEvent historicalEvent);
    void Remove(HistoricalEvent historicalEvent);
    Task<int> SaveChangesAsync();
}
