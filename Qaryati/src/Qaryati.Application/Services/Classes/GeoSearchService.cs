
using FluentValidation;
using Qaryati.Contracts.DTO.Requests.Geography;
using Qaryati.Contracts.DTO.Responses.Geography;

namespace Qaryati.Application.Geography;

public sealed class GeoSearchService(IGeoSearchRepository repository, IValidator<GeoSearchVillagesRequest> validator) : IGeoSearchService
{
    public async Task<GeoSearchResultResponse> SearchAsync(GeoSearchVillagesRequest request, CancellationToken cancellationToken = default)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);
        var box = GeoDistance.BoundingBox(request.Latitude, request.Longitude, request.RadiusKm);
        var candidates = await repository.FindCandidatesAsync(box.MinLat, box.MaxLat, box.MinLon, box.MaxLon, box.CrossesDateline, box.AllLongitudes, request.MinElevation, request.MaxElevation, request.Governorate?.Trim(), cancellationToken);

        var closest = candidates
            .Select(x => new
            {
                Candidate = x,
                Distance = GeoDistance.HaversineKm(request.Latitude, request.Longitude, x.Latitude, x.Longitude)
            })
            .Where(x => x.Distance <= request.RadiusKm + 1e-9)
            .GroupBy(x => x.Candidate.VillageId)
            .Select(g => g.OrderBy(x => x.Distance)
                .ThenBy(x => x.Candidate.Latitude)
                .ThenBy(x => x.Candidate.Longitude)
                .First())
            .OrderBy(x => x.Distance)
            .ThenBy(x => x.Candidate.VillageId)
            .ToList();

        var total = closest.Count;

        var items = closest
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(x => new GeoSearchVillageResponse
            {
                VillageId = x.Candidate.VillageId,
                Name = x.Candidate.Name,
                Governorate = x.Candidate.Governorate,
                Latitude = x.Candidate.Latitude,
                Longitude = x.Candidate.Longitude,
                Elevation = x.Candidate.Elevation,
                DistanceKm = Math.Round(x.Distance, 3)
            })
            .ToList();

        return new GeoSearchResultResponse
        {
            Page = request.Page,
            PageSize = request.PageSize,
            TotalCount = total,
            TotalPages = (total + request.PageSize - 1) / request.PageSize,
            Items = items
        };
    }
}
