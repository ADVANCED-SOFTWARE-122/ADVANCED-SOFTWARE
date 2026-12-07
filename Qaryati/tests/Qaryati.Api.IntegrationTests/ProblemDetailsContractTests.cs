using System.Net;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using Qaryati.Api.Controllers.Population;
using Qaryati.Application.Exceptions;
using Qaryati.Application.Population.Interfaces;
using Qaryati.Contracts.DTO.Requests.Population;
using Qaryati.Exceptions;
using Qaryati.Infrastructure.GoogleMaps.Exceptions;
using Xunit;

namespace Qaryati.Api.IntegrationTests;

public class ProblemDetailsContractTests
{
    private readonly Mock<IProblemDetailsService> _problemDetails = new();
    private ProblemDetailsContext? _written;

    private GlobalExceptionHandler CreateHandler()
    {
        _written = null;
        _problemDetails.Setup(s => s.WriteAsync(It.IsAny<ProblemDetailsContext>()))
            .Callback<ProblemDetailsContext>(context => _written = context)
            .Returns(ValueTask.CompletedTask);
        return new GlobalExceptionHandler(
            Mock.Of<ILogger<GlobalExceptionHandler>>(), _problemDetails.Object);
    }

    private static DefaultHttpContext CreateContext(string path = "/api/v1/villages") => new()
    {
        TraceIdentifier = "test-trace-id",
        Request = { Path = path }
    };

    [Fact]
    public async Task UnhandledError_ReturnsProblemDetailsWithTraceId()
    {
        var context = CreateContext();

        var handled = await CreateHandler().TryHandleAsync(
            context, new InvalidOperationException("boom"));

        Assert.True(handled);
        Assert.Equal(500, context.Response.StatusCode);
        Assert.NotNull(_written);
        Assert.Equal(500, _written!.ProblemDetails.Status);
        Assert.Equal("Internal Server Error", _written.ProblemDetails.Title);
        Assert.Equal("/api/v1/villages", _written.ProblemDetails.Instance);
        Assert.Equal("test-trace-id", _written.ProblemDetails.Extensions["traceId"]);
        _problemDetails.Verify(s => s.WriteAsync(It.IsAny<ProblemDetailsContext>()), Times.Once);
    }

    [Fact]
    public async Task DataAnnotationError_ReturnsValidationProblemDetails()
    {
        var context = CreateContext();
        var exception = new ValidationException(
            [new ValidationFailure("Slug", "Slug must be lower case.")]);

        await CreateHandler().TryHandleAsync(context, exception);

        Assert.Equal(400, context.Response.StatusCode);
        Assert.Equal("Validation failed", _written!.ProblemDetails.Title);
        var errors = Assert.IsType<Dictionary<string, string[]>>(_written.ProblemDetails.Extensions["errors"]);
        Assert.True(errors.ContainsKey("Slug"));
    }

    [Fact]
    public async Task VillageNotFound_MapsTo404Problem()
    {
        var context = CreateContext("/api/v1/villages/123");

        await CreateHandler().TryHandleAsync(context, new VillageNotFoundException(123));

        Assert.Equal(404, context.Response.StatusCode);
        Assert.Equal("Village not found", _written!.ProblemDetails.Title);
        Assert.Equal("Village with ID 123 was not found.", _written.ProblemDetails.Detail);
    }

    public static IEnumerable<object[]> GoogleErrors()
    {
        yield return [new GoogleRoutesTimeoutException(new TimeoutException()), 504];
        yield return [new GoogleRoutesUnavailableException(new HttpRequestException("down")), 503];
        yield return [new GoogleRoutesApiException(HttpStatusCode.TooManyRequests), 502];
    }

    [Theory]
    [MemberData(nameof(GoogleErrors))]
    public async Task GoogleErrors_MapToGatewayProblemDetails(Exception exception, int expectedStatus)
    {
        var context = CreateContext();

        await CreateHandler().TryHandleAsync(context, exception);

        Assert.Equal(expectedStatus, context.Response.StatusCode);
        Assert.Equal(expectedStatus, _written!.ProblemDetails.Status);
    }

    [Fact]
    public async Task Conflict_ReturnsPlainJsonWithMessage()
    {
        var service = new Mock<IPopulationRecordService>();
        var request = new CreatePopulationRecordRequest { Population = 120, ReferenceYear = 2019 };
        service.Setup(s => s.CreateAsync(1, request))
            .ThrowsAsync(new InvalidOperationException("A record for 2019 already exists."));

        var result = await new PopulationRecordsController(service.Object).Create(1, request);

        var conflict = Assert.IsType<ConflictObjectResult>(result);
        var message = conflict.Value?.GetType().GetProperty("message")?.GetValue(conflict.Value) as string;
        Assert.Contains("already exists", message);
    }
}
