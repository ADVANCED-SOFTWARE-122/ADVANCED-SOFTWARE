
namespace Qaryati.Contracts.DTO.Requests.History;

public sealed class VillageTimelineRequest
{
    public string Strategy { get; set; } = "decade";
    public int? FromYear { get; set; }
    public int? ToYear { get; set; }
    public int GapYears { get; set; } = 10;
    public bool IncludeUndated { get; set; } = true;
}
