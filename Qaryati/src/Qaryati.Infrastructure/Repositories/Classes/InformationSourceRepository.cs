
using Microsoft.EntityFrameworkCore;
using Qaryati.Application.Sources.Interfaces;
using Qaryati.Domain.Sources;
using Qaryati.Infrastructure.Persistence;

namespace Qaryati.Infrastructure.Repositories;

public class InformationSourceRepository : IInformationSourceRepository
{
    private readonly QaryatiDbContext _context;

    public InformationSourceRepository(QaryatiDbContext context)
    {
        _context = context;
    }

    public async Task<List<InformationSource>> GetAllAsync()
    {
        return await _context.InformationSources
            .AsNoTracking()
            .OrderBy(source => source.Id)
            .ToListAsync();
    }

    public async Task<InformationSource?> GetByIdAsync(int id)
    {
        return await _context.InformationSources
            .FirstOrDefaultAsync(source => source.Id == id);
    }

    public async Task AddAsync(InformationSource source)
    {
        await _context.InformationSources.AddAsync(source);
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.InformationSources
            .AnyAsync(source => source.Id == id);
    }

    public async Task<bool> HasRelationshipsAsync(int id)
    {
        var hasPopulationRecords = await _context.PopulationRecords
            .AnyAsync(record => record.SourceId == id);

        if (hasPopulationRecords)
        {
            return true;
        }

        return await _context.VillageNames.AnyAsync(name => name.SourceId == id);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(InformationSource source)
    {
        _context.InformationSources.Remove(source);
        await _context.SaveChangesAsync();
    }
}
