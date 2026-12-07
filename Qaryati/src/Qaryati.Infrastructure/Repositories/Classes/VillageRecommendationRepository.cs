
using Microsoft.EntityFrameworkCore;
using Qaryati.Application.Recommendations;
using Qaryati.Domain.Enums;
using Qaryati.Infrastructure.Persistence;

namespace Qaryati.Infrastructure.Repositories.Classes;

public sealed class VillageRecommendationRepository(QaryatiDbContext context) : IVillageRecommendationRepository
{
    public async Task<List<VillageRecommendationSnapshot>> GetSnapshotsAsync(CancellationToken cancellationToken = default)
    {
        var villages = await context.Villages.AsNoTracking().Select(x => new { x.Id, x.Name, x.Governorate }).ToListAsync(cancellationToken);
        var locations = await context.VillageLocations.AsNoTracking().Where(x => x.Latitude.HasValue && x.Longitude.HasValue && x.Latitude.Value >= -90 && x.Latitude.Value <= 90 && x.Longitude.Value >= -180 && x.Longitude.Value <= 180)
            .Select(x => new { x.VillageId, Latitude = x.Latitude!.Value, Longitude = x.Longitude!.Value }).ToListAsync(cancellationToken);

        var populations = await context.PopulationRecords.AsNoTracking()
            .Select(x => new { x.VillageId, x.ReferenceYear, x.Id, x.Population }).ToListAsync(cancellationToken);

        var agriculture = await context.EconomicActivities.AsNoTracking()
            .Where(x => x.Type == EconomicActivityType.Agriculture ||
                x.Type == EconomicActivityType.Livestock)
            .Select(x => new { x.VillageId, x.Name })
            .ToListAsync(cancellationToken);

        var heritage = await context.HeritageSites.AsNoTracking()
            .Select(x => new { x.VillageId, Type = (int)x.Type })
            .ToListAsync(cancellationToken);

        var locationLookup = locations
            .GroupBy(x => x.VillageId)
            .ToDictionary(
                g => g.Key,
                g => (IReadOnlyList<VillageCoordinate>)g
                .Select(x => new VillageCoordinate(x.Latitude, x.Longitude))
                .ToArray());

        var populationLookup = populations
            .GroupBy(x => x.VillageId)
            .ToDictionary(
                g => g.Key,
                g => (int?)g
                .OrderByDescending(x => x.ReferenceYear)
                .ThenByDescending(x => x.Id)
                .First()
                .Population);

        var agricultureLookup = agriculture
            .GroupBy(x => x.VillageId)
            .ToDictionary(
                g => g.Key,
                g => (IReadOnlyCollection<string>)g
                .Select(x => x.Name)
                .ToArray());

        var heritageLookup = heritage
            .GroupBy(x => x.VillageId)
            .ToDictionary(
                g => g.Key,
                g => (IReadOnlyCollection<int>)g
                .Select(x => x.Type)
                .ToArray());

        return villages.Select(x => new VillageRecommendationSnapshot(
            x.Id,
            x.Name,
            x.Governorate,
            locationLookup.GetValueOrDefault(x.Id) ?? Array.Empty<VillageCoordinate>(),
            populationLookup.GetValueOrDefault(x.Id),
            agricultureLookup.GetValueOrDefault(x.Id) ?? Array.Empty<string>(),
            heritageLookup.GetValueOrDefault(x.Id) ?? Array.Empty<int>()
        )).ToList();
    }
}
