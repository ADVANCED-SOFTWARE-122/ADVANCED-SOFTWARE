using Moq;
using Qaryati.Contracts.Enums.Villages;
using Qaryati.Domain.Villages;
using Qaryati.Infrastructure.Repositories;
using Qaryati.Infrastructure.Sorting.Village.Classes;

namespace Qaryati.Infrastructure.IntegrationTests;

public class VillageRepositoryTests
{
    private static Village NewVillage(string slug, string name, string governorate = "Irbid") => new()
    {
        Name = name,
        Slug = slug,
        Governorate = governorate,
        Description = "test village",
        CreatedAtUtc = DateTime.UtcNow,
        UpdatedAtUtc = DateTime.UtcNow
    };

    private static VillageRepository CreateRepository(List<Village> data)
    {
        var context = MockDb.Context();
        context.Use(MockDb.Set(data));
        context.UseRawSql((_, args) => data.Any(v => v.Slug == (string?)args[0]));
        return new VillageRepository(context.Object, new VillageSortStrategyResolver(
        [
            new VillageNameSortStrategy(),
            new VillageGovernorateSortStrategy(),
            new VillageCreatedAtSortStrategy(),
            new VillageUpdatedAtSortStrategy()
        ]));
    }

    [Fact]
    public async Task AddAsync_ThenGetById_ReturnsSameVillage()
    {
        var data = new List<Village>();
        var repository = CreateRepository(data);
        var village = NewVillage("repo-roundtrip", "Roundtrip Village");

        await repository.AddAsync(village);
        await repository.SaveChangesAsync();
        var loaded = await repository.GetByIdAsync(village.Id);

        Assert.NotNull(loaded);
        Assert.Equal("Roundtrip Village", loaded!.Name);
        Assert.Equal(village.Slug, loaded.Slug);
        Assert.Contains(village, data);
    }

    [Fact]
    public async Task GetAllAsync_Paging_SkipsAndLimits()
    {
        var data = new List<Village>
        {
            NewVillage("repo-page-a", "Paged A"),
            NewVillage("repo-page-b", "Paged B"),
            NewVillage("repo-page-c", "Paged C")
        };
        var repository = CreateRepository(data);

        var page2 = await repository.GetAllAsync(null, null, 2, 2, VillageSortBy.Name, SortDirection.Asc);

        Assert.Single(page2);
        Assert.StartsWith("Paged C", page2[0].Name);
    }

    [Fact]
    public async Task GetAllAsync_SearchFiltersByName()
    {
        var data = new List<Village>
        {
            NewVillage("repo-search-hit", "Zamalek Town"),
            NewVillage("repo-search-miss", "Something Else")
        };
        var repository = CreateRepository(data);

        var result = await repository.GetAllAsync("Zamalek Town", null, 1, 10, VillageSortBy.Name, SortDirection.Asc);

        Assert.Single(result);
        Assert.Contains("Zamalek", result[0].Name);
    }

    [Fact]
    public async Task GetAllAsync_FiltersByGovernorate()
    {
        var data = new List<Village>
        {
            NewVillage("repo-gov-a", "Gov A", "Ajloun"),
            NewVillage("repo-gov-b", "Gov B", "Karak")
        };
        var repository = CreateRepository(data);

        var result = await repository.GetAllAsync(null, "Karak", 1, 10, VillageSortBy.Name, SortDirection.Asc);

        Assert.Single(result);
        Assert.Equal("Karak", result[0].Governorate);
    }

    [Fact]
    public async Task GetAllAsync_SortByName_Descending()
    {
        var data = new List<Village>
        {
            NewVillage("repo-sort-a", "AAA"),
            NewVillage("repo-sort-z", "ZZZ")
        };
        var repository = CreateRepository(data);

        var result = await repository.GetAllAsync(null, null, 1, 10, VillageSortBy.Name, SortDirection.Desc);

        Assert.Equal(2, result.Count);
        Assert.StartsWith("ZZZ", result[0].Name);
        Assert.StartsWith("AAA", result[1].Name);
    }

    [Fact]
    public async Task SlugExistsAsync_TrueOnlyForSavedSlugs()
    {
        var data = new List<Village> { NewVillage("repo-slug", "Slug Village") };
        var repository = CreateRepository(data);

        Assert.True(await repository.SlugExistsAsync("repo-slug"));
        Assert.False(await repository.SlugExistsAsync("this-slug-is-not-there"));
    }

    [Fact]
    public async Task DeleteAsync_RemovesVillageAndItsNames()
    {
        var village = NewVillage("repo-cascade", "Cascade Village");
        village.AlternativeNames.Add(new VillageName
        {
            Name = "Old Name",
            Language = "ar",
            Type = Qaryati.Domain.Enums.VillageNameType.Historical
        });
        var data = new List<Village> { village };
        var repository = CreateRepository(data);

        var deleted = await repository.DeleteAsync(village.Id);
        await repository.SaveChangesAsync();

        Assert.True(deleted);
        Assert.Empty(data);
        Assert.False(await repository.DeleteAsync(village.Id));
    }
}
