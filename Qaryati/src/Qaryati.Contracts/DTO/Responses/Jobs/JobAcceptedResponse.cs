namespace Qaryati.Contracts.DTO.Responses.Jobs;

public class JobAcceptedResponse
{
    public Guid JobId { get; set; }
    public string Status { get; set; } = string.Empty;
    public string StatusUrl { get; set; } = string.Empty;
    public bool IsExistingJob { get; set; }
}
