namespace Qaryati.Contracts.DTO.Responses.Population;

public class PopulationRecordResponse
{
    public int Id { get; set; }

    public int VillageId { get; set; }

    public int Population { get; set; }

    public int ReferenceYear { get; set; }

    public int? SourceId { get; set; }

    public string? SourceTitle { get; set; }

    public string? Notes { get; set; }
}
