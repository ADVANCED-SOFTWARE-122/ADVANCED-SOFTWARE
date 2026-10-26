using System.ComponentModel.DataAnnotations;
using Qaryati.Domain.Enums;

namespace Qaryati.Domain.Villages;

public class VillageName
{
    public int Id { get; private set; }
    public int VillageId { get; private set; }
    public Village Village { get; private set; } = null!;
    [Required]
    [MaxLength(150)]
    public string Name { get; private set; } = string.Empty;
    [Required]
    [MaxLength(50)]
    public string Language { get; private set; } = string.Empty;
    public VillageNameType Type { get; private set; }



    private VillageName()
    {
    }
    public VillageName(int villageId, string name, string language, VillageNameType type)
    {
        VillageId = villageId;
        Name = name;
        Language = language;
        Type = type;
    }

}
