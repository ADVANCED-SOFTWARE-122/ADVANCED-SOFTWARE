using Qaryati.Contracts.Enums.Villages;
using Qaryati.Domain.Villages;
using Qaryati.Infrastructure.Sorting.Village.Interfaces;

namespace Qaryati.Infrastructure.Sorting.Village.Classes;

public class VillageGovernorateSortStrategy : IVillageSortStrategy
{
    public VillageSortBy SortBy => VillageSortBy.Governorate;

    public IOrderedQueryable<Domain.Villages.Village> Apply(IQueryable<Domain.Villages.Village> query, SortDirection direction)
    {
        return direction == SortDirection.Desc ? query.OrderByDescending(v => v.Governorate).ThenBy(v => v.Id) : query.OrderBy(v => v.Governorate).ThenBy(v => v.Id);
    }
}
