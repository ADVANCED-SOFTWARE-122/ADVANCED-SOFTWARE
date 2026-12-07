
using Qaryati.Contracts.DTO.Requests.Economy;
using Qaryati.Contracts.DTO.Responses.Economy;
using Qaryati.Domain.Economy;

using ContractActivityType =
    Qaryati.Contracts.Enums.Economy.EconomicActivityType;

using DomainActivityType =
    Qaryati.Domain.Enums.EconomicActivityType;

namespace Qaryati.Application.Mappers;

public class EconomicActivityMapper
{
    public EconomicActivityResponse ToResponse(
        EconomicActivity activity)
    {
        return new EconomicActivityResponse
        {
            Id = activity.Id,
            VillageId = activity.VillageId,
            Name = activity.Name,
            Description = activity.Description,
            Type = (ContractActivityType)activity.Type
        };
    }

    public EconomicActivity ToEntity(
        int villageId,
        CreateEconomicActivityRequest request)
    {
        return new EconomicActivity(
            villageId,
            request.Name,
            (DomainActivityType)request.Type!.Value,
            request.Description
        );
    }

    public void UpdateEntity(
        EconomicActivity activity,
        UpdateEconomicActivityRequest request)
    {
        activity.Update(
            request.Name,
            (DomainActivityType)request.Type!.Value,
            request.Description
        );
    }

}
