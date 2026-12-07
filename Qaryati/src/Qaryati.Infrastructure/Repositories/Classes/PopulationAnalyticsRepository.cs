
using Microsoft.EntityFrameworkCore;
using Qaryati.Application.PopulationAnalytics;
using Qaryati.Infrastructure.Persistence;

namespace Qaryati.Infrastructure.Repositories.Classes;

public sealed class PopulationAnalyticsRepository(QaryatiDbContext db) : IPopulationAnalyticsRepository
{
    public async Task<PopulationAnalyticsSnapshot> GetAsync(IReadOnlyCollection<int> villageIds, CancellationToken ct)
    {
        var ids = villageIds.ToArray();
        var villages = await db.Villages.AsNoTracking()
            .Where(x => ids.Contains(x.Id))
            .Select(x => new PopulationVillage(x.Id, x.Name))
            .ToListAsync(ct);
        var records = await db.PopulationRecords.AsNoTracking()
            .Where(x => ids.Contains(x.VillageId) && x.ReferenceYear >= 1 && x.ReferenceYear <= 2200 && x.Population >= 0)
            .Select(x => new PopulationObservation(x.Id, x.VillageId, x.ReferenceYear, x.Population))
            .ToListAsync(ct);
        return new PopulationAnalyticsSnapshot(villages, records);
    }
}
