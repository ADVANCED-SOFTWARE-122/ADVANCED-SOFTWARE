
using Qaryati.Contracts.Enums.Villages;
using Qaryati.Domain.Villages;
using Qaryati.Infrastructure.Sorting.Village.Interfaces;
namespace Qaryati.Infrastructure.Sorting.Village.Classes;

public class VillageNameSortStrategy : IVillageSortStrategy
{
    public VillageSortBy SortBy => VillageSortBy.Name;

    public IOrderedQueryable<Domain.Villages.Village> Apply(IQueryable<Domain.Villages.Village> query, SortDirection direction)
    {
        return direction == SortDirection.Desc ? query.OrderByDescending(v => v.Name).ThenBy(v => v.Id) : query.OrderBy(v => v.Name).ThenBy(v => v.Id);
    }
}
