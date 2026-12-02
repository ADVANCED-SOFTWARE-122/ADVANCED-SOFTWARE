
namespace Qaryati.Contracts.DTO.Responses.History;

public sealed record TimelineEventResponse(int Id, string Title, string Description, DateTime? EventDate,
    bool IsApproximateDate, int? Year);

public sealed record TimelinePeriodResponse(string Label, int? StartYear, int? EndYear, int EventCount,
    IReadOnlyList<TimelineEventResponse> Events);

public sealed record TimelineInsightsResponse(int DatedEvents, int UndatedEvents, int ApproximateEvents,
    int? EarliestYear, int? LatestYear, int? LargestGapYears, int? MostActiveDecade, int MostActiveDecadeCount);

public sealed record VillageTimelineResponse(int VillageId, string VillageName, string Strategy, int TotalEvents,
    IReadOnlyList<TimelinePeriodResponse> Periods, IReadOnlyList<TimelineEventResponse> Undated,
    TimelineInsightsResponse Insights);
