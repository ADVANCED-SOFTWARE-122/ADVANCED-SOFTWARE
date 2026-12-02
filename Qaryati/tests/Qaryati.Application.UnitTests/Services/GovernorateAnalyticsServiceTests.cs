using FluentValidation;
using Moq;
using Qaryati.Application.Exceptions;
using Qaryati.Application.Repositories.Interfaces;
using Qaryati.Application.Services.Classes;
using Qaryati.Contracts.DTO.Responses.Analytics;
using Xunit;

namespace Qaryati.Application.UnitTests.Services;

public class GovernorateAnalyticsServiceTests
{
    private readonly Mock<IGovernorateAnalyticsRepository> _repositoryMock;
    private readonly GovernorateAnalyticsService _service;

    public GovernorateAnalyticsServiceTests()
    {
        _repositoryMock = new Mock<IGovernorateAnalyticsRepository>();
        _service = new GovernorateAnalyticsService(_repositoryMock.Object);
    }

    [Fact]
    public async Task GetReportAsync_ValidGovernorate_ReturnsReport()
    {
        var report = new GovernorateReportResponse
        {
            Governorate = "Nablus",
            TotalVillages = 10,
            TotalPopulation = 50000,
            VillagesWithPopulation = 10,
            TotalArea = 100,
            PopulationDensity = 500,
            VillagesWithDensityData = 10,
            TotalFacilities = 20,
            VillagesWithSources = 8,
            TotalSources = 5,
            SourceCoveragePercentage = 80,
            GeneratedAtUtc = DateTime.UtcNow
        };

        _repositoryMock.Setup(x => x.GetReportAsync("Nablus", It.IsAny<CancellationToken>())).ReturnsAsync(report);

        var result = await _service.GetReportAsync("Nablus");

        Assert.NotNull(result);
        Assert.Same(report, result);
        Assert.Equal("Nablus", result.Governorate);
        Assert.Equal(10, result.TotalVillages);
        Assert.Equal(50000L, result.TotalPopulation);
        Assert.Equal(20, result.TotalFacilities);
        Assert.Equal(80d, result.SourceCoveragePercentage);

        _repositoryMock.Verify(x => x.GetReportAsync("Nablus", It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetReportAsync_GovernorateNotFound_ThrowsException()
    {
        _repositoryMock.Setup(x => x.GetReportAsync("Unknown", It.IsAny<CancellationToken>())).ReturnsAsync((GovernorateReportResponse?)null);

        await Assert.ThrowsAsync<GovernorateNotFoundException>(() => _service.GetReportAsync("Unknown"));

        _repositoryMock.Verify(x => x.GetReportAsync("Unknown", It.IsAny<CancellationToken>()), Times.Once);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task GetReportAsync_InvalidGovernorate_ThrowsValidationException(string? governorate)
    {
        await Assert.ThrowsAsync<ValidationException>(() => _service.GetReportAsync(governorate!));

        _repositoryMock.Verify(x => x.GetReportAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task GetReportAsync_GovernorateExceedsMaxLength_ThrowsValidationException()
    {
        var governorate = new string('A', 101);

        await Assert.ThrowsAsync<ValidationException>(() => _service.GetReportAsync(governorate));

        _repositoryMock.Verify(x => x.GetReportAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task GetReportAsync_GovernorateWithSpaces_TrimsGovernorate()
    {
        var report = new GovernorateReportResponse { Governorate = "Nablus" };

        _repositoryMock.Setup(x => x.GetReportAsync("Nablus", It.IsAny<CancellationToken>())).ReturnsAsync(report);

        var result = await _service.GetReportAsync("  Nablus  ");

        Assert.Equal("Nablus", result.Governorate);

        _repositoryMock.Verify(x => x.GetReportAsync("Nablus", It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetReportAsync_GovernorateAtMaxLength_ReturnsReport()
    {
        var governorate = new string('A', 100);
        var report = new GovernorateReportResponse { Governorate = governorate };

        _repositoryMock.Setup(x => x.GetReportAsync(governorate, It.IsAny<CancellationToken>())).ReturnsAsync(report);

        var result = await _service.GetReportAsync(governorate);

        Assert.Equal(governorate, result.Governorate);

        _repositoryMock.Verify(x => x.GetReportAsync(governorate, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetReportAsync_CancellationToken_PassesTokenToRepository()
    {
        using var cancellationTokenSource = new CancellationTokenSource();
        var cancellationToken = cancellationTokenSource.Token;
        var report = new GovernorateReportResponse { Governorate = "Nablus" };

        _repositoryMock.Setup(x => x.GetReportAsync("Nablus", cancellationToken)).ReturnsAsync(report);

        var result = await _service.GetReportAsync("Nablus", cancellationToken);

        Assert.Same(report, result);

        _repositoryMock.Verify(x => x.GetReportAsync("Nablus", cancellationToken), Times.Once);
    }
}
