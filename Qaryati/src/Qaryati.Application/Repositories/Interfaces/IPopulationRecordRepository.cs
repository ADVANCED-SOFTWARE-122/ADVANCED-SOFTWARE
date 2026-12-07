using Qaryati.Domain.Population;
namespace Qaryati.Application.Population.Interfaces;

public interface IPopulationRecordRepository
{
    Task<List<PopulationRecord>> GetByVillageAsync(int villageId);
    Task<PopulationRecord?> GetByIdAsync(int villageId, int id);

    Task<bool> ExistsForVillageAndYearAsync(int villageId, int referenceYear, int? excludeRecordId = null);
    Task<bool> SourceExistsAsync(int sourceId);
    Task AddAsync(PopulationRecord record);
    Task DeleteAsync(PopulationRecord record);
    Task SaveChangesAsync();
}
