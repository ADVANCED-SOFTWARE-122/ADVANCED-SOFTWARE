
using System.ComponentModel.DataAnnotations;

namespace Qaryati.Contracts.DTO.Requests.History;

public class UpdateHistoricalEventRequest
{
    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MaxLength(3000)]
    public string Description { get; set; } = string.Empty;

    public DateTime? EventDate { get; set; }

    public bool IsApproximateDate { get; set; }

    [Range(1, int.MaxValue)]
    public int? SourceId { get; set; }
}
