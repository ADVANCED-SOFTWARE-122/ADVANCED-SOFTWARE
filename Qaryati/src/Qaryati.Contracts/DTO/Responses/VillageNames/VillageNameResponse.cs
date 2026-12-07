

using Qaryati.Contracts.Enums.Villages;

namespace Qaryati.Contracts.DTO.Responses.VillageNames;

public class VillageNameResponse
{
    public int Id { get; set; }
    public int VillageId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Language { get; set; } = string.Empty;
    public VillageNameType Type { get; set; }
    public int? SourceId { get; set; }
}
