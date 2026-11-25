using Qaryati.Contracts.Enums;

namespace Qaryati.Contracts.DTO.Requests.VillageRelationships;

public class CreateVillageRelationshipRequest
{
    public int RelatedVillageId { get; set; }
    public VillageRelationshipType Type { get; set; }
}
