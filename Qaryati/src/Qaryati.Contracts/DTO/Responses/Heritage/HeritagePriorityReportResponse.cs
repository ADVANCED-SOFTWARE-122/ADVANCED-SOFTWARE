namespace Qaryati.Contracts.DTO.Responses.Heritage;

public class HeritagePriorityReportResponse
{
    public int TotalSites { get; set; }
    public List<HeritagePriorityResponse> Priorities { get; set; } = [];
    public DateTime GeneratedAtUtc { get; set; }
    public string Disclaimer { get; set; } = "Decision-support recommendations, not final judgments of historical value.";
}
