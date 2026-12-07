using System.ComponentModel.DataAnnotations;
using Qaryati.Contracts.Enums.Villages;
namespace Qaryati.Contracts.DTO.Requests.Villages;

public class VillageQueryRequest
{
    public string? Search { get; set; }

    public string? Governorate { get; set; }

    [Range(1, int.MaxValue)]
    public int Page { get; set; } = 1;

    [Range(1, 100)]
    public int PageSize { get; set; } = 10;
    public VillageSortBy SortBy { get; set; } = VillageSortBy.Name;
    public SortDirection SortDirection { get; set; } = SortDirection.Asc;
}
