
using Microsoft.EntityFrameworkCore;
using Qaryati.Application.Geography;
using Qaryati.Infrastructure.Persistence;

namespace Qaryati.Infrastructure.Repositories.Classes;

public sealed class GeoSearchRepository(QaryatiDbContext context) : IGeoSearchRepository
{
    public Task<List<GeoSearchCandidate>> FindCandidatesAsync(double minLat, double maxLat, double minLon, double maxLon, bool crossesDateline, bool allLongitudes, double? minElevation, double? maxElevation, string? governorate, CancellationToken cancellationToken)
    {
        var query = context.VillageLocations.AsNoTracking()
            .Where(x => x.Latitude.HasValue &&
                x.Longitude.HasValue &&
                x.Latitude.Value >= minLat &&
                x.Latitude.Value <= maxLat);

        if (!allLongitudes)
        {
            query = crossesDateline
                ? query.Where(x => x.Longitude!.Value >= minLon || x.Longitude!.Value <= maxLon)
                : query.Where(x => x.Longitude!.Value >= minLon && x.Longitude!.Value <= maxLon);
        }

        if (minElevation.HasValue)
            query = query.Where(x => x.Elevation.HasValue && x.Elevation.Value >= minElevation.Value);

        if (maxElevation.HasValue)
            query = query.Where(x => x.Elevation.HasValue && x.Elevation.Value <= maxElevation.Value);

        if (!string.IsNullOrWhiteSpace(governorate))
            query = query.Where(x => x.Village.Governorate == governorate);

        return query
            .Select(x => new GeoSearchCandidate(
                x.VillageId,
                x.Village.Name,
                x.Village.Governorate,
                x.Latitude!.Value,
                x.Longitude!.Value,
                x.Elevation))
            .ToListAsync(cancellationToken);
    }
}
