using Qaryati.Contracts.Enums.Villages;
using Qaryati.Infrastructure.Sorting.Village.Classes;
using Qaryati.Infrastructure.Sorting.Village.Interfaces;

namespace Qaryati.Infrastructure.IntegrationTests;

public class VillageSortStrategyResolverTests
{
    [Fact]
    public void Resolve_KnownSort_ReturnsStrategy()
    {
        var resolver = new VillageSortStrategyResolver([new VillageNameSortStrategy()]);

        var strategy = resolver.Resolve(VillageSortBy.Name);

        Assert.IsType<VillageNameSortStrategy>(strategy);
        Assert.Equal(VillageSortBy.Name, strategy.SortBy);
    }

    [Fact]
    public void Resolve_UnknownSort_Throws()
    {
        var resolver = new VillageSortStrategyResolver([]);

        Assert.Throws<ArgumentException>(() => resolver.Resolve(VillageSortBy.Name));
    }
}
