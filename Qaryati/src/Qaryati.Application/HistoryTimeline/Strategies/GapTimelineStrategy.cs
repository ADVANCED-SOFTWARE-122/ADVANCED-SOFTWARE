
using Qaryati.Contracts.DTO.Requests.History;

namespace Qaryati.Application.HistoryTimeline.Strategies;

public sealed class GapTimelineStrategy : ITimelineGroupingStrategy
{
    public string Key => "gap";

    public IReadOnlyList<TimelineGroup> Group(IReadOnlyList<TimelineEvent> datedEvents,
        VillageTimelineRequest request, CancellationToken ct)
    {
        var ordered = datedEvents.OrderBy(x => x.EventDate).ThenBy(x => x.Id).ToArray();
        var result = new List<TimelineGroup>();
        var current = new List<TimelineEvent>();

        foreach (var item in ordered)
        {
            ct.ThrowIfCancellationRequested();

            if (current.Count > 0 &&
                item.EventDate!.Value.Year - current[^1].EventDate!.Value.Year > request.GapYears)
            {
                result.Add(Build(current));
                current = [];
            }

            current.Add(item);
        }

        if (current.Count > 0) result.Add(Build(current));
        return result;
    }

    private static TimelineGroup Build(IReadOnlyList<TimelineEvent> events)
    {
        var start = events[0].EventDate!.Value.Year;
        var end = events[^1].EventDate!.Value.Year;

        return new TimelineGroup(start == end ? start.ToString() : $"{start}–{end}",
            start, end, events.ToArray());
    }
}
