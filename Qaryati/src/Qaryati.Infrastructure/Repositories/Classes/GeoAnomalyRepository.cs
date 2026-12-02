
using Microsoft.EntityFrameworkCore;
using Qaryati.Application.GeoAnomalies;
using Qaryati.Infrastructure.Persistence;

namespace Qaryati.Infrastructure.Repositories.Classes;

public sealed class GeoAnomalyRepository(QaryatiDbContext db) : IGeoAnomalyRepository
{
    public async Task<IReadOnlyList<GeoObservation>> GetObservationsAsync(string? governorate, CancellationToken ct)
    {
        var villageQuery = db.Villages.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(governorate))
            villageQuery = villageQuery.Where(x => x.Governorate == governorate);

        var villages = await villageQuery
            .Select(x => new { x.Id, x.Name, x.Governorate })
            .ToListAsync(ct);

        var ids = villages.Select(x => x.Id).ToArray();

        var locations = await db.VillageLocations.AsNoTracking()
            .Where(x => ids.Contains(x.VillageId))
            .Select(x => new { x.Id, x.VillageId, x.Latitude, x.Longitude })
            .ToListAsync(ct);

        var lookup = locations.GroupBy(x => x.VillageId)
            .ToDictionary(x => x.Key, x => x.ToArray());

        var observations = new List<GeoObservation>();

        foreach (var village in villages)
        {
            if (!lookup.TryGetValue(village.Id, out var records))
            {
                observations.Add(new(village.Id, null, village.Name, village.Governorate, null, null));
                continue;
            }

            observations.AddRange(records.Select(x =>
                new GeoObservation(village.Id, x.Id, village.Name,
                    village.Governorate, x.Latitude, x.Longitude)));
        }

        return observations;
    }
}
