
using System.ComponentModel.DataAnnotations;
using Qaryati.Contracts.Enums.Economy;

namespace Qaryati.Contracts.DTO.Requests.Economy;

public class CreateEconomicActivityRequest
{
    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string? Description { get; set; }

    [Required]
    [EnumDataType(typeof(EconomicActivityType))]
    public EconomicActivityType? Type { get; set; }
}
