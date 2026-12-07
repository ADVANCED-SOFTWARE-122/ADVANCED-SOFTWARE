using Moq;
using Qaryati.Domain.Population;
using Qaryati.Domain.Sources;
using Qaryati.Infrastructure.Repositories;

namespace Qaryati.Infrastructure.IntegrationTests;

public class PopulationRecordRepositoryTests
{
    private static PopulationRecordRepository CreateRepository(
        Mock<Microsoft.EntityFrameworkCore.DbSet<PopulationRecord>> records,
        Mock<Microsoft.EntityFrameworkCore.DbSet<InformationSource>> sources)
    {
        var context = MockDb.Context();
        context.Use(records);
        context.Use(sources);
        return new PopulationRecordRepository(context.Object);
    }

    [Fact]
    public async Task GetByVillageAsync_OrdersByYear_AndIncludesSource()
    {
        var source = new InformationSource { Id = 1, Title = "DoS 2019", AccessedAtUtc = DateTime.UtcNow };
        var records = new List<PopulationRecord>
        {
            new() { Id = 1, VillageId = 7, Population = 1500, ReferenceYear = 2019, SourceId = source.Id, Source = source },
            new() { Id = 2, VillageId = 7, Population = 1200, ReferenceYear = 2010 },
            new() { Id = 3, VillageId = 8, Population = 999, ReferenceYear = 2000 }
        };
        var repository = CreateRepository(MockDb.Set(records), MockDb.Set(new List<InformationSource> { source }));

        var result = await repository.GetByVillageAsync(7);

        Assert.Equal(2, result.Count);
        Assert.Equal(2010, result[0].ReferenceYear);
        Assert.Equal(2019, result[1].ReferenceYear);
        Assert.Equal("DoS 2019", result[1].Source!.Title);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsOnlyRecordsFromTheRequestedVillage()
    {
        var records = new List<PopulationRecord>
        {
            new() { Id = 1, VillageId = 7, Population = 900, ReferenceYear = 2015 },
            new() { Id = 2, VillageId = 8, Population = 800, ReferenceYear = 2015 }
        };
        var repository = CreateRepository(MockDb.Set(records), MockDb.Set(new List<InformationSource>()));

        Assert.NotNull(await repository.GetByIdAsync(7, 1));
        Assert.Null(await repository.GetByIdAsync(8, 1));
    }

    [Fact]
    public async Task ExistsForVillageAndYearAsync_ChecksTheRightVillageAndYear()
    {
        var records = new List<PopulationRecord>
        {
            new() { Id = 1, VillageId = 7, Population = 900, ReferenceYear = 2015 }
        };
        var repository = CreateRepository(MockDb.Set(records), MockDb.Set(new List<InformationSource>()));

        Assert.True(await repository.ExistsForVillageAndYearAsync(7, 2015));
        Assert.False(await repository.ExistsForVillageAndYearAsync(8, 2015));
        Assert.False(await repository.ExistsForVillageAndYearAsync(7, 2016));
        Assert.False(await repository.ExistsForVillageAndYearAsync(7, 2015, 1));
    }

    [Fact]
    public async Task SourceExistsAsync_ChecksConfiguredSources()
    {
        var source = new InformationSource { Id = 5, Title = "JPS", AccessedAtUtc = DateTime.UtcNow };
        var repository = CreateRepository(MockDb.Set(new List<PopulationRecord>()), MockDb.Set(new List<InformationSource> { source }));

        Assert.True(await repository.SourceExistsAsync(5));
        Assert.False(await repository.SourceExistsAsync(100000));
    }

    [Fact]
    public async Task DeleteAsync_RemovesTheRecord()
    {
        var record = new PopulationRecord { Id = 1, VillageId = 7, Population = 700, ReferenceYear = 2001 };
        var data = new List<PopulationRecord> { record };
        var repository = CreateRepository(MockDb.Set(data), MockDb.Set(new List<InformationSource>()));

        await repository.DeleteAsync(record);
        await repository.SaveChangesAsync();

        Assert.Empty(data);
    }
}
