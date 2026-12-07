
using Qaryati.Contracts.DTO.Requests.History;
using Qaryati.Contracts.DTO.Responses.History;

namespace Qaryati.Application.HistoryTimeline;

public interface ITimelineGroupingStrategy
{
    string Key { get; }
    IReadOnlyList<TimelineGroup> Group(IReadOnlyList<TimelineEvent> datedEvents, VillageTimelineRequest request, CancellationToken ct);
}

