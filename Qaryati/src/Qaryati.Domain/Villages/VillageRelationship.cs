
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using Qaryati.Domain.Enums;

namespace Qaryati.Domain.Villages;

[Index(nameof(VillageId), nameof(RelatedVillageId), nameof(Type), IsUnique = true)]
public class VillageRelationship
{
    public int Id { get; set; }

    public int VillageId { get; set; }

    [ForeignKey(nameof(VillageId))]
    [InverseProperty(nameof(Village.Relationships))]
    public Village Village { get; set; } = null!;

    public int RelatedVillageId { get; set; }

    [ForeignKey(nameof(RelatedVillageId))]
    public Village RelatedVillage { get; set; } = null!;

    public VillageRelationshipType Type { get; set; }
}
