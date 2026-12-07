
using FluentValidation;
using Qaryati.Application.Exceptions;
using Qaryati.Contracts.DTO.Requests.Routes;
using Qaryati.Contracts.DTO.Responses.Routes;

namespace Qaryati.Application.Routes;

public sealed class RouteOptimizationService(
    IRouteVillageRepository repository,
    IEnumerable<IRouteCostProvider> costProviders,
    IEnumerable<IRouteOrderingStrategy> strategies,
    IValidator<OptimizeVillageRouteRequest> validator) : IRouteOptimizationService
{
    private readonly Dictionary<string, IRouteCostProvider> _providers = costProviders.ToDictionary(x => x.Key, StringComparer.Ordinal);
    private readonly Dictionary<string, IRouteOrderingStrategy> _strategies = strategies.ToDictionary(x => x.Key, StringComparer.Ordinal);

    public async Task<OptimizeVillageRouteResponse> OptimizeAsync(OptimizeVillageRouteRequest request, CancellationToken ct = default)
    {
        await validator.ValidateAndThrowAsync(request, ct);
        var retrieved = await repository.GetVillagesAsync(request.VillageIds, ct);
        var lookup = retrieved.ToDictionary(x => x.Id);
        foreach (var id in request.VillageIds)
        {
            if (!lookup.ContainsKey(id)) throw new RouteVillageMissingException(id);
        }

        var villages = request.VillageIds.Select(id => lookup[id]).ToArray();

        var matrix = await _providers[request.Metric].BuildAsync(villages, ct);

        var start = Array.FindIndex(villages, x => x.Id == request.StartVillageId);

        var baseline = new Strategies.NearestNeighborRouteStrategy().Optimize(matrix, start, request.ReturnToStart, ct);

        var route = _strategies[request.Strategy].Optimize(matrix, start, request.ReturnToStart, ct);

        var baselineKm = matrix.PathCost(baseline, request.ReturnToStart);

        var totalKm = matrix.PathCost(route, request.ReturnToStart);

        var stops = route.Select((index, order) =>
            new RouteStopResponse(
                villages[index].Id,
                villages[index].Name,
                villages[index].Latitude,
                villages[index].Longitude,
                order + 1)).ToArray();

        var legs = new List<RouteLegResponse>();
        for (var i = 1; i < route.Length; i++) AddLeg(route[i - 1], route[i]);

        if (request.ReturnToStart && route.Length > 1) AddLeg(route[^1], route[0]);
        var durations = legs.All(x => x.DurationMinutes.HasValue) ? legs.Sum(x => x.DurationMinutes!.Value) : (double?)null;

        var improvement = baselineKm <= 0 ? 0 : Math.Max(0, 100 * (baselineKm - totalKm) / baselineKm);

        return new OptimizeVillageRouteResponse(
            request.Strategy,
            request.Metric,
            request.ReturnToStart,
            stops,
            legs,
            Math.Round(totalKm, 3),
            durations.HasValue ? Math.Round(durations.Value, 1) : null,
            Math.Round(baselineKm, 3),
            Math.Round(improvement, 2));

        void AddLeg(int a, int b)
        {
            var cost = matrix[a, b];
            legs.Add(new RouteLegResponse(
                villages[a].Id,
                villages[b].Id,
                Math.Round(cost.DistanceKm, 3),
                cost.DurationMinutes.HasValue ? Math.Round(cost.DurationMinutes.Value, 1) : null));
        }
    }
}
