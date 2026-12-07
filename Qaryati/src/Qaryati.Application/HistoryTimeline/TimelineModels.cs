
namespace Qaryati.Application.HistoryTimeline;

public sealed record TimelineVillage(int Id, string Name);

public sealed record TimelineEvent(int Id, int VillageId, string Title, string Description, DateTime? EventDate, bool IsApproximateDate);

public sealed record TimelineSnapshot(TimelineVillage? Village, IReadOnlyList<TimelineEvent> Events);

public sealed record TimelineGroup(string Label, int? StartYear, int? EndYear, IReadOnlyList<TimelineEvent> Events);
