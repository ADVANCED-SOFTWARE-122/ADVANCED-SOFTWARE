
using Microsoft.EntityFrameworkCore;
using Qaryati.Application.Clustering;
using Qaryati.Infrastructure.Persistence;

namespace Qaryati.Infrastructure.Repositories.Classes;

public sealed class ClusterVillageRepository(QaryatiDbContext db) : IClusterVillageRepository
{
    public async Task<IReadOnlyList<ClusterVillage>> GetVillagesAsync(string? governorate, CancellationToken ct)
    {
        var query = db.VillageLocations.AsNoTracking()
            .Where(x => x.Latitude.HasValue && x.Longitude.HasValue &&
                x.Latitude.Value >= -90 && x.Latitude.Value <= 90 &&
                x.Longitude.Value >= -180 && x.Longitude.Value <= 180);

        if (!string.IsNullOrWhiteSpace(governorate))
            query = query.Where(x => x.Village.Governorate == governorate);

        var locations = await query.OrderBy(x => x.VillageId).ThenBy(x => x.Id)
            .Select(x => new
            {
                x.VillageId,
                x.Village.Name,
                x.Village.Governorate,
                Latitude = x.Latitude!.Value,
                Longitude = x.Longitude!.Value
            }).ToListAsync(ct);

        return locations.GroupBy(x => x.VillageId).Select(x => x.First())
            .Select(x => new ClusterVillage(x.VillageId, x.Name, x.Governorate, x.Latitude, x.Longitude)).ToArray();
    }
}
