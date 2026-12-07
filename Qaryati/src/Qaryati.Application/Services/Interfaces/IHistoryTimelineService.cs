using Qaryati.Contracts.DTO.Requests.History;
using Qaryati.Contracts.DTO.Responses.History;

public interface IHistoryTimelineService
{
    Task<VillageTimelineResponse> GetAsync(int villageId, VillageTimelineRequest request,
        CancellationToken ct = default);
}
