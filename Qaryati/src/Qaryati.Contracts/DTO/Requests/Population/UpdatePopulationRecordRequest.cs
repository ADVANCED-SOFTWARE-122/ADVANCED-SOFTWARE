using System.ComponentModel.DataAnnotations;

namespace Qaryati.Contracts.DTO.Requests.Population;

public class UpdatePopulationRecordRequest
{
    [Range(0, int.MaxValue)]
    public int Population { get; set; }

    [Range(1, 2027)]
    public int ReferenceYear { get; set; }

    [Range(1, int.MaxValue)]
    public int? SourceId { get; set; }

    [MaxLength(2000)]
    public string? Notes { get; set; }
}
