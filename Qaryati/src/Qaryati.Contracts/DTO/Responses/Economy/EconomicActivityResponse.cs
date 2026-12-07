
using Qaryati.Contracts.Enums.Economy;

namespace Qaryati.Contracts.DTO.Responses.Economy;

public class EconomicActivityResponse
{
    public int Id { get; set; }

    public int VillageId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public EconomicActivityType Type { get; set; }
}
