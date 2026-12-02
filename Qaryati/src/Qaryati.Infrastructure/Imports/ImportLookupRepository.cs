using Microsoft.EntityFrameworkCore;
using Qaryati.Application.Imports;
using Qaryati.Infrastructure.Persistence;

namespace Qaryati.Infrastructure.Imports;

public class ImportLookupRepository
    : IImportLookupRepository
{
    private readonly QaryatiDbContext _context;

    public ImportLookupRepository(QaryatiDbContext context)
    {
        _context = context;
    }

    public async Task<Dictionary<string, int>>
        GetExistingVillagesAsync(
            IReadOnlyCollection<string> slugs,
            CancellationToken cancellationToken = default)
    {
        var keys = slugs.ToArray();

        return await _context.Villages
            .AsNoTracking()
            .Where(x => keys.Contains(x.Slug))
            .ToDictionaryAsync(
                x => x.Slug,
                x => x.Id,
                cancellationToken);
    }

    public async Task<HashSet<(int VillageId, int ReferenceYear)>>
        GetExistingPopulationRecordsAsync(
            IReadOnlyCollection<int> villageIds,
            IReadOnlyCollection<int> referenceYears,
            CancellationToken cancellationToken = default)
    {
        var ids = villageIds.ToArray();
        var years = referenceYears.ToArray();

        var records = await _context.PopulationRecords
            .AsNoTracking()
            .Where(x =>
                ids.Contains(x.VillageId) &&
                years.Contains(x.ReferenceYear))
            .Select(x => new
            {
                x.VillageId,
                x.ReferenceYear
            })
            .ToListAsync(cancellationToken);

        return records
            .Select(x => (x.VillageId, x.ReferenceYear))
            .ToHashSet();
    }

    public async Task<HashSet<int>> GetExistingSourceIdsAsync(
        IReadOnlyCollection<int> sourceIds,
        CancellationToken cancellationToken = default)
    {
        var ids = sourceIds.ToArray();

        var existingIds = await _context.InformationSources
            .AsNoTracking()
            .Where(x => ids.Contains(x.Id))
            .Select(x => x.Id)
            .ToListAsync(cancellationToken);

        return existingIds.ToHashSet();
    }
}
