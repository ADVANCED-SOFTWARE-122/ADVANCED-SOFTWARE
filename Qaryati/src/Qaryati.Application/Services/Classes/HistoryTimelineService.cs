
using FluentValidation;
using Qaryati.Contracts.DTO.Requests.History;
using Qaryati.Contracts.DTO.Responses.History;

namespace Qaryati.Application.HistoryTimeline;

public sealed class HistoryTimelineService(IHistoryTimelineRepository repository,
    IEnumerable<ITimelineGroupingStrategy> strategies,
    IValidator<VillageTimelineRequest> validator) : IHistoryTimelineService
{
    private readonly IReadOnlyDictionary<string, ITimelineGroupingStrategy> _strategies =
        strategies.ToDictionary(x => x.Key, StringComparer.OrdinalIgnoreCase);

    public async Task<VillageTimelineResponse> GetAsync(int villageId, VillageTimelineRequest request,
        CancellationToken ct = default)
    {
        await validator.ValidateAndThrowAsync(request, ct);
        if (villageId <= 0) throw new TimelineVillageNotFoundException(villageId);

        var snapshot = await repository.LoadAsync(villageId, ct);
        var village = snapshot.Village ?? throw new TimelineVillageNotFoundException(villageId);

        var dated = snapshot.Events.Where(x => x.EventDate.HasValue &&
            (!request.FromYear.HasValue || x.EventDate.Value.Year >= request.FromYear.Value) &&
            (!request.ToYear.HasValue || x.EventDate.Value.Year <= request.ToYear.Value))
            .OrderBy(x => x.EventDate).ThenBy(x => x.Id).ToArray();

        var undated = snapshot.Events.Where(x => !x.EventDate.HasValue).OrderBy(x => x.Id).ToArray();
        var visibleUndated = request.IncludeUndated ? undated : Array.Empty<TimelineEvent>();

        var strategy = _strategies[request.Strategy];
        var groups = strategy.Group(dated, request, ct).Select(g => new TimelinePeriodResponse(
            g.Label, g.StartYear, g.EndYear, g.Events.Count, g.Events.Select(Map).ToArray())).ToArray();

        var decades = dated.GroupBy(x => x.EventDate!.Value.Year / 10 * 10)
            .OrderByDescending(x => x.Count()).ThenBy(x => x.Key).FirstOrDefault();

        var years = dated.Select(x => x.EventDate!.Value.Year).Distinct().Order().ToArray();
        int? largestGap = years.Length < 2 ? null : years.Zip(years.Skip(1), (a, b) => b - a).Max();

        var insights = new TimelineInsightsResponse(
            dated.Length,
            visibleUndated.Length,
            dated.Count(x => x.IsApproximateDate) + visibleUndated.Count(x => x.IsApproximateDate),
            years.Length == 0 ? null : years[0],
            years.Length == 0 ? null : years[^1],
            largestGap,
            decades?.Key,
            decades?.Count() ?? 0);

        return new VillageTimelineResponse(village.Id, village.Name, strategy.Key,
            dated.Length + visibleUndated.Length, groups,
            visibleUndated.Select(Map).ToArray(), insights);
    }

    private static TimelineEventResponse Map(TimelineEvent x) =>
        new(x.Id, x.Title, x.Description, x.EventDate, x.IsApproximateDate, x.EventDate?.Year);
}
