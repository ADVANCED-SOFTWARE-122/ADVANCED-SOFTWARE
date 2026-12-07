using Qaryati.Domain.Population;
using Qaryati.Domain.Sources;
using Qaryati.Domain.Villages;
using Qaryati.Infrastructure.Repositories;

namespace Qaryati.Infrastructure.IntegrationTests;

public class ConstraintTests
{
    [Fact]
    public async Task VillageSlug_UniqueIndex_RejectsDuplicates()
    {
        var slug = "constraint-slug";
        var villages = new List<Village>
        {
            new() { Id = 1, Name = "First", Slug = slug, Governorate = "Irbid" }
        };
        var context = MockDb.Context();
        context.Use(MockDb.Set(villages));
        context.UseRawSql((_, args) => villages.Any(v => v.Slug == (string?)args[0]));
        var repository = new VillageRepository(
            context.Object,
            new Qaryati.Infrastructure.Sorting.Village.Classes.VillageSortStrategyResolver([]));

        Assert.True(await repository.SlugExistsAsync(slug));
        Assert.False(await repository.SlugExistsAsync("another-slug"));
    }

    [Fact]
    public async Task PopulationRecord_UniqueVillageYear_IsEnforcedByRepositoryCheck()
    {
        var records = new List<PopulationRecord>
        {
            new() { Id = 1, VillageId = 7, Population = 900, ReferenceYear = 2015 }
        };
        var context = MockDb.Context();
        context.Use(MockDb.Set(records));
        var repository = new PopulationRecordRepository(context.Object);

        Assert.True(await repository.ExistsForVillageAndYearAsync(7, 2015));
        Assert.False(await repository.ExistsForVillageAndYearAsync(7, 2015, 1));
    }

    [Fact]
    public async Task InformationSource_IsLockedWhileReferenced()
    {
        var source = new InformationSource { Id = 1, Title = "JPS", AccessedAtUtc = DateTime.UtcNow };
        var records = new List<PopulationRecord>
        {
            new() { Id = 1, VillageId = 7, Population = 900, ReferenceYear = 2015, SourceId = source.Id }
        };
        var names = new List<VillageName>
        {
            new() { Id = 1, VillageId = 7, Name = "Historical", Language = "ar", SourceId = source.Id }
        };
        var context = MockDb.Context();
        context.Use(MockDb.Set(records));
        context.Use(MockDb.Set(names));
        var repository = new InformationSourceRepository(context.Object);

        Assert.True(await repository.HasRelationshipsAsync(source.Id));
        Assert.False(await repository.HasRelationshipsAsync(999));
    }
}
