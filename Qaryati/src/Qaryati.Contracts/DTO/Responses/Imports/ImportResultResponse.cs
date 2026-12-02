namespace Qaryati.Contracts.DTO.Responses.Imports;

public class ImportResultResponse
{
    public int TotalRecords { get; set; }
    public int ImportedRecords { get; set; }
    public int InvalidRecords { get; set; }
    public int DuplicateRecords { get; set; }
    public int FailedRecords { get; set; }

    public string Status { get; set; } = string.Empty;

    public List<ImportErrorResponse> Errors { get; set; } = new();
}
