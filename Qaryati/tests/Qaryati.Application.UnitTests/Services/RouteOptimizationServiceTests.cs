
using FluentValidation;
using Qaryati.Application.Exceptions;
using Qaryati.Application.Routes;
using Qaryati.Application.Routes.Strategies;
using Qaryati.Application.Routes.Validation;
using Qaryati.Contracts.DTO.Requests.Routes;

namespace Qaryati.Application.UnitTests.Routes;

public sealed class RouteOptimizationServiceTests
{
    private sealed class Villages : IRouteVillageRepository
    {
        public Task<IReadOnlyList<RouteVillage>> GetVillagesAsync(
        IReadOnlyCollection<int> ids,
        CancellationToken ct)
        {
            return Task.FromResult<IReadOnlyList<RouteVillage>>(
            ids.Where(x => x != 99).Select(x => new RouteVillage(x, $"Village {x}", 32 + x * .01, 35)).ToArray());
        }
    }

    private sealed class Provider : IRouteCostProvider
    {
        public string Key => "straight-line";

        public Task<RouteCostMatrix> BuildAsync(
        IReadOnlyList<RouteVillage> villages,
        CancellationToken ct)
        {
            var costs = new RouteCost[villages.Count, villages.Count];

            for (var i = 0; i < villages.Count; i++)
            {
                for (var j = 0; j < villages.Count; j++)
                {
                    costs[i, j] = new RouteCost(
                    Math.Abs(villages[i].Id - villages[j].Id), null);
                }
            }

            return Task.FromResult(new RouteCostMatrix(costs));
        }
    }

    private static RouteOptimizationService Service() => new(
    new Villages(),
    [new Provider()],
    [
    new NearestNeighborRouteStrategy(),
new TwoOptRouteStrategy()
    ],
    new OptimizeVillageRouteValidator());

    private static OptimizeVillageRouteRequest Request() => new()
    {
        VillageIds = [1, 3, 2, 4],
        StartVillageId = 1,
        Metric = "straight-line",
        Strategy = "two-opt"
    };

    [Fact]
    public async Task StartVillageAlwaysFirst()
    {
        var result = await Service().OptimizeAsync(Request());

        Assert.Equal(1, result.Stops[0].VillageId);
        Assert.Equal(4, result.Stops.Count);
        Assert.Equal(4, result.Stops.Select(x => x.VillageId).Distinct().Count());
    }

    [Fact]
    public async Task TwoOptNeverWorseThanNearestNeighbor()
    {
        var request = Request();
        var optimized = await Service().OptimizeAsync(request);

        Assert.True(
        optimized.TotalDistanceKm <=
        optimized.BaselineDistanceKm + 0.001);
    }

    [Fact]
    public async Task RoundTripReturnsToStart()
    {
        var request = Request();
        request.ReturnToStart = true;
        var result = await Service().OptimizeAsync(request);
        Assert.Equal(result.Stops.Count, result.Legs.Count);
        Assert.Equal(1, result.Legs[^1].ToVillageId);
    }

    [Fact]
    public async Task OpenTripHasOneLessLegThanStops()
    {
        var result = await Service().OptimizeAsync(Request());
        Assert.Equal(result.Stops.Count - 1, result.Legs.Count);
    }

    [Fact]
    public async Task DuplicateVillageIdsRejected()
    {
        var request = Request();
        request.VillageIds = [1, 2, 2];

        await Assert.ThrowsAsync<ValidationException>(
        () => Service().OptimizeAsync(request));
    }

    [Fact]
    public async Task UnknownVillageReturnsDomainException()
    {
        var request = Request();
        request.VillageIds = [1, 99];
        await Assert.ThrowsAsync<RouteVillageMissingException>(() => Service().OptimizeAsync(request));
    }

    [Fact]
    public async Task InvalidStrategyRejected()
    {
        var request = Request();
        request.Strategy = "exact";
        await Assert.ThrowsAsync<ValidationException>(
        () => Service().OptimizeAsync(request));
    }

    [Fact]
    public void DirectedMatrixCanHaveDifferentForwardAndBackwardCosts()
    {
        var matrix = new RouteCostMatrix(new[,]
        {
{
new RouteCost(0, null),
new RouteCost(1, null)
},
{
new RouteCost(9, null),
new RouteCost(0, null)
}
});
        Assert.Equal(1, matrix.PathCost([0, 1], false));
        Assert.Equal(10, matrix.PathCost([0, 1], true));
    }
}
