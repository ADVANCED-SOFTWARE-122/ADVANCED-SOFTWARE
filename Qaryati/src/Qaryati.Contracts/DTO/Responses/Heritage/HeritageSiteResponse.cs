
namespace Qaryati.Contracts.DTO.Responses.Heritage;

public class HeritageSiteResponse
{
    public int Id { get; set; }

    public int VillageId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public HeritageSiteType Type { get; set; }

    public double? Latitude { get; set; }

    public double? Longitude { get; set; }
}
