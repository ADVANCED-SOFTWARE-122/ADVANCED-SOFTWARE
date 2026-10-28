namespace Qaryati.Contracts.DTO.Responses.VillageImages;

public class VillageImageResponse
{
    public int Id { get; set; }

    public int VillageId { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public string ContentType { get; set; } = string.Empty;

    public long FileSize { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public string FileUrl { get; set; } = string.Empty;
}
