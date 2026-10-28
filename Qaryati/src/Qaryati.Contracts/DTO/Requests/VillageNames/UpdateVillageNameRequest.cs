using  Qaryati.Contracts.Enums.Villages;

namespace Qaryati.Contracts.DTO.Requests.VillageNames;

public class UpdateVillageNameRequest
{
    public string Name { get; set; } = string.Empty;
    public string Language { get; set; } = string.Empty;
    public VillageNameType Type { get; set; }
    public int? SourceId { get; set; }
}