using Microsoft.AspNetCore.Mvc;
using Moq;
using Qaryati.Application.Services.Interfaces;
using Qaryati.Contracts.DTO.Responses.Heritage;
using Qaryati.Controllers;
using Xunit;

namespace Qaryati.Api.IntegrationTests;

public class HeritagePriorityControllerTests
{
    private readonly Mock<IHeritagePriorityService> _serviceMock;
    private readonly HeritagePriorityController _controller;

    public HeritagePriorityControllerTests()
    {
        _serviceMock = new Mock<IHeritagePriorityService>();
        _controller = new HeritagePriorityController(_serviceMock.Object);
    }

    [Fact]
    public async Task GetPriorities_WhenReportExists_ReturnsOkWithReport()
    {
        var report = new HeritagePriorityReportResponse
        {
            TotalSites = 1,
            Priorities = new List<HeritagePriorityResponse>
            {
                new HeritagePriorityResponse
                {
                    Rank = 1,
                    SiteId = 1,
                    SiteName = "Historical Site",
                    PriorityScore = 80,
                    PriorityLevel = "High"
                }
            }
        };

        _serviceMock.Setup(x => x.GetPrioritiesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(report);

        var result = await _controller.GetPriorities(CancellationToken.None);

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<HeritagePriorityReportResponse>(okResult.Value);

        Assert.Equal(200, okResult.StatusCode);
        Assert.Equal(1, response.TotalSites);
        Assert.Single(response.Priorities);
        Assert.Equal(80, response.Priorities[0].PriorityScore);
        Assert.Same(report, response);
    }

    [Fact]
    public async Task GetPriorities_WhenNoSitesExist_ReturnsOkWithEmptyReport()
    {
        var report = new HeritagePriorityReportResponse
        {
            TotalSites = 0,
            Priorities = new List<HeritagePriorityResponse>()
        };

        _serviceMock.Setup(x => x.GetPrioritiesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(report);

        var result = await _controller.GetPriorities(CancellationToken.None);

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<HeritagePriorityReportResponse>(okResult.Value);

        Assert.Equal(200, okResult.StatusCode);
        Assert.Equal(0, response.TotalSites);
        Assert.Empty(response.Priorities);
    }

    [Fact]
    public async Task GetPriorities_PassesCancellationTokenToService()
    {
        using var cancellationTokenSource = new CancellationTokenSource();
        var cancellationToken = cancellationTokenSource.Token;

        _serviceMock.Setup(x => x.GetPrioritiesAsync(cancellationToken)).ReturnsAsync(new HeritagePriorityReportResponse());

        await _controller.GetPriorities(cancellationToken);

        _serviceMock.Verify(x => x.GetPrioritiesAsync(cancellationToken), Times.Once);
    }

    [Fact]
    public async Task GetPriorities_WhenServiceThrows_PropagatesException()
    {
        _serviceMock.Setup(x => x.GetPrioritiesAsync(It.IsAny<CancellationToken>())).ThrowsAsync(new InvalidOperationException("Service error"));

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _controller.GetPriorities(CancellationToken.None));

        Assert.Equal("Service error", exception.Message);
    }
}
