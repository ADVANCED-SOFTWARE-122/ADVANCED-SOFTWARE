
using Microsoft.EntityFrameworkCore;
using Qaryati.Application.PopulationDensity;
using Qaryati.Infrastructure.Persistence;

namespace Qaryati.Infrastructure.Repositories.Classes;

public sealed class PopulationDensityRepository(QaryatiDbContext db) : IPopulationDensityRepository
{
    public async Task<DensitySnapshot> LoadAsync(IReadOnlyCollection<int> villageIds, CancellationToken ct)
    {
        var ids = villageIds.ToArray();

        var villages = await db.Villages.AsNoTracking().Where(x => ids.Contains(x.Id))
            .Select(x => new DensityVillage(x.Id, x.Name, x.Governorate)).ToListAsync(ct);

        var population = await db.PopulationRecords.AsNoTracking()
            .Where(x => ids.Contains(x.VillageId) &&
                x.ReferenceYear >= 1 && x.ReferenceYear <= 2200 && x.Population >= 0)
            .Select(x => new DensityPopulation(x.Id, x.VillageId, x.ReferenceYear, x.Population))
            .ToListAsync(ct);

        var areas = await db.VillageLocations.AsNoTracking().Where(x => ids.Contains(x.VillageId))
            .Select(x => new DensityArea(x.Id, x.VillageId, x.Area)).ToListAsync(ct);

        return new DensitySnapshot(villages, population, areas);
    }
}
