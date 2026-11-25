
using Qaryati.Contracts.Enums;

namespace Qaryati.Contracts.DTO.Responses.VillageRelationships;

public class VillageRelationshipResponse
{
    public int Id { get; set; }
    public int VillageId { get; set; }
    public int RelatedVillageId { get; set; }
    public string RelatedVillageName { get; set; } = string.Empty;
    public VillageRelationshipType Type { get; set; }
}

