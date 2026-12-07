using System.ComponentModel.DataAnnotations;
using Qaryati.Domain.Enums;
using Qaryati.Domain.Villages;

namespace Qaryati.Domain.Heritage;

public class CulturalCharacteristic
{
    public int Id { get; private set; }

    public int VillageId { get; private set; }

    public Village Village { get; private set; } = null!;

    [Required]
    [MaxLength(200)]
    public string Name { get; private set; } = string.Empty;

    [MaxLength(2000)]
    public string? Description { get; private set; }
    public CulturalCharacteristicType Type { get; private set; }
    private CulturalCharacteristic() { }
    public CulturalCharacteristic(int villageId, string name, CulturalCharacteristicType type, string? description = null)
    {
        VillageId = villageId;
        Name = name;
        Type = type;
        Description = description;
    }
}
