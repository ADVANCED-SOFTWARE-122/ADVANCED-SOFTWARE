using System.ComponentModel.DataAnnotations;

namespace Qaryati.Contracts.DTO.Requests.Sources;

public class UpdateInformationSourceRequest
{
    [Required]
    [MaxLength(300)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(200)]
    public string? Publisher { get; set; }

    [Url]
    [MaxLength(2000)]
    public string? Url { get; set; }

    public DateTime? PublishedAtUtc { get; set; }

    [MaxLength(2000)]
    public string? Notes { get; set; }
}
