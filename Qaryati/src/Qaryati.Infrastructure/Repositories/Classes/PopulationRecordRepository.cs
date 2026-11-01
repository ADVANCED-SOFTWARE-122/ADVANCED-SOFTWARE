using Microsoft.EntityFrameworkCore;
using Qaryati.Application.Population.Interfaces;
using Qaryati.Domain.Population;
using Qaryati.Infrastructure.Persistence;

namespace Qaryati.Infrastructure.Repositories;

public class PopulationRecordRepository : IPopulationRecordRepository
{
    private readonly QaryatiDbContext _context;
    public PopulationRecordRepository(QaryatiDbContext context)
    {
        _context = context;
    }

    public async Task<List<PopulationRecord>> GetByVillageAsync(int villageId)
    {
        return await _context.PopulationRecords.AsNoTracking().Include(record => record.Source).Where(record => record.VillageId == villageId).OrderBy(record => record.ReferenceYear).ToListAsync();
    }

    public async Task<PopulationRecord?> GetByIdAsync(int villageId, int id)
    {
        return await _context.PopulationRecords.Include(record => record.Source)
            .FirstOrDefaultAsync(record => record.VillageId == villageId && record.Id == id);
    }

    public async Task<bool> ExistsForVillageAndYearAsync(int villageId, int referenceYear, int? excludeRecordId = null)
    {
        return await _context.PopulationRecords.AnyAsync(record => record.VillageId == villageId && record.ReferenceYear == referenceYear && (!excludeRecordId.HasValue || record.Id != excludeRecordId.Value));
    }

    public async Task<bool> SourceExistsAsync(int sourceId)
    {
        return await _context.InformationSources
            .AnyAsync(source => source.Id == sourceId);
    }

    public async Task AddAsync(PopulationRecord record)
    {
        await _context.PopulationRecords.AddAsync(record);
    }

    public Task DeleteAsync(PopulationRecord record)
    {
        _context.PopulationRecords.Remove(record);
        return Task.CompletedTask;
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}
