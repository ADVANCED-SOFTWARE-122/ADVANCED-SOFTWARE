
using FluentValidation;
using Qaryati.Application.PopulationAnalytics;
using Qaryati.Application.PopulationAnalytics.Strategies;
using Qaryati.Application.PopulationAnalytics.Validation;
using Qaryati.Contracts.DTO.Requests.PopulationAnalytics;

namespace Qaryati.Application.UnitTests.PopulationAnalytics;

public sealed class PopulationAnalyticsTests
{
    private sealed class Repository(PopulationAnalyticsSnapshot snapshot) : IPopulationAnalyticsRepository
    {
        public Task<PopulationAnalyticsSnapshot> GetAsync(IReadOnlyCollection<int> ids, CancellationToken ct) =>
            Task.FromResult(new PopulationAnalyticsSnapshot(snapshot.Villages.Where(x => ids.Contains(x.Id)).ToArray(),
                snapshot.Records.Where(x => ids.Contains(x.VillageId)).ToArray()));
    }

    private static PopulationAnalyticsService Create(PopulationVillage[] villages, params PopulationObservation[] records) =>
        new(new Repository(new PopulationAnalyticsSnapshot(villages, records)),
            [new IntervalGrowthStrategy(), new AnnualizedGrowthStrategy()],
            new PopulationAnalyticsValidator(), new ComparePopulationGrowthValidator());

    [Fact]
    public async Task AnnualizedGrowthAcrossFiveYearsUsesCagr()
    {
        var service = Create([new(1, "A")], new(1, 1, 2010, 1000), new(2, 1, 2015, 2000));
        var result = await service.AnalyzeAsync(1, new());

        Assert.Equal(5, result.Periods.Single().Years);
        Assert.InRange(result.OverallGrowthPercent!.Value, 14.86, 14.88);
    }

    [Fact]
    public async Task IntervalGrowthDoesNotAnnualize()
    {
        var service = Create([new(1, "A")], new(1, 1, 2010, 1000), new(2, 1, 2015, 2000));
        var result = await service.AnalyzeAsync(1, new() { Strategy = "interval" });

        Assert.Equal(100, result.OverallGrowthPercent);
    }

    [Fact]
    public async Task RecordsAreSortedAndPeriodsFollowObservedYears()
    {
        var service = Create([new(1, "A")], new(1, 1, 2020, 1200),
            new(2, 1, 2015, 1000), new(3, 1, 2023, 1350));
        var result = await service.AnalyzeAsync(1, new());

        Assert.Equal([2015, 2020, 2023], result.History.Select(x => x.Year));
        Assert.Equal([5, 3], result.Periods.Select(x => x.Years));
    }

    [Fact]
    public async Task ZeroStartingPopulationProducesNullPercentage()
    {
        var service = Create([new(1, "A")], new(1, 1, 2000, 0), new(2, 1, 2001, 100));
        var result = await service.AnalyzeAsync(1, new());

        Assert.Null(result.OverallGrowthPercent);
        Assert.Equal(100, result.TotalChange);
    }

    [Fact]
    public async Task MissingHistoryReturnsEmptyResultNotNotFound()
    {
        var result = await Create([new(1, "A")]).AnalyzeAsync(1, new());

        Assert.Empty(result.History);
        Assert.Null(result.OverallGrowthPercent);
    }

    [Fact]
    public async Task DuplicateYearsUseHighestRecordId()
    {
        var service = Create([new(1, "A")], new(10, 1, 2020, 1000),
            new(11, 1, 2020, 1100), new(12, 1, 2021, 1210));
        var result = await service.AnalyzeAsync(1, new());

        Assert.Equal(2, result.RecordCount);
        Assert.Equal(1100, result.History[0].Population);
        Assert.Equal(10, result.OverallGrowthPercent);
    }

    [Fact]
    public async Task DateFiltersApplyBeforePeriodCalculation()
    {
        var service = Create([new(1, "A")], new(1, 1, 2000, 100),
            new(2, 1, 2005, 200), new(3, 1, 2010, 300));
        var result = await service.AnalyzeAsync(1, new() { FromYear = 2005, ToYear = 2010 });

        Assert.Equal([2005, 2010], result.History.Select(x => x.Year));
        Assert.Single(result.Periods);
    }

    [Fact]
    public async Task ComparisonRanksHighGrowthFirst()
    {
        var service = Create([new(1, "A"), new(2, "B")], new(1, 1, 2020, 100),
            new(2, 1, 2021, 200), new(3, 2, 2020, 100), new(4, 2, 2021, 110));
        var result = await service.CompareAsync(new() { VillageIds = [2, 1], Strategy = "annualized" });

        Assert.Equal([1, 2], result.Villages.Select(x => x.VillageId));
    }

    [Fact]
    public async Task UnknownVillageThrows404Exception()
    {
        await Assert.ThrowsAsync<PopulationAnalyticsVillageNotFoundException>(() =>
            Create([new(1, "A")]).AnalyzeAsync(99, new()));
    }

    [Fact]
    public async Task InvalidYearRangeRejected()
    {
        await Assert.ThrowsAsync<ValidationException>(() =>
            Create([new(1, "A")]).AnalyzeAsync(1, new() { FromYear = 2025, ToYear = 2020 }));
    }

    [Fact]
    public async Task DuplicateComparisonIdsRejected()
    {
        await Assert.ThrowsAsync<ValidationException>(() =>
            Create([new(1, "A"), new(2, "B")]).CompareAsync(new() { VillageIds = [1, 1] }));
    }

    [Fact]
    public void DecreasingPopulationProducesNegativeGrowth()
    {
        Assert.Equal(-20, new IntervalGrowthStrategy().Calculate(1000, 800, 1)!.Value, 6);
        Assert.Equal(-20, new AnnualizedGrowthStrategy().Calculate(1000, 800, 1)!.Value, 6);
    }
}
