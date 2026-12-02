
namespace Qaryati.Contracts.DTO.Requests.PopulationDensity;

public sealed class VillageDensityRequest
{
    public string Strategy { get; set; } = "as-of";
    public int? Year { get; set; }
}

public sealed class CompareVillageDensityRequest : VillageDensityRequestBase { }

public class VillageDensityRequestBase
{
    public List<int> VillageIds { get; set; } = [];
    public string Strategy { get; set; } = "exact";
    public int? Year { get; set; }
}
