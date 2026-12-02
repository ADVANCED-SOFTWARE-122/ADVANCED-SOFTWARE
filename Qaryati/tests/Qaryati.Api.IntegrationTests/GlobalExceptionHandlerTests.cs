using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using Qaryati.Application.Exceptions;
using Qaryati.Exceptions;

namespace Qaryati.Api.IntegrationTests;

public class GlobalExceptionHandlerTests
{
    private readonly Mock<ILogger<GlobalExceptionHandler>> _loggerMock;
    private readonly Mock<IProblemDetailsService> _problemDetailsServiceMock;
    private readonly GlobalExceptionHandler _handler;
    private readonly DefaultHttpContext _httpContext;
    private ProblemDetails? _problemDetails;

    public GlobalExceptionHandlerTests()
    {
        _loggerMock = new Mock<ILogger<GlobalExceptionHandler>>();
        _problemDetailsServiceMock = new Mock<IProblemDetailsService>();
        _httpContext = new DefaultHttpContext();

        _problemDetailsServiceMock.Setup(x => x.WriteAsync(It.IsAny<ProblemDetailsContext>())).Callback<ProblemDetailsContext>(context => _problemDetails = context.ProblemDetails).Returns(ValueTask.CompletedTask);

        _handler = new GlobalExceptionHandler(_loggerMock.Object, _problemDetailsServiceMock.Object);
    }

    [Fact]
    public async Task TryHandleAsync_GovernorateNotFound_Returns404()
    {
        var exception = new GovernorateNotFoundException("Unknown");

        var result = await _handler.TryHandleAsync(_httpContext, exception);

        Assert.True(result);
        Assert.Equal(404, _httpContext.Response.StatusCode);
        Assert.NotNull(_problemDetails);
        Assert.Equal(404, _problemDetails.Status);
    }

    [Fact]
    public async Task TryHandleAsync_ValidationException_Returns400()
    {
        var exception = new ValidationException("Governorate is required.");

        var result = await _handler.TryHandleAsync(_httpContext, exception);

        Assert.True(result);
        Assert.Equal(400, _httpContext.Response.StatusCode);
        Assert.NotNull(_problemDetails);
        Assert.Equal(400, _problemDetails.Status);
    }

    [Fact]
    public async Task TryHandleAsync_UnexpectedException_Returns500()
    {
        var exception = new Exception("Unexpected error");

        var result = await _handler.TryHandleAsync(_httpContext, exception);

        Assert.True(result);
        Assert.Equal(500, _httpContext.Response.StatusCode);
        Assert.NotNull(_problemDetails);
        Assert.Equal(500, _problemDetails.Status);
    }

    [Fact]
    public async Task TryHandleAsync_GovernorateNotFound_ReturnsCorrectTitle()
    {
        var exception = new GovernorateNotFoundException("Unknown");

        await _handler.TryHandleAsync(_httpContext, exception);

        Assert.NotNull(_problemDetails);
        Assert.Equal("Governorate not found", _problemDetails.Title);
    }

    [Fact]
    public async Task TryHandleAsync_GovernorateNotFound_ReturnsCorrectDetails()
    {
        var exception = new GovernorateNotFoundException("Unknown");

        await _handler.TryHandleAsync(_httpContext, exception);

        Assert.NotNull(_problemDetails);
        Assert.Equal(exception.Message, _problemDetails.Detail);
    }

    [Fact]
    public async Task TryHandleAsync_GovernorateNotFound_IncludesTraceId()
    {
        _httpContext.TraceIdentifier = "test-trace-id";

        var exception = new GovernorateNotFoundException("Unknown");

        await _handler.TryHandleAsync(_httpContext, exception);

        Assert.NotNull(_problemDetails);
        Assert.True(_problemDetails.Extensions.ContainsKey("traceId"));
        Assert.Equal("test-trace-id", _problemDetails.Extensions["traceId"]);
    }
}
