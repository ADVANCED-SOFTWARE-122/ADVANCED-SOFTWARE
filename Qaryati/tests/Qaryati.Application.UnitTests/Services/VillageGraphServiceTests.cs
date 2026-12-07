
using Qaryati.Application.VillageGraph;
using Qaryati.Application.VillageGraph.Strategies;

namespace Qaryati.Application.UnitTests.VillageGraph;

public sealed class VillageGraphServiceTests
{
    private sealed class Stub(VillageGraphSnapshot snapshot) : IVillageGraphRepository
    {
        public Task<VillageGraphSnapshot> GetSnapshotAsync(CancellationToken ct = default) =>
        Task.FromResult(snapshot);
    }

    private static VillageGraphService Service(
    int[] nodes, params (int From, int To)[] edges) =>
    new(
    new Stub(new VillageGraphSnapshot(
    nodes.Select(id =>
    new GraphVillage(id, $"Village {id}")).ToArray(),
    edges.Select(e =>
    new GraphRelationship(e.From, e.To, 0)).ToArray())),
    [new BfsTraversalStrategy(), new DfsTraversalStrategy()],
    [new WeakComponentsStrategy(), new StrongComponentsStrategy()],
    new BfsShortestPathStrategy(),
    new DirectedCycleStrategy());

    [Fact]
    public async Task Bfs_RespectsDirectionAndDepth()
    {
        var result = await Service(
        [1, 2, 3, 4],
        (1, 2), (2, 3), (4, 1))
        .TraverseAsync(1, "bfs", 1);

        Assert.Equal([1, 2], result.Nodes.Select(x => x.Id));
    }

    [Fact]
    public async Task Dfs_VisitsEveryReachableVillageOnce()
    {
        var result = await Service(
        [1, 2, 3, 4],
        (1, 2), (1, 3), (2, 4), (4, 1))
        .TraverseAsync(1, "dfs", 3);

        Assert.Equal(4, result.Nodes.Select(x => x.Id).Distinct().Count());
    }

    [Fact]
    public async Task ShortestPath_UsesFewestHops()
    {
        var result = await Service(
        [1, 2, 3, 4],
        (1, 2), (2, 3), (1, 4), (4, 3))
        .ShortestPathAsync(1, 3);

        Assert.True(result.Reachable);
        Assert.Equal(2, result.HopCount);
        Assert.Equal([1, 2, 3], result.Path.Select(x => x.Id));
    }

    [Fact]
    public async Task ShortestPath_RespectsDirection()
    {
        var result = await Service(
        [1, 2], (1, 2))
        .ShortestPathAsync(2, 1);

        Assert.False(result.Reachable);
        Assert.Equal(-1, result.HopCount);
    }

    [Fact]
    public async Task ShortestPath_SameVillageHasZeroHops()
    {
        var result = await Service(
        [1], Array.Empty<(int, int)>())
        .ShortestPathAsync(1, 1);

        Assert.Equal(0, result.HopCount);
        Assert.Equal([1], result.Path.Select(x => x.Id));
    }

    [Fact]
    public async Task Components_WeakAndStrongDiffer()
    {
        var service = Service(
        [1, 2, 3, 4],
        (1, 2), (2, 1), (2, 3));

        var weak = await service.ComponentsAsync("weak");
        var strong = await service.ComponentsAsync("strong");

        Assert.Equal(2, weak.ComponentCount);
        Assert.Equal(3, strong.ComponentCount);

        Assert.Contains(strong.Components,
        c => c.VillageIds.SequenceEqual([1, 2]));
    }

    [Fact]
    public async Task Cycle_DetectsWitness()
    {
        var result = await Service(
        [1, 2, 3],
        (1, 2), (2, 3), (3, 1))
        .FindCycleAsync();

        Assert.True(result.HasCycle);
        Assert.Equal(
        result.CycleVillageIds[0],
        result.CycleVillageIds[^1]);
    }

    [Fact]
    public async Task Cycle_NoCycle()
    {
        var result = await Service(
        [1, 2, 3],
        (1, 2), (2, 3))
        .FindCycleAsync();

        Assert.False(result.HasCycle);
    }

    [Fact]
    public async Task Graph_DeduplicatesParallelEdges()
    {
        var result = await Service(
        [1, 2],
        (1, 2), (1, 2))
        .TraverseAsync(1, "bfs", 3);

        Assert.Equal([1, 2], result.Nodes.Select(x => x.Id));
    }

    [Fact]
    public async Task Graph_RejectsUnknownVillage()
    {
        await Assert.ThrowsAsync<GraphVillageNotFoundException>(() =>
        Service([1], Array.Empty<(int, int)>())
        .ShortestPathAsync(1, 99));
    }

    [Theory]
    [InlineData("unknown", 2)]
    [InlineData("bfs", 16)]
    [InlineData("bfs", -1)]
    public async Task Traversal_RejectsInvalidRequest(
    string strategy, int depth)
    {
        await Assert.ThrowsAsync<InvalidGraphQueryException>(() =>
        Service([1], Array.Empty<(int, int)>())
        .TraverseAsync(1, strategy, depth));
    }
}
