
namespace Qaryati.Application.Routes;

public interface IRouteVillageRepository
{
    Task<IReadOnlyList<RouteVillage>> GetVillagesAsync(
        IReadOnlyCollection<int> villageIds,
        CancellationToken ct);
}

public interface IRouteCostProvider
{
    string Key { get; }

    Task<RouteCostMatrix> BuildAsync(
        IReadOnlyList<RouteVillage> villages,
        CancellationToken ct);
}

public interface IRouteOrderingStrategy
{
    string Key { get; }

    int[] Optimize(
        RouteCostMatrix matrix,
        int startIndex,
        bool returnToStart,
        CancellationToken ct);
}
