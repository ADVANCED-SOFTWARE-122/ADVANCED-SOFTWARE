
using System.ComponentModel.DataAnnotations;
using Qaryati.Domain.Enums;

namespace Qaryati.Domain.Economy;

public class EconomicActivity
{
    public int Id { get; private set; }

    public int VillageId { get; private set; }

    [Required]
    [MaxLength(200)]
    public string Name { get; private set; } = string.Empty;

    [MaxLength(2000)]
    public string? Description { get; private set; }

    public EconomicActivityType Type { get; private set; }
    private EconomicActivity() { }

    public EconomicActivity(int villageId,string name,EconomicActivityType type, string? description = null)
    {
        VillageId = villageId;
        Name = name;
        Type = type;
        Description = description;
    }
}
