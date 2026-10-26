namespace Qaryati.Contracts.DTO.Responses.Villages;


public class VillageResponse
{
    public int Id { get; init; }

    public string Name { get; init; } = string.Empty;

    public string Slug { get; init; } = string.Empty;

    public string Governorate { get; init; } = string.Empty;

    public string? Description { get; init; }

    public DateTime CreatedAtUtc { get; init; }

    public DateTime UpdatedAtUtc { get; init; }
}
