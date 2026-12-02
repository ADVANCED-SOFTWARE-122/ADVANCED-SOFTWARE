
using FluentValidation;
using Qaryati.Application.PopulationDensity;
using Qaryati.Application.PopulationDensity.Strategies;
using Qaryati.Application.PopulationDensity.Validation;
using Qaryati.Contracts.DTO.Requests.PopulationDensity;

namespace Qaryati.Application.UnitTests.PopulationDensity;

public sealed class PopulationDensityTests
{
    private sealed class Repository(DensitySnapshot snapshot) : IPopulationDensityRepository
    {
        public Task<DensitySnapshot> LoadAsync(IReadOnlyCollection<int> ids, CancellationToken ct) =>
            Task.FromResult(new DensitySnapshot(snapshot.Villages.Where(x => ids.Contains(x.Id)).ToArray(),
                snapshot.Populations.Where(x => ids.Contains(x.VillageId)).ToArray(),
                snapshot.Areas.Where(x => ids.Contains(x.VillageId)).ToArray()));
    }

    private static PopulationDensityService Create(DensityVillage[] villages, DensityPopulation[] populations, params DensityArea[] areas) =>
        new(new Repository(new DensitySnapshot(villages, populations, areas)),
            [new ExactYearDensityStrategy(), new AsOfYearDensityStrategy()],
            new VillageDensityValidator(), new CompareVillageDensityValidator());

    [Fact]
    public async Task DensityUsesPopulationDividedByArea()
    {
        var result = await Create([new(1, "A", "Nablus")], [new(1, 1, 2020, 1200)], new DensityArea(1, 1, 3))
            .GetVillageAsync(1, new() { Strategy = "exact", Year = 2020 });

        Assert.Equal(400, result.DensityPerKm2);
        Assert.Equal("ok", result.Status);
    }

    [Fact]
    public async Task AsOfNeverUsesFutureCensus()
    {
        var result = await Create([new(1, "A", "Nablus")],
                [new(1, 1, 2010, 100), new(2, 1, 2020, 300)], new DensityArea(1, 1, 2))
            .GetVillageAsync(1, new() { Year = 2015 });

        Assert.Equal(2010, result.ReferenceYear);
        Assert.Equal(50, result.DensityPerKm2);
    }

    [Fact]
    public async Task ExactDoesNotGuessMissingYear()
    {
        var result = await Create([new(1, "A", "Nablus")], [new(1, 1, 2020, 100)], new DensityArea(1, 1, 2))
            .GetVillageAsync(1, new() { Strategy = "exact", Year = 2019 });

        Assert.Null(result.DensityPerKm2);
        Assert.Equal("missing-population", result.Status);
    }

    [Fact]
    public async Task DuplicatePopulationYearsUseHighestId()
    {
        var result = await Create([new(1, "A", "Nablus")],
                [new(1, 1, 2020, 100), new(3, 1, 2020, 300)], new DensityArea(1, 1, 3))
            .GetVillageAsync(1, new() { Year = 2020 });

        Assert.Equal(100, result.DensityPerKm2);
    }

    [Fact]
    public async Task MissingAreaDoesNotCauseDivisionByZero()
    {
        var result = await Create([new(1, "A", "Nablus")], [new(1, 1, 2020, 500)], new DensityArea(1, 1, 0))
            .GetVillageAsync(1, new() { Year = 2020 });

        Assert.Null(result.DensityPerKm2);
        Assert.Equal("missing-area", result.Status);
    }

    [Fact]
    public async Task CompareOrdersByHighestDensity()
    {
        var service = Create([new(1, "A", "Nablus"), new(2, "B", "Jenin")],
            [new(1, 1, 2020, 1000), new(2, 2, 2020, 1200)],
            new DensityArea(1, 1, 10), new DensityArea(2, 2, 2));

        var result = await service.CompareAsync(new() { VillageIds = [1, 2], Year = 2020 });

        Assert.Equal([2, 1], result.Villages.Select(x => x.Village.VillageId));
        Assert.Equal(350, result.AverageDensityPerKm2);
        Assert.Equal(350, result.MedianDensityPerKm2);
    }

    [Fact]
    public async Task ComparisonMarksUnrankedVillages()
    {
        var service = Create([new(1, "A", "Nablus"), new(2, "B", "Jenin")],
            [new(1, 1, 2020, 100)], new DensityArea(1, 1, 2), new DensityArea(2, 2, 3));

        var result = await service.CompareAsync(new() { VillageIds = [1, 2], Year = 2020 });

        Assert.Equal(1, result.RankedVillages);
        Assert.Equal(0, result.Villages[1].Rank);
    }

    [Fact]
    public async Task UnknownVillageThrowsNotFound()
    {
        await Assert.ThrowsAsync<DensityVillageNotFoundException>(() =>
            Create([new(1, "A", "Nablus")], [], new DensityArea(1, 1, 2)).GetVillageAsync(99, new()));
    }

    [Fact]
    public async Task ExactRequiresYear()
    {
        await Assert.ThrowsAsync<ValidationException>(() =>
            Create([new(1, "A", "Nablus")], []).GetVillageAsync(1, new() { Strategy = "exact" }));
    }

    [Fact]
    public async Task ComparisonRejectsDuplicateIds()
    {
        await Assert.ThrowsAsync<ValidationException>(() =>
            Create([new(1, "A", "Nablus")], []).CompareAsync(new() { VillageIds = [1, 1], Year = 2020 }));
    }
}
