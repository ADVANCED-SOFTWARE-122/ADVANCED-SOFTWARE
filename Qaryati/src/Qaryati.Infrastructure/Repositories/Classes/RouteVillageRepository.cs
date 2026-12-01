
using Microsoft.EntityFrameworkCore;
using Qaryati.Application.Routes;
using Qaryati.Infrastructure.Persistence;

namespace Qaryati.Infrastructure.Repositories.Classes;

public sealed class RouteVillageRepository(
    QaryatiDbContext db) : IRouteVillageRepository
{
    public async Task<IReadOnlyList<RouteVillage>> GetVillagesAsync(
        IReadOnlyCollection<int> villageIds,
        CancellationToken ct)
    {
        var ids = villageIds.ToArray();

        var locations = await db.VillageLocations
            .AsNoTracking()
            .Where(x =>
                ids.Contains(x.VillageId) &&
                x.Latitude.HasValue &&
                x.Longitude.HasValue &&
                x.Latitude.Value >= -90 &&
                x.Latitude.Value <= 90 &&
                x.Longitude.Value >= -180 &&
                x.Longitude.Value <= 180)
            .OrderBy(x => x.VillageId)
            .ThenBy(x => x.Id)
            .Select(x => new
            {
                x.VillageId,
                Name = x.Village.Name,
                Latitude = x.Latitude!.Value,
                Longitude = x.Longitude!.Value
            })
            .ToListAsync(ct);

        return locations
            .GroupBy(x => x.VillageId)
            .Select(g => g.First())
            .Select(x => new RouteVillage(
                x.VillageId,
                x.Name,
                x.Latitude,
                x.Longitude))
            .ToArray();
    }
}
