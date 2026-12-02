
using Qaryati.Contracts.DTO.Requests.History;
using Qaryati.Contracts.DTO.Responses.History;

namespace Qaryati.Application.HistoryTimeline;

public interface IHistoryTimelineRepository
{
    Task<TimelineSnapshot> LoadAsync(int villageId, CancellationToken ct);
}

public interface ITimelineGroupingStrategy
{
    string Key { get; }
    IReadOnlyList<TimelineGroup> Group(IReadOnlyList<TimelineEvent> datedEvents,VillageTimelineRequest request, CancellationToken ct);
}

public interface IHistoryTimelineService
{
    Task<VillageTimelineResponse> GetAsync(int villageId, VillageTimelineRequest request,CancellationToken ct = default);
}
