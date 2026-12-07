
using FluentValidation;
using Qaryati.Application.PopulationForecasting;
using Qaryati.Application.PopulationForecasting.Strategies;
using Qaryati.Application.PopulationForecasting.Validation;
using Qaryati.Contracts.DTO.Requests.PopulationForecasting;

namespace Qaryati.Application.UnitTests.PopulationForecasting;

public sealed class PopulationForecastTests
{
    private sealed class Repository(ForecastSnapshot snapshot) : IPopulationForecastRepository
    {
        public Task<ForecastSnapshot> GetAsync(int villageId, CancellationToken ct) => Task.FromResult(snapshot);
    }

    private static PopulationForecastService Create(params ForecastRecord[] records) =>
        new(new Repository(new ForecastSnapshot(new ForecastVillage(1, "Test Village"), records)),
            [new LinearRegressionForecastStrategy(), new ExponentialForecastStrategy()], new PopulationForecastValidator());

    [Fact]
    public async Task Linear_ForecastsUsingActualYearSpacing()
    {
        var result = await Create(new(1, 1, 2010, 1000), new(2, 1, 2015, 1500))
            .ForecastAsync(1, new() { HorizonYears = 2 });

        Assert.Equal([1600, 1700], result.Forecast.Select(x => x.Population));
        Assert.Equal([2016, 2017], result.Forecast.Select(x => x.Year));
    }

    [Fact]
    public async Task Exponential_ForecastsCompoundedGrowth()
    {
        var result = await Create(new(1, 1, 2020, 1000), new(2, 1, 2021, 1100))
            .ForecastAsync(1, new() { Strategy = "exponential", HorizonYears = 1 });

        Assert.Equal(1210, result.Forecast.Single().Population);
    }

    [Fact]
    public async Task DuplicateYearsPreferHighestId()
    {
        var result = await Create(new(1, 1, 2020, 200), new(9, 1, 2020, 100), new(3, 1, 2021, 200))
            .ForecastAsync(1, new() { HorizonYears = 1 });

        Assert.Equal(100, result.History[0].Population);
        Assert.Equal(300, result.Forecast.Single().Population);
    }

    [Fact]
    public async Task Linear_ClampsNegativePopulation()
    {
        var result = await Create(new(1, 1, 2020, 100), new(2, 1, 2021, 10))
            .ForecastAsync(1, new() { HorizonYears = 2 });

        Assert.All(result.Forecast, x => Assert.True(x.Population >= 0));
        Assert.Equal(0, result.Forecast[0].Population);
    }

    [Fact]
    public async Task WalkForwardAccuracyUsesUnseenLastYear()
    {
        var result = await Create(new(1, 1, 2020, 100), new(2, 1, 2021, 200), new(3, 1, 2022, 300))
            .ForecastAsync(1, new());

        Assert.Equal(1, result.Accuracy.TestCount);
        Assert.Equal(0, result.Accuracy.Mae);
        Assert.Equal(0, result.Accuracy.Rmse);
    }

    [Fact]
    public async Task TwoRecordsHaveNoBacktestAccuracy()
    {
        var result = await Create(new(1, 1, 2020, 100), new(2, 1, 2021, 200)).ForecastAsync(1, new());

        Assert.Null(result.Accuracy.Mae);
        Assert.Equal(0, result.Accuracy.TestCount);
    }

    [Fact]
    public async Task Exponential_RejectsZeroPopulation()
    {
        await Assert.ThrowsAsync<InsufficientForecastDataException>(() =>
            Create(new(1, 1, 2020, 0), new(2, 1, 2021, 100))
                .ForecastAsync(1, new() { Strategy = "exponential" }));
    }

    [Fact]
    public async Task InvalidHorizonFailsValidation()
    {
        await Assert.ThrowsAsync<ValidationException>(() =>
            Create().ForecastAsync(1, new() { HorizonYears = 31 }));
    }

    [Fact]
    public async Task YearRangeFiltersHistory()
    {
        var result = await Create(new(1, 1, 2010, 50), new(2, 1, 2020, 100), new(3, 1, 2021, 200))
            .ForecastAsync(1, new() { FromYear = 2020, HorizonYears = 1 });

        Assert.Equal(2, result.RecordCount);
        Assert.Equal(300, result.Forecast.Single().Population);
    }

    [Fact]
    public async Task MissingVillageThrowsNotFound()
    {
        var service = new PopulationForecastService(
            new Repository(new ForecastSnapshot(null, [])),
            [new LinearRegressionForecastStrategy(), new ExponentialForecastStrategy()], new PopulationForecastValidator());

        await Assert.ThrowsAsync<ForecastVillageNotFoundException>(() => service.ForecastAsync(9, new()));
    }

    [Fact]
    public async Task CannotForecastPastYear2200()
    {
        await Assert.ThrowsAsync<ValidationException>(() =>
            Create(new(1, 1, 2198, 100), new(2, 1, 2199, 110))
                .ForecastAsync(1, new() { HorizonYears = 2 }));
    }
}
