using Qaryati.Contracts.Enums.Villages;
using Qaryati.Infrastructure.Sorting.Village.Interfaces;

namespace Qaryati.Infrastructure.Sorting.Village.Classes;

public class VillageSortStrategyResolver
{
    private readonly IEnumerable<IVillageSortStrategy> _strategies;

    public VillageSortStrategyResolver(
        IEnumerable<IVillageSortStrategy> strategies)
    {
        _strategies = strategies;
    }

    public IVillageSortStrategy Resolve(VillageSortBy sortBy)
    {
        foreach (var strategy in _strategies)
        {
            if (strategy.SortBy == sortBy)
            {
                return strategy;
            }
        }

        throw new ArgumentException("Unsupported sort field.");
    }
}
