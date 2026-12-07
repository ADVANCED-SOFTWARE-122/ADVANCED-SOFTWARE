
using Qaryati.Application.HistoryTimeline;

public interface IHistoryTimelineRepository
{
    Task<TimelineSnapshot> LoadAsync(int villageId, CancellationToken ct);
}
