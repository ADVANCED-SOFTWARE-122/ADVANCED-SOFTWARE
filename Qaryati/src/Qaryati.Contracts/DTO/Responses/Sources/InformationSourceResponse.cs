namespace Qaryati.Contracts.DTO.Responses.Sources;

public class InformationSourceResponse
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? Publisher { get; set; }

    public string? Url { get; set; }

    public DateTime? PublishedAtUtc { get; set; }

    public DateTime AccessedAtUtc { get; set; }

    public string? Notes { get; set; }
}
