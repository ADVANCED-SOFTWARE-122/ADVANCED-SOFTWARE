
using Qaryati.Contracts.Enums.Villages;
namespace Qaryati.Infrastructure.Sorting.Village.Interfaces;

public interface IVillageSortStrategy
{
    VillageSortBy SortBy { get; }
    IOrderedQueryable<Domain.Villages.Village> Apply(IQueryable<Domain.Villages.Village> query, SortDirection direction);
}
