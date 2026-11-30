namespace Qaryati.Contracts.DTO.Requests.Imports;

public class PopulationImportRequest
{
    public string? VillageSlug { get; set; }
    public int? Population { get; set; }
    public int? ReferenceYear { get; set; }
    public int? SourceId { get; set; }
    public string? Notes { get; set; }
}
