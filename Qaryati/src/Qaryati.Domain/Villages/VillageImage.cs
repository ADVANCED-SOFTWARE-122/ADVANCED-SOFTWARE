using System.ComponentModel.DataAnnotations;

namespace Qaryati.Domain.Villages;

public class VillageImage
{
    public int Id { get; set; }

    public int VillageId { get; set; }

    [Required, MaxLength(300)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string? Description { get; set; }

    [Required, MaxLength(500)]
    public string FileName { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string ContentType { get; set; } = string.Empty;

    public long FileSize { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public Village Village { get; set; } = null!;
}
