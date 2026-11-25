using Microsoft.EntityFrameworkCore;
using Qaryati.Contracts.Enums.Villages;
using Qaryati.Domain.Villages;
using Qaryati.Infrastructure.Persistence;
using Qaryati.Infrastructure.Repositories;
using Qaryati.Infrastructure.Repositories.Classes;
using Qaryati.Infrastructure.Sorting.Village.Classes;
using Xunit;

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

    private static VillageRepository CreateRepository(QaryatiDbContext context) =>
        new(context, new VillageSortStrategyResolver(
        [
            new VillageNameSortStrategy(),
            new VillageGovernorateSortStrategy(),
            new VillageCreatedAtSortStrategy(),
            new VillageUpdatedAtSortStrategy()
        ]));

    [Fact]
    public async Task AddAsync_ThenGetById_ReturnsSameVillage()
    {
        await using var context = await TestDb.CreateContextAsync();
        var repository = CreateRepository(context);

        var village = NewVillage($"repo-roundtrip-{Guid.NewGuid():N}"[..30], "Roundtrip Village");
        await repository.AddAsync(village);
        await repository.SaveChangesAsync();

        var loaded = await repository.GetByIdAsync(village.Id);

        Assert.NotNull(loaded);
        Assert.Equal("Roundtrip Village", loaded!.Name);
        Assert.Equal(village.Slug, loaded.Slug);
    }

    [Fact]
    public async Task GetAllAsync_Paging_SkipsAndLimits()
    {
        await using var context = await TestDb.CreateContextAsync();
        var repository = CreateRepository(context);

        var suffix = Guid.NewGuid().ToString("N")[..8];
        foreach (var name in new[] { "A", "B", "C" })
        {
            await repository.AddAsync(NewVillage($"repo-page-{name.ToLower()}-{suffix}", $"Paged {name} {suffix}"));
        }
        await repository.SaveChangesAsync();

        var page2 = await repository.GetAllAsync(suffix, null, 2, 2, VillageSortBy.Name, SortDirection.Asc);

        Assert.Single(page2);
        Assert.StartsWith("Paged C", page2[0].Name);
    }

    [Fact]
    public async Task GetAllAsync_SearchFiltersByName()
    {
        await using var context = await TestDb.CreateContextAsync();
        var repository = CreateRepository(context);

        var suffix = Guid.NewGuid().ToString("N")[..8];
        await repository.AddAsync(NewVillage($"repo-search-hit-{suffix}", "Zamalek Town " + suffix));
        await repository.AddAsync(NewVillage($"repo-search-miss-{suffix}", "Something Else " + suffix));
        await repository.SaveChangesAsync();

        var result = await repository.GetAllAsync("Zamalek Town " + suffix, null, 1, 10, VillageSortBy.Name, SortDirection.Asc);

        Assert.Single(result);
        Assert.Contains("Zamalek", result[0].Name);
    }

    [Fact]
    public async Task GetAllAsync_FiltersByGovernorate()
    {
        await using var context = await TestDb.CreateContextAsync();
        var repository = CreateRepository(context);

        var suffix = Guid.NewGuid().ToString("N")[..8];
        await repository.AddAsync(NewVillage($"repo-gov-a-{suffix}", "Gov A " + suffix, "Ajloun"));
        await repository.AddAsync(NewVillage($"repo-gov-b-{suffix}", "Gov B " + suffix, "Karak"));
        await repository.SaveChangesAsync();

        var result = await repository.GetAllAsync(null, "Karak", 1, 10, VillageSortBy.Name, SortDirection.Asc);

        Assert.Single(result);
        Assert.Equal("Karak", result[0].Governorate);
    }

    [Fact]
    public async Task GetAllAsync_SortByName_Descending()
    {
        await using var context = await TestDb.CreateContextAsync();
        var repository = CreateRepository(context);

        var suffix = Guid.NewGuid().ToString("N")[..8];
        await repository.AddAsync(NewVillage($"repo-sort-a-{suffix}", "AAA " + suffix));
        await repository.AddAsync(NewVillage($"repo-sort-z-{suffix}", "ZZZ " + suffix));
        await repository.SaveChangesAsync();

        var result = await repository.GetAllAsync(suffix, null, 1, 10, VillageSortBy.Name, SortDirection.Desc);

        Assert.Equal(2, result.Count);
        Assert.StartsWith("ZZZ", result[0].Name);
        Assert.StartsWith("AAA", result[1].Name);
    }

    [Fact]
    public async Task SlugExistsAsync_TrueOnlyForSavedSlugs()
    {
        await using var context = await TestDb.CreateContextAsync();
        var repository = CreateRepository(context);

        var slug = $"repo-slug-{Guid.NewGuid():N}"[..30];
        await repository.AddAsync(NewVillage(slug, "Slug Village"));
        await repository.SaveChangesAsync();

        Assert.True(await repository.SlugExistsAsync(slug));
        Assert.False(await repository.SlugExistsAsync("this-slug-is-not-there"));
    }

    [Fact]
    public async Task DeleteAsync_RemovesVillageAndItsNames()
    {
        await using var context = await TestDb.CreateContextAsync();
        var repository = CreateRepository(context);

        var village = NewVillage($"repo-cascade-{Guid.NewGuid():N}"[..30], "Cascade Village");
        village.AlternativeNames.Add(new VillageName { Name = "Old Name", Language = "ar", Type = Domain.Enums.VillageNameType.Historical });
        await repository.AddAsync(village);
        await repository.SaveChangesAsync();

        var deleted = await repository.DeleteAsync(village.Id);
        await repository.SaveChangesAsync();

        Assert.True(deleted);
        Assert.Empty(await context.VillageNames.Where(n => n.VillageId == village.Id).ToListAsync());
    }
}
