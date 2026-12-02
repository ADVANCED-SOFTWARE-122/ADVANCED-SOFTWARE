namespace Qaryati.Contracts.DTO.Responses.Imports;

public class ImportErrorResponse
{
    public int Row { get; set; }
    public string Field { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}
