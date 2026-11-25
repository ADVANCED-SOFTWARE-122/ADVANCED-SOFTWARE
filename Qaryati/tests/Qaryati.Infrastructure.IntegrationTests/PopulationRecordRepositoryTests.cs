using Microsoft.EntityFrameworkCore;
using Qaryati.Domain.Population;
using Qaryati.Domain.Sources;
using Qaryati.Domain.Villages;
using Qaryati.Infrastructure.Persistence;
using Qaryati.Infrastructure.Repositories;
using Qaryati.Infrastructure.Repositories.Classes;
using Xunit;

namespace Qaryati.Infrastructure.IntegrationTests;

public class PopulationRecordRepositoryTests
{
    private async Task<Village> CreateVillageAsync(QaryatiDbContext context)
    {
        var village = new Village
        {
            Name = "Record Village " + Guid.NewGuid().ToString("N")[..8],
            Slug = $"repo-pop-{Guid.NewGuid():N}"[..30],
            Governorate = "Irbid",
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        };
        context.Villages.Add(village);
        await context.SaveChangesAsync();
        return village;
    }

    [Fact]
    public async Task GetByVillageAsync_OrdersByYear_AndIncludesSource()
    {
        await using var context = await TestDb.CreateContextAsync();
        var village = await CreateVillageAsync(context);

        var source = new InformationSource { Title = "DoS 2019", AccessedAtUtc = DateTime.UtcNow };
        context.InformationSources.Add(source);
        await context.SaveChangesAsync();

        context.PopulationRecords.AddRange(
            new PopulationRecord { VillageId = village.Id, Population = 1500, ReferenceYear = 2019, SourceId = source.Id },
            new PopulationRecord { VillageId = village.Id, Population = 1200, ReferenceYear = 2010 });
        await context.SaveChangesAsync();

        var repository = new PopulationRecordRepository(context);
        var records = await repository.GetByVillageAsync(village.Id);

        Assert.Equal(2, records.Count);
        Assert.Equal(2010, records[0].ReferenceYear);
        Assert.Equal(2019, records[1].ReferenceYear);
        Assert.NotNull(records[1].Source);
        Assert.Equal("DoS 2019", records[1].Source!.Title);
    }

    [Fact]
    public async Task ExistsForVillageAndYearAsync_ChecksTheRightVillageAndYear()
    {
        await using var context = await TestDb.CreateContextAsync();
        var village = await CreateVillageAsync(context);
        var other = await CreateVillageAsync(context);

        context.PopulationRecords.Add(new PopulationRecord { VillageId = village.Id, Population = 900, ReferenceYear = 2015 });
        await context.SaveChangesAsync();

        var repository = new PopulationRecordRepository(context);

        Assert.True(await repository.ExistsForVillageAndYearAsync(village.Id, 2015));
        Assert.False(await repository.ExistsForVillageAndYearAsync(other.Id, 2015));
        Assert.False(await repository.ExistsForVillageAndYearAsync(village.Id, 2016));

        var record = await context.PopulationRecords.SingleAsync(r => r.VillageId == village.Id);
        Assert.False(await repository.ExistsForVillageAndYearAsync(village.Id, 2015, record.Id));
    }

    [Fact]
    public async Task SourceExistsAsync_MatchesSavedSourcesOnly()
    {
        await using var context = await TestDb.CreateContextAsync();
        var source = new InformationSource { Title = "JPS", AccessedAtUtc = DateTime.UtcNow };
        context.InformationSources.Add(source);
        await context.SaveChangesAsync();

        var repository = new PopulationRecordRepository(context);

        Assert.True(await repository.SourceExistsAsync(source.Id));
        Assert.False(await repository.SourceExistsAsync(source.Id + 100000));
    }

    [Fact]
    public async Task DeleteAsync_RemovesTheRecord()
    {
        await using var context = await TestDb.CreateContextAsync();
        var village = await CreateVillageAsync(context);

        var record = new PopulationRecord { VillageId = village.Id, Population = 700, ReferenceYear = 2001 };
        context.PopulationRecords.Add(record);
        await context.SaveChangesAsync();

        var repository = new PopulationRecordRepository(context);
        await repository.DeleteAsync(record);
        await repository.SaveChangesAsync();

        Assert.Empty(await context.PopulationRecords.Where(r => r.Id == record.Id).ToListAsync());
    }
}
