
using Qaryati.Contracts.DTO.Requests.History;

namespace Qaryati.Application.HistoryTimeline.Strategies;

public sealed class DecadeTimelineStrategy : ITimelineGroupingStrategy
{
    public string Key => "decade";

    public IReadOnlyList<TimelineGroup> Group(IReadOnlyList<TimelineEvent> datedEvents,
        VillageTimelineRequest request, CancellationToken ct)
    {
        return datedEvents.GroupBy(x => (x.EventDate!.Value.Year / 10) * 10)
            .OrderBy(x => x.Key).Select(g =>
            {
                ct.ThrowIfCancellationRequested();

                return new TimelineGroup($"{g.Key}s", g.Key, g.Key + 9,
                    g.OrderBy(x => x.EventDate).ThenBy(x => x.Id).ToArray());
            }).ToArray();
    }
}
