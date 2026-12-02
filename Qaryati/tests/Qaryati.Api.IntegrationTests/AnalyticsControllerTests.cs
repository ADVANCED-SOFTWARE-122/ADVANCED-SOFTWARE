using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Qaryati.Application.Exceptions;
using Qaryati.Application.Services.Interfaces;
using Qaryati.Contracts.DTO.Responses.Analytics;
using Qaryati.Controllers;

namespace Qaryati.Api.IntegrationTests;

public class AnalyticsControllerTests
{
    private readonly Mock<IGovernorateAnalyticsService> _serviceMock;
    private readonly AnalyticsController _controller;

    public AnalyticsControllerTests()
    {
        _serviceMock = new Mock<IGovernorateAnalyticsService>();
        _controller = new AnalyticsController(_serviceMock.Object);
    }

    [Fact]
    public async Task GetReport_ValidGovernorate_ReturnsOk()
    {
        var report = new GovernorateReportResponse { Governorate = "Nablus" };

        _serviceMock.Setup(x => x.GetReportAsync("Nablus", It.IsAny<CancellationToken>())).ReturnsAsync(report);

        var result = await _controller.GetReport("Nablus", CancellationToken.None);

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(200, okResult.StatusCode);
    }

    [Fact]
    public async Task GetReport_ValidGovernorate_ReturnsCorrectReport()
    {
        var report = new GovernorateReportResponse
        {
            Governorate = "Nablus",
            TotalVillages = 10,
            TotalPopulation = 50000,
            TotalFacilities = 20,
            SourceCoveragePercentage = 80
        };

        _serviceMock.Setup(x => x.GetReportAsync("Nablus", It.IsAny<CancellationToken>())).ReturnsAsync(report);

        var result = await _controller.GetReport("Nablus", CancellationToken.None);

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<GovernorateReportResponse>(okResult.Value);

        Assert.Same(report, response);
        Assert.Equal("Nablus", response.Governorate);
        Assert.Equal(10, response.TotalVillages);
        Assert.Equal(50000L, response.TotalPopulation);
        Assert.Equal(20, response.TotalFacilities);
        Assert.Equal(80d, response.SourceCoveragePercentage);
    }

    [Fact]
    public async Task GetReport_ValidGovernorate_PassesIdToService()
    {
        var report = new GovernorateReportResponse { Governorate = "Nablus" };

        _serviceMock.Setup(x => x.GetReportAsync("Nablus", It.IsAny<CancellationToken>())).ReturnsAsync(report);

        await _controller.GetReport("Nablus", CancellationToken.None);

        _serviceMock.Verify(x => x.GetReportAsync("Nablus", It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetReport_UnknownGovernorate_ThrowsException()
    {
        _serviceMock.Setup(x => x.GetReportAsync("Unknown", It.IsAny<CancellationToken>())).ThrowsAsync(new GovernorateNotFoundException("Unknown"));

        await Assert.ThrowsAsync<GovernorateNotFoundException>(() => _controller.GetReport("Unknown", CancellationToken.None));
    }

    [Fact]
    public async Task GetReport_InvalidGovernorate_ThrowsValidationException()
    {
        _serviceMock.Setup(x => x.GetReportAsync("", It.IsAny<CancellationToken>())).ThrowsAsync(new ValidationException("Governorate is required."));

        await Assert.ThrowsAsync<ValidationException>(() => _controller.GetReport("", CancellationToken.None));
    }

    [Fact]
    public async Task GetReport_CancellationToken_PassesTokenToService()
    {
        using var cancellationTokenSource = new CancellationTokenSource();
        var cancellationToken = cancellationTokenSource.Token;
        var report = new GovernorateReportResponse { Governorate = "Nablus" };

        _serviceMock.Setup(x => x.GetReportAsync("Nablus", cancellationToken)).ReturnsAsync(report);

        await _controller.GetReport("Nablus", cancellationToken);

        _serviceMock.Verify(x => x.GetReportAsync("Nablus", cancellationToken), Times.Once);
    }
}
