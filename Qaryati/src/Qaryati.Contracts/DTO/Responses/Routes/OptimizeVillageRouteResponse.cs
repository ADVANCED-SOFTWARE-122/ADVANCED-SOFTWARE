
namespace Qaryati.Contracts.DTO.Responses.Routes;

public sealed record RouteStopResponse(
    int VillageId,
    string Name,
    double Latitude,
    double Longitude,
    int Order);

public sealed record RouteLegResponse(
    int FromVillageId,
    int ToVillageId,
    double DistanceKm,
    double? DurationMinutes);

public sealed record OptimizeVillageRouteResponse(
    string Strategy,
    string Metric,
    bool ReturnToStart,
    IReadOnlyList<RouteStopResponse> Stops,
    IReadOnlyList<RouteLegResponse> Legs,
    double TotalDistanceKm,
    double? TotalDurationMinutes,
    double BaselineDistanceKm,
    double ImprovementPercent);
