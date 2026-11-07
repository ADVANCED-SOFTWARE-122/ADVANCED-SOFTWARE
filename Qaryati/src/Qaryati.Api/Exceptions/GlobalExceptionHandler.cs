using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Qaryati.Infrastructure.GoogleMaps.Exceptions;

namespace Qaryati.Exceptions;

public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;
    private readonly IProblemDetailsService _problemDetailsService;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger, IProblemDetailsService problemDetailsService)
    {
        _logger = logger;
        _problemDetailsService = problemDetailsService;
    }

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken = default)
    {
        var (statusCode, title, detail) = exception switch
        {
            ValidationException => (400, "Validation failed", "One or more validation errors occurred."),
            GoogleRoutesTimeoutException => (504, "Gateway Timeout", "The route calculation service timed out."),
            GoogleRoutesUnavailableException => (503, "Service Unavailable", "The route calculation service is unavailable."),
            GoogleRoutesApiException => (502, "Bad Gateway", "The route calculation service returned an error."),
            _ => (500, "Internal Server Error", "An unexpected error occurred.")
        };

        if (statusCode >= 500)
        {
            _logger.LogError(exception, "An exception occurred while processing the request.");
        }
        else
        {
            _logger.LogWarning(exception, "Request validation failed.");
        }

        httpContext.Response.StatusCode = statusCode;
        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = detail,
            Instance = httpContext.Request.Path
        };

        problemDetails.Extensions["traceId"] = httpContext.TraceIdentifier;
        await _problemDetailsService.WriteAsync(
            new ProblemDetailsContext
            {
                HttpContext = httpContext,
                ProblemDetails = problemDetails
            });

        return true;
    }
}
