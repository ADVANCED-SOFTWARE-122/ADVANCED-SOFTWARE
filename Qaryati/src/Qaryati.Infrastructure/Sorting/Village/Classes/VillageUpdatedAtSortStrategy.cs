using Qaryati.Contracts.Enums.Villages;
using Qaryati.Domain.Villages;
using Qaryati.Infrastructure.Sorting.Village.Interfaces;

namespace Qaryati.Infrastructure.Sorting.Village.Classes;

public class VillageUpdatedAtSortStrategy : IVillageSortStrategy
{
    public VillageSortBy SortBy => VillageSortBy.UpdatedAtUtc;

    public IOrderedQueryable<Domain.Villages.Village> Apply(IQueryable<Domain.Villages.Village> query, SortDirection direction)
    {
        return direction == SortDirection.Desc ? query.OrderByDescending(v => v.UpdatedAtUtc).ThenBy(v => v.Id) : query.OrderBy(v => v.UpdatedAtUtc).ThenBy(v => v.Id);
    }
}
