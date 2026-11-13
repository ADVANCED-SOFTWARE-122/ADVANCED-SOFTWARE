
namespace Qaryati.Contracts.DTO.Responses.History;

public class HistoricalEventResponse{  
    public int Id { get; set; }
    public int VillageId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime? EventDate { get; set; }
    public bool IsApproximateDate { get; set; }
    public int? SourceId { get; set; }
    public string? SourceTitle { get; set; }
}
