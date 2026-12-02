using Qaryati.Application.HeritagePreservation;
using Xunit;

namespace Qaryati.Application.UnitTests.Services;

public class HeritagePriorityScoringEngineTests
{
    private readonly HeritagePriorityScoringEngine _engine;
    private readonly HeritagePriorityWeights _weights;

    public HeritagePriorityScoringEngineTests()
    {
        _engine = new HeritagePriorityScoringEngine();
        _weights = new HeritagePriorityWeights();
    }

    private static HeritagePriorityCandidate CreateCandidate()
    {
        return new HeritagePriorityCandidate
        {
            SiteId = 1,
            VillageId = 1,
            SiteName = "Historical Site",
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
    public void Calculate_WhenAllDataExists_ReturnsLowPriority()
    {
        var candidate = CreateCandidate();

        var result = _engine.Calculate(candidate, _weights);

        Assert.Equal(0, result.PriorityScore);
        Assert.Equal("Low", result.PriorityLevel);
        Assert.Equal(0, result.EvidencePenalty);
        Assert.Equal(100, result.EvidenceConfidence);
        Assert.Empty(result.Reasons);
    }

    [Fact]
    public void Calculate_WhenAllDataMissing_ReturnsHighPriority()
    {
        var candidate = CreateCandidate();
        candidate.Description = null;
        candidate.Latitude = null;
        candidate.Longitude = null;
        candidate.VillageHistoricalSourceCount = 0;
        candidate.VillageImageCount = 0;

        var result = _engine.Calculate(candidate, _weights);

        Assert.Equal(100, result.PriorityScore);
        Assert.Equal("High", result.PriorityLevel);
        Assert.Equal(100, result.EvidencePenalty);
        Assert.Equal(0, result.EvidenceConfidence);
        Assert.Equal(4, result.Reasons.Count);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Calculate_WhenDescriptionMissing_ReturnsCorrectScore(string? description)
    {
        var candidate = CreateCandidate();
        candidate.Description = description;

        var result = _engine.Calculate(candidate, _weights);

        Assert.Equal(40, result.PriorityScore);
        Assert.Equal("Medium", result.PriorityLevel);
        Assert.Equal(30, result.EvidencePenalty);
        Assert.Equal(70, result.EvidenceConfidence);
        Assert.Contains("Heritage site description is missing.", result.Reasons);
    }

    [Theory]
    [InlineData(null, 35.26)]
    [InlineData(32.22, null)]
    [InlineData(null, null)]
    [InlineData(91.0, 35.26)]
    [InlineData(-91.0, 35.26)]
    [InlineData(32.22, 181.0)]
    [InlineData(32.22, -181.0)]
    [InlineData(double.NaN, 35.26)]
    [InlineData(32.22, double.NaN)]
    [InlineData(double.PositiveInfinity, 35.26)]
    [InlineData(32.22, double.NegativeInfinity)]
    public void Calculate_WhenCoordinatesInvalid_ReturnsCorrectScore(double? latitude, double? longitude)
    {
        var candidate = CreateCandidate();
        candidate.Latitude = latitude;
        candidate.Longitude = longitude;

        var result = _engine.Calculate(candidate, _weights);

        Assert.Equal(30, result.PriorityScore);
        Assert.Equal("Low", result.PriorityLevel);
        Assert.Equal(20, result.EvidencePenalty);
        Assert.Equal(80, result.EvidenceConfidence);
        Assert.Contains("Heritage site coordinates are missing or invalid.", result.Reasons);
    }

    [Theory]
    [InlineData(90, 180)]
    [InlineData(-90, -180)]
    [InlineData(0, 0)]
    public void Calculate_WhenCoordinatesAtValidBoundaries_ReturnsZeroScore(double latitude, double longitude)
    {
        var candidate = CreateCandidate();
        candidate.Latitude = latitude;
        candidate.Longitude = longitude;

        var result = _engine.Calculate(candidate, _weights);

        Assert.Equal(0, result.PriorityScore);
        Assert.Equal(0, result.EvidencePenalty);
        Assert.Empty(result.Reasons);
    }

    [Fact]
    public void Calculate_WhenHistoricalSourcesMissing_ReturnsCorrectScore()
    {
        var candidate = CreateCandidate();
        candidate.VillageHistoricalSourceCount = 0;

        var result = _engine.Calculate(candidate, _weights);

        Assert.Equal(20, result.PriorityScore);
        Assert.Equal(30, result.EvidencePenalty);
        Assert.Equal(70, result.EvidenceConfidence);
        Assert.Contains("No historical sources are recorded for the village.", result.Reasons);
    }

    [Fact]
    public void Calculate_WhenImagesMissing_ReturnsCorrectScore()
    {
        var candidate = CreateCandidate();
        candidate.VillageImageCount = 0;

        var result = _engine.Calculate(candidate, _weights);

        Assert.Equal(10, result.PriorityScore);
        Assert.Equal(20, result.EvidencePenalty);
        Assert.Equal(80, result.EvidenceConfidence);
        Assert.Contains("No images are recorded for the village.", result.Reasons);
    }

    [Fact]
    public void Calculate_WhenMultipleCriteriaMissing_ReturnsCombinedScore()
    {
        var candidate = CreateCandidate();
        candidate.Description = null;
        candidate.Latitude = null;
        candidate.VillageImageCount = 0;

        var result = _engine.Calculate(candidate, _weights);

        Assert.Equal(80, result.PriorityScore);
        Assert.Equal("High", result.PriorityLevel);
        Assert.Equal(70, result.EvidencePenalty);
        Assert.Equal(30, result.EvidenceConfidence);
        Assert.Equal(3, result.Reasons.Count);
    }

    [Fact]
    public void Calculate_WhenScoreEqualsHighPriorityBoundary_ReturnsHigh()
    {
        var candidate = CreateCandidate();
        candidate.Description = null;
        candidate.Latitude = null;

        var result = _engine.Calculate(candidate, _weights);

        Assert.Equal(70, result.PriorityScore);
        Assert.Equal("High", result.PriorityLevel);
    }

    [Fact]
    public void Calculate_WhenCustomWeightsProvided_NormalizesScore()
    {
        var candidate = CreateCandidate();
        candidate.Description = null;
        _weights.MissingDescription = 60;

        var result = _engine.Calculate(candidate, _weights);

        Assert.Equal(50, result.PriorityScore);
        Assert.Equal("Medium", result.PriorityLevel);
    }

    [Theory]
    [InlineData(0, 0, 0, 0)]
    [InlineData(-40, -30, -20, -10)]
    [InlineData(double.NaN, 30, 20, 10)]
    [InlineData(double.PositiveInfinity, 30, 20, 10)]
    public void Calculate_WhenTotalWeightInvalid_ThrowsArgumentException(double description, double coordinates, double sources, double images)
    {
        var candidate = CreateCandidate();

        var weights = new HeritagePriorityWeights
        {
            MissingDescription = description,
            MissingCoordinates = coordinates,
            MissingHistoricalSources = sources,
            MissingImages = images
        };

        Assert.Throws<ArgumentException>(() => _engine.Calculate(candidate, weights));
    }

    [Theory]
    [InlineData(-1, 30, 20, 10)]
    [InlineData(40, -1, 20, 10)]
    [InlineData(40, 30, -1, 10)]
    [InlineData(40, 30, 20, -1)]
    public void Calculate_WhenIndividualWeightNegative_ThrowsArgumentException(double description, double coordinates, double sources, double images)
    {
        var candidate = CreateCandidate();

        var weights = new HeritagePriorityWeights
        {
            MissingDescription = description,
            MissingCoordinates = coordinates,
            MissingHistoricalSources = sources,
            MissingImages = images
        };

        Assert.Throws<ArgumentException>(() => _engine.Calculate(candidate, weights));
    }

    [Fact]
    public void Calculate_ReturnsCorrectCandidateInformation()
    {
        var candidate = CreateCandidate();

        var result = _engine.Calculate(candidate, _weights);

        Assert.Equal(candidate.SiteId, result.SiteId);
        Assert.Equal(candidate.VillageId, result.VillageId);
        Assert.Equal(candidate.SiteName, result.SiteName);
        Assert.Equal(candidate.VillageName, result.VillageName);
        Assert.Equal(candidate.Governorate, result.Governorate);
        Assert.Equal(candidate.VillageHistoricalSourceCount, result.VillageHistoricalSourceCount);
        Assert.Equal(candidate.VillageImageCount, result.VillageImageCount);
    }
}
