
using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Qaryati.Application.Exceptions;
using Qaryati.Application.HistoryTimeline;
using Qaryati.Application.PopulationAnalytics;
using Qaryati.Application.PopulationDensity;
using Qaryati.Application.PopulationForecasting;
using Qaryati.Application.Recommendations;
using Qaryati.Application.VillageGraph;
using Qaryati.Infrastructure.GoogleMaps.Exceptions;
using Qaryati.Application.Jobs;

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
            VillageNotFoundException => (404, "Village not found", exception.Message),
            GovernorateNotFoundException => (404, "Governorate not found", exception.Message),
            HistoricalEventNotFoundException => (404, "Historical event not found", exception.Message),
            GoogleRoutesTimeoutException => (504, "Gateway Timeout", "The route calculation service timed out."),
            GoogleRoutesUnavailableException => (503, "Service Unavailable", "The route calculation service is unavailable."),
            GoogleRoutesApiException => (502, "Bad Gateway", "The route calculation service returned an error."),
            HeritageSiteNotFoundException => (404, "Heritage site not found", exception.Message),
            PublicFacilityNotFoundException => (404, "Public facility not found", exception.Message),
            EconomicActivityNotFoundException => (404, "Economic activity not found", exception.Message),
            RecommendationVillageNotFoundException => (404, "Village not found", exception.Message),
            GraphVillageNotFoundException => (404, "Village not found", exception.Message),
            InvalidGraphQueryException => (400, "Invalid graph request", exception.Message),
            RouteVillageMissingException => (404, "Village not found", exception.Message),
            RouteCostUnavailableException => (503, "Route unavailable", exception.Message),
            VillageRelationshipNotFoundException => (404, "Village relationship not found", exception.Message),
            DuplicateVillageRelationshipException => (409, "Duplicate village relationship", exception.Message),
            PopulationAnalyticsVillageNotFoundException => (404, "Village not found", exception.Message),
            ForecastVillageNotFoundException => (404, "Village not found", exception.Message),
            InsufficientForecastDataException => (422, "Insufficient historical data", exception.Message),
            DensityVillageNotFoundException => (404, "Village not found", exception.Message),
            TimelineVillageNotFoundException => (404, "Village not found", exception.Message),
            JobNotFoundException => (404, "Job not found", exception.Message),
            JobIdempotencyConflictException => (409, "Idempotency conflict", exception.Message),
            _ => (500, "Internal Server Error", "An unexpected error occurred.")
        };

        if (statusCode >= 500)
        {
            _logger.LogError(exception, "An exception occurred while processing the request.");
        }
        else
        {
            _logger.LogWarning("Request failed with status {StatusCode}: {Message}", statusCode, exception.Message);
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

        if (exception is ValidationException validationException)
        {
            problemDetails.Extensions["errors"] = validationException.Errors.GroupBy(error => error.PropertyName).ToDictionary(group => group.Key, group => group.Select(error => error.ErrorMessage).ToArray());
        }

        await _problemDetailsService.WriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = problemDetails
        });

        return true;
    }
}
