
using Microsoft.EntityFrameworkCore;
using Qaryati.Application.PopulationForecasting;
using Qaryati.Infrastructure.Persistence;

namespace Qaryati.Infrastructure.Repositories.Classes;

public sealed class PopulationForecastRepository(QaryatiDbContext db) : IPopulationForecastRepository
{
    public async Task<ForecastSnapshot> GetAsync(int villageId, CancellationToken ct)
    {
        var village = await db.Villages.AsNoTracking().Where(x => x.Id == villageId)
            .Select(x => new ForecastVillage(x.Id, x.Name)).SingleOrDefaultAsync(ct);

        if (village is null) return new ForecastSnapshot(null, []);

        var records = await db.PopulationRecords.AsNoTracking().Where(x => x.VillageId == villageId)
            .Select(x => new ForecastRecord(x.Id, x.VillageId, x.ReferenceYear, x.Population)).ToListAsync(ct);

        return new ForecastSnapshot(village, records);
    }
}
