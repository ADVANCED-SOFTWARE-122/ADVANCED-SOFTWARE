using Qaryati.Contracts.Enums.Villages;
using Qaryati.Domain.Villages;
using Qaryati.Infrastructure.Sorting.Village.Interfaces;

namespace Qaryati.Infrastructure.Sorting.Village.Classes;

public class VillageCreatedAtSortStrategy : IVillageSortStrategy
{
    public VillageSortBy SortBy => VillageSortBy.CreatedAtUtc;

    public IOrderedQueryable<Domain.Villages.Village> Apply(IQueryable<Domain.Villages.Village> query, SortDirection direction)
    {
        return direction == SortDirection.Desc ? query.OrderByDescending(v => v.CreatedAtUtc).ThenBy(v => v.Id) : query.OrderBy(v => v.CreatedAtUtc).ThenBy(v => v.Id);
    }
}
