using System.Text.Json;
using Qaryati.Application.Exceptions;
using Qaryati.Application.Services.Interfaces;
using Qaryati.Domain.Enums;
using Qaryati.Domain.Jobs;

namespace Qaryati.Application.Jobs;

public class GovernorateAnalyticsJobHandler : IBackgroundJobHandler
{
    private readonly IGovernorateAnalyticsService _analyticsService;

    public GovernorateAnalyticsJobHandler(IGovernorateAnalyticsService analyticsService)
    {
        _analyticsService = analyticsService;
    }

    public BackgroundJobType Type => BackgroundJobType.GovernorateAnalytics;

    public async Task<string> ExecuteAsync(BackgroundJob job, IJobProgressReporter progressReporter, CancellationToken cancellationToken = default)
    {
        GovernorateAnalyticsJobPayload? payload;

        try
        {
            payload = JsonSerializer.Deserialize<GovernorateAnalyticsJobPayload>(job.Payload);
        }
        catch (JsonException exception)
        {
            throw new PermanentJobException("Invalid analytics payload.", exception);
        }

        if (payload is null || string.IsNullOrWhiteSpace(payload.Governorate) || payload.Governorate.Trim().Length > 100)
            throw new PermanentJobException("Invalid governorate.");

        await progressReporter.ReportAsync(10, cancellationToken);

        try
        {
            var report = await _analyticsService.GetReportAsync(payload.Governorate.Trim(), cancellationToken);
            await progressReporter.ReportAsync(90, cancellationToken);
            var result = JsonSerializer.Serialize(report);
            await progressReporter.ReportAsync(99, cancellationToken);
            return result;
        }
        catch (GovernorateNotFoundException exception)
        {
            throw new PermanentJobException("Governorate was not found.", exception);
        }
    }
}
