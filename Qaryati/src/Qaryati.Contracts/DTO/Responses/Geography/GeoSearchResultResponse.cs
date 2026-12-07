
namespace Qaryati.Contracts.DTO.Responses.Geography;

public class GeoSearchResultResponse
{
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages { get; set; }
    public List<GeoSearchVillageResponse> Items { get; set; } = [];
}
