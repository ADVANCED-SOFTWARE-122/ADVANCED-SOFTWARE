
using Qaryati.Contracts.DTO.Requests.History;
using Qaryati.Contracts.DTO.Responses.History;
using Qaryati.Domain.History;

namespace Qaryati.Application.History.Mappers;

public class HistoricalEventMapper
{
    public HistoricalEventResponse ToResponse(HistoricalEvent record)
    {
        return new HistoricalEventResponse
        {
            Id = record.Id,
            VillageId = record.VillageId,
            Title = record.Title,
            Description = record.Description,
            EventDate = record.EventDate,
            IsApproximateDate = record.IsApproximateDate,
            SourceId = record.SourceId,
            SourceTitle = record.Source?.Title
        };
    }

    public HistoricalEvent ToEntity(
        int villageId,
        CreateHistoricalEventRequest request)
    {
        return new HistoricalEvent
        {
            VillageId = villageId,
            Title = request.Title,
            Description = request.Description,
            EventDate = request.EventDate,
            IsApproximateDate = request.IsApproximateDate,
            SourceId = request.SourceId
        };
    }

    public void UpdateEntity(
        HistoricalEvent record,
        UpdateHistoricalEventRequest request)
    {
        record.Title = request.Title;
        record.Description = request.Description;
        record.EventDate = request.EventDate;
        record.IsApproximateDate = request.IsApproximateDate;
        record.SourceId = request.SourceId;
    }
}
