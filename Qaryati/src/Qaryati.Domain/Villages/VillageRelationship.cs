using System.ComponentModel.DataAnnotations.Schema;
using Qaryati.Domain.Enums;

namespace Qaryati.Domain.Villages;

public class VillageRelationship
{
    public int Id { get; private set; }

    public int VillageId { get; private set; }

    [InverseProperty(nameof(Village.Relationships))]
    public Village Village { get; private set; } = null!;

    public int RelatedVillageId { get; private set; }

    public Village RelatedVillage { get; private set; } = null!;

    public VillageRelationshipType Type { get; private set; }

    private VillageRelationship()
    {
    }

    public VillageRelationship(int villageId, int relatedVillageId, VillageRelationshipType type)
    {
        VillageId = villageId;
        RelatedVillageId = relatedVillageId;
        Type = type;
    }
}
