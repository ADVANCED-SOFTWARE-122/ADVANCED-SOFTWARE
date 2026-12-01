
namespace Qaryati.Contracts.DTO.Requests.Routes;

public sealed class OptimizeVillageRouteRequest
{
    public List<int> VillageIds { get; set; } = [];
    public int StartVillageId { get; set; }
    public bool ReturnToStart { get; set; }
    public string Strategy { get; set; } = "two-opt";
    public string Metric { get; set; } = "straight-line";
}
