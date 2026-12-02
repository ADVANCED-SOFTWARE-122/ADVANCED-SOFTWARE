
using FluentValidation;
using Qaryati.Application.HistoryTimeline;
using Qaryati.Application.HistoryTimeline.Strategies;
using Qaryati.Application.HistoryTimeline.Validation;
using Qaryati.Contracts.DTO.Requests.History;

namespace Qaryati.Application.UnitTests.HistoryTimeline;

public sealed class HistoryTimelineTests
{
    private sealed class Repository(TimelineSnapshot snapshot) : IHistoryTimelineRepository
    {
        public Task<TimelineSnapshot> LoadAsync(int villageId, CancellationToken ct) =>
            Task.FromResult(snapshot);
    }

    private static HistoryTimelineService Create(params TimelineEvent[] events) => new(
        new Repository(new TimelineSnapshot(new TimelineVillage(1, "Jenin"), events)),
        [new DecadeTimelineStrategy(), new GapTimelineStrategy()], new VillageTimelineValidator());

    private static TimelineEvent Event(int id, int? year, bool approximate = false) =>
        new(id, 1, $"Event {id}", "Description",
            year.HasValue ? new DateTime(year.Value, 1, 1) : null, approximate);

    [Fact]
    public async Task Decade_GroupsEventsByDecade()
    {
        var result = await Create(Event(1, 1948), Event(2, 1949), Event(3, 1967)).GetAsync(1, new());

        Assert.Equal(2, result.Periods.Count);
        Assert.Equal("1940s", result.Periods[0].Label);
        Assert.Equal(2, result.Periods[0].EventCount);
        Assert.Equal(1940, result.Insights.MostActiveDecade);
    }

    [Fact]
    public async Task Gap_GroupsNearbyEventsAndSplitsLargeGap()
    {
        var result = await Create(Event(1, 1948), Event(2, 1952), Event(3, 1967))
            .GetAsync(1, new() { Strategy = "gap", GapYears = 5 });

        Assert.Equal(2, result.Periods.Count);
        Assert.Equal("1948–1952", result.Periods[0].Label);
        Assert.Equal(15, result.Insights.LargestGapYears);
    }

    [Fact]
    public async Task UndatedEventsAreIncludedSeparately()
    {
        var result = await Create(Event(1, null), Event(2, 1948)).GetAsync(1, new());

        Assert.Single(result.Undated);
        Assert.Equal(2, result.TotalEvents);
    }

    [Fact]
    public async Task UndatedEventsCanBeExcluded()
    {
        var result = await Create(Event(1, null)).GetAsync(1,
            new() { IncludeUndated = false });

        Assert.Empty(result.Undated);
        Assert.Equal(0, result.TotalEvents);
    }

    [Fact]
    public async Task YearFilterDoesNotInventMissingDates()
    {
        var result = await Create(Event(1, 1948), Event(2, 1967), Event(3, null))
            .GetAsync(1, new() { FromYear = 1960 });

        Assert.Single(result.Periods);
        Assert.Equal(1967, result.Periods[0].Events.Single().Year);
        Assert.Single(result.Undated);
    }

    [Fact]
    public async Task ApproximateDatesStayFlagged()
    {
        var result = await Create(Event(1, 1948, true)).GetAsync(1, new());

        Assert.True(result.Periods[0].Events[0].IsApproximateDate);
        Assert.Equal(1, result.Insights.ApproximateEvents);
    }

    [Fact]
    public async Task EmptyHistoryReturnsEmptyTimeline()
    {
        var result = await Create().GetAsync(1, new());

        Assert.Empty(result.Periods);
        Assert.Null(result.Insights.LargestGapYears);
    }

    [Fact]
    public async Task InvalidYearRangeThrowsValidationException()
    {
        await Assert.ThrowsAsync<ValidationException>(() =>
            Create().GetAsync(1, new VillageTimelineRequest
            {
                FromYear = 2000,
                ToYear = 1900
            }));
    }

    [Fact]
    public async Task InvalidStrategyThrowsValidationException()
    {
        await Assert.ThrowsAsync<ValidationException>(() =>
            Create().GetAsync(1, new VillageTimelineRequest
            {
                Strategy = "unknown"
            }));
    }

    [Fact]
    public async Task MissingVillageThrowsNotFound()
    {
        var service = new HistoryTimelineService(
            new Repository(new TimelineSnapshot(null, [])),
            [new DecadeTimelineStrategy(), new GapTimelineStrategy()],
            new VillageTimelineValidator());

        await Assert.ThrowsAsync<TimelineVillageNotFoundException>(() =>
            service.GetAsync(99, new()));
    }

    [Fact]
    public async Task SameYearEventsAreOrderedById()
    {
        var result = await Create(Event(3, 2000), Event(1, 2000)).GetAsync(1, new());

        Assert.Equal([1, 3], result.Periods[0].Events.Select(x => x.Id));
    }

    [Fact]
    public async Task HistoricalYearGapsDoNotRequireContinuousRecords()
    {
        var result = await Create(Event(1, 1900), Event(2, 2000)).GetAsync(1, new());

        Assert.Equal(100, result.Insights.LargestGapYears);
    }
}
