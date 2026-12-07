
using FluentValidation;
using Qaryati.Contracts.DTO.Requests.GeoAnomalies;
using Qaryati.Contracts.DTO.Responses.GeoAnomalies;

namespace Qaryati.Application.GeoAnomalies;

public sealed class GeoAnomalyService(IGeoAnomalyRepository repository, IEnumerable<IGeoAnomalyStrategy> strategies,
    IValidator<DetectGeoAnomaliesRequest> validator) : IGeoAnomalyService
{
    private readonly IReadOnlyDictionary<string, IGeoAnomalyStrategy> _strategies =
        strategies.ToDictionary(x => x.Key, StringComparer.OrdinalIgnoreCase);

    public async Task<DetectGeoAnomaliesResponse> DetectAsync(DetectGeoAnomaliesRequest request, CancellationToken ct = default)
    {
        await validator.ValidateAndThrowAsync(request, ct);

        var points = (await repository.GetObservationsAsync(request.Governorate?.Trim(), ct))
            .OrderBy(x => x.VillageId).ThenBy(x => x.LocationId).ToArray();

        if (points.Select(x => x.VillageId).Distinct().Count() > 5000 || points.Length > 10000)
            throw new ValidationException("Anomaly detection is limited to 5000 villages and 10000 locations per request.");

        var selected = request.Strategy == "all"
            ? _strategies.Values.OrderBy(x => x.Key).ToArray()
            : [_strategies[request.Strategy]];

        var findings = selected.SelectMany(s => s.Detect(points, request, ct))
            .OrderBy(x => x.Observation.VillageId)
            .ThenBy(x => x.Observation.LocationId)
            .ThenBy(x => x.Type)
            .ThenBy(x => x.RelatedVillageId).ToArray();

        var results = findings.Select(x => new GeoAnomalyResponse(
            x.Observation.VillageId, x.Observation.LocationId,
            x.Observation.VillageName, x.Observation.Governorate,
            x.Type, x.Severity, x.Description,
            x.Observation.Latitude, x.Observation.Longitude,
            x.Measurement, x.RelatedVillageId)).ToArray();

        var counts = results.GroupBy(x => x.Type).OrderBy(x => x.Key)
            .Select(x => new GeoAnomalyCountResponse(x.Key, x.Count())).ToArray();

        return new DetectGeoAnomaliesResponse(request.Strategy,
            points.Select(x => x.VillageId).Distinct().Count(),
            points.Count(x => x.LocationId.HasValue),
            results.Length, counts, results);
    }
}
