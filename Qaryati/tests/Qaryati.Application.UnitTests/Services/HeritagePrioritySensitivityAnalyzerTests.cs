using Qaryati.Application.HeritagePreservation;
using Xunit;

namespace Qaryati.Application.UnitTests.Services;

public class HeritagePrioritySensitivityAnalyzerTests
{
    private readonly HeritagePrioritySensitivityAnalyzer _analyzer;
    private readonly HeritagePriorityWeights _weights;

    public HeritagePrioritySensitivityAnalyzerTests()
    {
        _analyzer = new HeritagePrioritySensitivityAnalyzer(new HeritagePriorityScoringEngine());
        _weights = new HeritagePriorityWeights();
    }

    private static HeritagePriorityCandidate CreateCandidate(int id)
    {
        return new HeritagePriorityCandidate
        {
            SiteId = id,
            VillageId = 1,
            SiteName = $"Historical Site {id}",
            VillageName = "Test Village",
            Governorate = "Nablus",
            Description = "Historical site description",
            Latitude = 32.22,
            Longitude = 35.26,
            VillageHistoricalSourceCount = 2,
            VillageImageCount = 3
        };
    }

    [Fact]
    public void Analyze_WhenCandidatesEmpty_ReturnsEmptyList()
    {
        var candidates = new List<HeritagePriorityCandidate>();

        var result = _analyzer.Analyze(candidates, _weights);

        Assert.Empty(result);
    }

    [Fact]
    public void Analyze_WhenSingleCandidate_ReturnsRankOne()
    {
        var candidate = CreateCandidate(1);

        var result = _analyzer.Analyze([candidate], _weights);

        var item = Assert.Single(result);
        Assert.Equal(1, item.Rank);
        Assert.Equal(1, item.MinimumRank);
        Assert.Equal(1, item.MaximumRank);
        Assert.True(item.RankingStable);
    }

    [Fact]
    public void Analyze_WhenDifferentScores_ReturnsDescendingOrder()
    {
        var first = CreateCandidate(1);

        var second = CreateCandidate(2);
        second.Description = null;

        var third = CreateCandidate(3);
        third.Description = null;
        third.Latitude = null;

        var result = _analyzer.Analyze([first, second, third], _weights);

        Assert.Equal(3, result.Count);
        Assert.Equal(3, result[0].SiteId);
        Assert.Equal(2, result[1].SiteId);
        Assert.Equal(1, result[2].SiteId);
        Assert.Equal(1, result[0].Rank);
        Assert.Equal(2, result[1].Rank);
        Assert.Equal(3, result[2].Rank);
    }

    [Fact]
    public void Analyze_WhenScoresEqual_AssignsSameRank()
    {
        var first = CreateCandidate(1);
        first.Description = null;

        var second = CreateCandidate(2);
        second.Description = null;

        var third = CreateCandidate(3);

        var result = _analyzer.Analyze([first, second, third], _weights);

        Assert.Equal(1, result[0].Rank);
        Assert.Equal(1, result[1].Rank);
        Assert.Equal(3, result[2].Rank);
    }

    [Fact]
    public void Analyze_WhenScoresEqual_OrdersBySiteId()
    {
        var first = CreateCandidate(3);
        var second = CreateCandidate(1);
        var third = CreateCandidate(2);

        var result = _analyzer.Analyze([first, second, third], _weights);

        Assert.Equal(1, result[0].SiteId);
        Assert.Equal(2, result[1].SiteId);
        Assert.Equal(3, result[2].SiteId);
    }

    [Fact]
    public void Analyze_WhenWeightsChange_CalculatesMinimumAndMaximumScores()
    {
        var candidate = CreateCandidate(1);
        candidate.Description = null;

        var result = _analyzer.Analyze([candidate], _weights);

        var item = Assert.Single(result);
        Assert.Equal(40, item.PriorityScore);
        Assert.Equal(34.78, item.MinimumScore);
        Assert.Equal(44.44, item.MaximumScore);
    }

    [Fact]
    public void Analyze_WhenRankingChanges_ReturnsUnstableRanking()
    {
        var first = CreateCandidate(1);
        first.Description = null;

        var second = CreateCandidate(2);
        second.Latitude = null;
        second.VillageImageCount = 0;

        var result = _analyzer.Analyze([first, second], _weights);

        Assert.All(result, item => Assert.False(item.RankingStable));
        Assert.All(result, item => Assert.Equal(1, item.MinimumRank));
        Assert.All(result, item => Assert.Equal(2, item.MaximumRank));
    }

    [Fact]
    public void Analyze_WhenRankingDoesNotChange_ReturnsStableRanking()
    {
        var first = CreateCandidate(1);
        first.Description = null;
        first.Latitude = null;

        var second = CreateCandidate(2);

        var result = _analyzer.Analyze([first, second], _weights);

        Assert.All(result, item => Assert.True(item.RankingStable));
        Assert.Equal(1, result[0].MinimumRank);
        Assert.Equal(1, result[0].MaximumRank);
        Assert.Equal(2, result[1].MinimumRank);
        Assert.Equal(2, result[1].MaximumRank);
    }

    [Fact]
    public void Analyze_WhenAllDataMissing_ScoreRemainsOneHundred()
    {
        var candidate = CreateCandidate(1);
        candidate.Description = null;
        candidate.Latitude = null;
        candidate.Longitude = null;
        candidate.VillageHistoricalSourceCount = 0;
        candidate.VillageImageCount = 0;

        var result = _analyzer.Analyze([candidate], _weights);

        var item = Assert.Single(result);
        Assert.Equal(100, item.PriorityScore);
        Assert.Equal(100, item.MinimumScore);
        Assert.Equal(100, item.MaximumScore);
        Assert.True(item.RankingStable);
    }

    [Fact]
    public void Analyze_DoesNotModifyOriginalWeights()
    {
        var candidate = CreateCandidate(1);
        candidate.Description = null;

        _analyzer.Analyze([candidate], _weights);

        Assert.Equal(40, _weights.MissingDescription);
        Assert.Equal(30, _weights.MissingCoordinates);
        Assert.Equal(20, _weights.MissingHistoricalSources);
        Assert.Equal(10, _weights.MissingImages);
    }
}
