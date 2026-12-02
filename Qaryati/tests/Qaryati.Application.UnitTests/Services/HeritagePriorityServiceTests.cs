using Moq;
using Qaryati.Application.HeritagePreservation;
using Qaryati.Application.Repositories.Interfaces;
using Qaryati.Application.Services.Classes;
using Xunit;

namespace Qaryati.Application.UnitTests.Services;

public class HeritagePriorityServiceTests
{
    private readonly Mock<IHeritagePriorityRepository> _repositoryMock;
    private readonly HeritagePriorityService _service;

    public HeritagePriorityServiceTests()
    {
        _repositoryMock = new Mock<IHeritagePriorityRepository>();
        var scoringEngine = new HeritagePriorityScoringEngine();
        var sensitivityAnalyzer = new HeritagePrioritySensitivityAnalyzer(scoringEngine);
        _service = new HeritagePriorityService(_repositoryMock.Object, sensitivityAnalyzer);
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
    public async Task GetPrioritiesAsync_WhenNoCandidates_ReturnsEmptyReport()
    {
        _repositoryMock.Setup(x => x.GetCandidatesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(new List<HeritagePriorityCandidate>());

        var result = await _service.GetPrioritiesAsync();

        Assert.Equal(0, result.TotalSites);
        Assert.Empty(result.Priorities);
    }

    [Fact]
    public async Task GetPrioritiesAsync_WhenCandidatesExist_ReturnsRankedReport()
    {
        var first = CreateCandidate(1);

        var second = CreateCandidate(2);
        second.Description = null;

        var third = CreateCandidate(3);
        third.Description = null;
        third.Latitude = null;

        var candidates = new List<HeritagePriorityCandidate> { first, second, third };

        _repositoryMock.Setup(x => x.GetCandidatesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(candidates);

        var result = await _service.GetPrioritiesAsync();

        Assert.Equal(3, result.TotalSites);
        Assert.Equal(3, result.Priorities.Count);

        Assert.Equal(3, result.Priorities[0].SiteId);
        Assert.Equal(70, result.Priorities[0].PriorityScore);
        Assert.Equal(1, result.Priorities[0].Rank);

        Assert.Equal(2, result.Priorities[1].SiteId);
        Assert.Equal(40, result.Priorities[1].PriorityScore);
        Assert.Equal(2, result.Priorities[1].Rank);

        Assert.Equal(1, result.Priorities[2].SiteId);
        Assert.Equal(0, result.Priorities[2].PriorityScore);
        Assert.Equal(3, result.Priorities[2].Rank);
    }

    [Fact]
    public async Task GetPrioritiesAsync_ReturnsCorrectGeneratedAtUtc()
    {
        _repositoryMock.Setup(x => x.GetCandidatesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(new List<HeritagePriorityCandidate>());

        var before = DateTime.UtcNow;

        var result = await _service.GetPrioritiesAsync();

        var after = DateTime.UtcNow;

        Assert.InRange(result.GeneratedAtUtc, before, after);
        Assert.Equal(DateTimeKind.Utc, result.GeneratedAtUtc.Kind);
    }

    [Fact]
    public async Task GetPrioritiesAsync_ReturnsDecisionSupportDisclaimer()
    {
        _repositoryMock.Setup(x => x.GetCandidatesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(new List<HeritagePriorityCandidate>());

        var result = await _service.GetPrioritiesAsync();

        Assert.Contains("Decision-support recommendations", result.Disclaimer);
        Assert.Contains("not final judgments of historical value", result.Disclaimer);
        Assert.Contains("documentation gaps", result.Disclaimer);
        Assert.Contains("not verified source reliability", result.Disclaimer);
    }

    [Fact]
    public async Task GetPrioritiesAsync_PassesCancellationTokenToRepository()
    {
        using var cancellationTokenSource = new CancellationTokenSource();
        var cancellationToken = cancellationTokenSource.Token;

        _repositoryMock.Setup(x => x.GetCandidatesAsync(cancellationToken)).ReturnsAsync(new List<HeritagePriorityCandidate>());

        await _service.GetPrioritiesAsync(cancellationToken);

        _repositoryMock.Verify(x => x.GetCandidatesAsync(cancellationToken), Times.Once);
    }

    [Fact]
    public async Task GetPrioritiesAsync_WhenRepositoryThrows_PropagatesException()
    {
        _repositoryMock.Setup(x => x.GetCandidatesAsync(It.IsAny<CancellationToken>())).ThrowsAsync(new InvalidOperationException("Repository error"));

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _service.GetPrioritiesAsync());

        Assert.Equal("Repository error", exception.Message);
    }
}
