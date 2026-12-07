
using FluentValidation;
using Qaryati.Application.Clustering;
using Qaryati.Application.Clustering.Strategies;
using Qaryati.Application.Clustering.Validation;
using Qaryati.Contracts.DTO.Requests.Clustering;

namespace Qaryati.Application.UnitTests.Clustering;

public sealed class GeographicClusteringTests
{
    private sealed class Repository(params ClusterVillage[] points) : IClusterVillageRepository
    {
        public Task<IReadOnlyList<ClusterVillage>> GetVillagesAsync(string? governorate, CancellationToken ct) =>
            Task.FromResult<IReadOnlyList<ClusterVillage>>(points
                .Where(x => governorate is null || x.Governorate == governorate).ToArray());
    }

    private static GeographicClusteringService Create(params ClusterVillage[] points) =>
        new(new Repository(points), [new DbscanClusteringStrategy(), new KMeansClusteringStrategy()],
            new ClusterVillagesValidator());

    private static ClusterVillage Point(int id, double lat, double lon) =>
        new(id, $"Village {id}", "Nablus", lat, lon);

    [Fact]
    public async Task Dbscan_GroupsDensePointsAndLeavesNoise()
    {
        var result = await Create(Point(1, 32, 35), Point(2, 32.001, 35),
            Point(3, 32.002, 35), Point(4, 33, 36))
            .ClusterAsync(new ClusterVillagesRequest { Algorithm = "dbscan", EpsilonKm = 1, MinPoints = 3 });

        Assert.Equal(1, result.ClusterCount);
        Assert.Equal(3, result.Clusters.Single().Size);
        Assert.Equal(4, result.Noise.Single().VillageId);
    }

    [Fact]
    public async Task Dbscan_IncludesBorderPoint()
    {
        var result = await Create(Point(1, 32, 35), Point(2, 32.001, 35),
            Point(3, 32.002, 35), Point(4, 32.008, 35))
            .ClusterAsync(new ClusterVillagesRequest { EpsilonKm = 0.8, MinPoints = 3 });

        Assert.Equal(4, result.Clusters.Single().Size);
    }

    [Fact]
    public async Task Dbscan_AllNoise()
    {
        var result = await Create(Point(1, 32, 35), Point(2, 33, 36))
            .ClusterAsync(new ClusterVillagesRequest { EpsilonKm = 1, MinPoints = 2 });

        Assert.Empty(result.Clusters);
        Assert.Equal(2, result.NoiseCount);
    }

    [Fact]
    public async Task KMeans_PartitionsAllVillages()
    {
        var result = await Create(Point(1, 32, 35), Point(2, 32.01, 35),
            Point(3, 33, 36), Point(4, 33.01, 36))
            .ClusterAsync(new ClusterVillagesRequest { Algorithm = "kmeans", K = 2 });

        Assert.Equal(2, result.ClusterCount);
        Assert.Equal(0, result.NoiseCount);
        Assert.Equal(4, result.Clusters.Sum(x => x.Size));
    }

    [Fact]
    public async Task KMeans_RejectsKGreaterThanVillageCount()
    {
        await Assert.ThrowsAsync<ValidationException>(() =>
            Create(Point(1, 32, 35))
                .ClusterAsync(new ClusterVillagesRequest { Algorithm = "kmeans", K = 2 }));
    }

    [Fact]
    public async Task EmptyDatabaseDbscan_ReturnsEmptyResult()
    {
        var result = await Create().ClusterAsync(new ClusterVillagesRequest());
        Assert.Equal(0, result.TotalVillages);
        Assert.Empty(result.Clusters);
    }

    [Fact]
    public async Task InvalidEpsilonRejected()
    {
        await Assert.ThrowsAsync<ValidationException>(() =>
            Create().ClusterAsync(new ClusterVillagesRequest { EpsilonKm = 0 }));
    }

    [Fact]
    public void GeographicDistanceAcrossDateLineIsSmall()
    {
        Assert.InRange(GeoMath.DistanceKm(0, 179.9, 0, -179.9), 20, 25);
    }

    [Fact]
    public void CentroidAcrossDateLineRemainsNearDateLine()
    {
        var center = GeoMath.Centroid([(0, 179.9), (0, -179.9)]);
        Assert.True(Math.Abs(center.Longitude) > 179);
    }
}
