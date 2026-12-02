
using FluentValidation;
using Qaryati.Application.GeoAnomalies;
using Qaryati.Application.GeoAnomalies.Strategies;
using Qaryati.Application.GeoAnomalies.Validation;
using Qaryati.Contracts.DTO.Requests.GeoAnomalies;

namespace Qaryati.Application.UnitTests.GeoAnomalies;

public sealed class GeoAnomalyTests
{
    private sealed class Repository(params GeoObservation[] points) : IGeoAnomalyRepository
    {
        public Task<IReadOnlyList<GeoObservation>> GetObservationsAsync(string? governorate, CancellationToken ct) =>
            Task.FromResult<IReadOnlyList<GeoObservation>>(points
                .Where(x => governorate is null || x.Governorate == governorate).ToArray());
    }

    private static GeoAnomalyService Create(params GeoObservation[] points) => new(new Repository(points),
        [new InvalidCoordinatesStrategy(), new DuplicateCoordinatesStrategy(),
            new IsolatedVillageStrategy(), new StatisticalOutlierStrategy()], new DetectGeoAnomaliesValidator());

    private static GeoObservation Point(int id, double? lat, double? lon, int? locationId = null) =>
        new(id, locationId ?? id, $"Village {id}", "Nablus", lat, lon);

    [Fact]
    public async Task Invalid_FlagsMissingCoordinates()
    {
        var result = await Create(Point(1, null, 35)).DetectAsync(new() { Strategy = "invalid" });
        Assert.Equal("missing-coordinate", Assert.Single(result.Anomalies).Type);
    }

    [Fact]
    public async Task Invalid_FlagsVillageWithoutLocation()
    {
        var point = new GeoObservation(1, null, "Village", "Nablus", null, null);
        var result = await Create(point).DetectAsync(new() { Strategy = "invalid" });
        Assert.Equal("missing-location", Assert.Single(result.Anomalies).Type);
    }

    [Fact]
    public async Task Invalid_FlagsZeroCoordinates()
    {
        var result = await Create(Point(1, 0, 0)).DetectAsync(new() { Strategy = "invalid" });
        Assert.Equal("zero-coordinate", Assert.Single(result.Anomalies).Type);
    }

    [Fact]
    public async Task Invalid_SuggestsPossibleSwap()
    {
        var result = await Create(Point(1, 120, 32)).DetectAsync(new() { Strategy = "invalid" });
        Assert.Contains("swapping", Assert.Single(result.Anomalies).Description);
    }

    [Fact]
    public async Task Duplicate_FindsCoordinatesOfDifferentVillages()
    {
        var result = await Create(Point(1, 32, 35), Point(2, 32.00005, 35))
            .DetectAsync(new() { Strategy = "duplicate", DuplicateRadiusMeters = 20 });
        Assert.Equal(2, result.Anomalies.Single().RelatedVillageId);
    }

    [Fact]
    public async Task Duplicate_DoesNotCompareMultipleLocationsOfSameVillage()
    {
        var result = await Create(Point(1, 32, 35, 10), Point(1, 32, 35, 11))
            .DetectAsync(new() { Strategy = "duplicate" });
        Assert.Empty(result.Anomalies);
    }

    [Fact]
    public async Task Isolated_FindsDistantVillage()
    {
        var result = await Create(Point(1, 32, 35), Point(2, 32.001, 35), Point(3, 33, 36))
            .DetectAsync(new() { Strategy = "isolated", IsolationDistanceKm = 10 });
        Assert.Equal(3, Assert.Single(result.Anomalies).VillageId);
    }

    [Fact]
    public async Task Outlier_FindsExtremeNearestNeighborDistance()
    {
        var result = await Create(Point(1, 32, 35), Point(2, 32.001, 35),
                Point(3, 32.002, 35), Point(4, 32.003, 35), Point(5, 33, 36))
            .DetectAsync(new() { Strategy = "outlier" });
        Assert.Equal(5, Assert.Single(result.Anomalies).VillageId);
    }

    [Fact]
    public async Task Outlier_DoesNotRunOnTinyDatasets()
    {
        var result = await Create(Point(1, 32, 35), Point(2, 33, 36))
            .DetectAsync(new() { Strategy = "outlier" });
        Assert.Empty(result.Anomalies);
    }

    [Fact]
    public async Task All_CombinesStrategiesAndCountsFindings()
    {
        var result = await Create(Point(1, null, 35), Point(2, 32, 35), Point(3, 32, 35))
            .DetectAsync(new());

        Assert.Equal(result.AnomalyCount, result.Anomalies.Count);
        Assert.True(result.AnomalyCount >= 2);
        Assert.Equal(3, result.TotalVillages);
    }

    [Fact]
    public async Task InvalidStrategyRejected()
    {
        await Assert.ThrowsAsync<ValidationException>(() =>
            Create().DetectAsync(new() { Strategy = "unknown" }));
    }

    [Fact]
    public void DateLineDistanceIsShort()
    {
        var a = Point(1, 0, 179.9);
        var b = Point(2, 0, -179.9);
        Assert.InRange(GeoAnomalyMath.DistanceKm(a, b), 20, 25);
    }
}
