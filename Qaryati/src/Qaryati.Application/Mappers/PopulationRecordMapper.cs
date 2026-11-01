using Qaryati.Contracts.DTO.Requests.Population;
using Qaryati.Contracts.DTO.Responses.Population;
using Qaryati.Domain.Population;

namespace Qaryati.Application.Population.Mappers;

public class PopulationRecordMapper
{
    public PopulationRecordResponse ToResponse(PopulationRecord record)
    {
        return new PopulationRecordResponse
        {
            Id = record.Id,
            VillageId = record.VillageId,
            Population = record.Population,
            ReferenceYear = record.ReferenceYear,
            SourceId = record.SourceId,
            SourceTitle = record.Source?.Title,
            Notes = record.Notes
        };
    }

    public PopulationRecord ToEntity(int villageId, CreatePopulationRecordRequest request)
    {
        return new PopulationRecord
        {
            VillageId = villageId,
            Population = request.Population,
            ReferenceYear = request.ReferenceYear,
            SourceId = request.SourceId,
            Notes = request.Notes
        };
    }

    public void UpdateEntity(PopulationRecord record, UpdatePopulationRecordRequest request)
    {
        record.Population = request.Population;
        record.ReferenceYear = request.ReferenceYear;
        record.SourceId = request.SourceId;
        record.Notes = request.Notes;
    }
}
