using FluentValidation;
using Qaryati.Application.Exceptions;
using Qaryati.Application.Repositories.Interfaces;
using Qaryati.Application.Services.Interfaces;
using Qaryati.Contracts.DTO.Responses.Analytics;

namespace Qaryati.Application.Services.Classes;

public class GovernorateAnalyticsService : IGovernorateAnalyticsService
{
    private readonly IGovernorateAnalyticsRepository _repository;

    public GovernorateAnalyticsService(IGovernorateAnalyticsRepository repository)
    {
        _repository = repository;
    }

    public async Task<GovernorateReportResponse> GetReportAsync(string governorate, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(governorate))
            throw new ValidationException("Governorate is required.");

        governorate = governorate.Trim();

        if (governorate.Length > 100)
            throw new ValidationException("Governorate must not exceed 100 characters.");

        var report = await _repository.GetReportAsync(governorate, cancellationToken);

        if (report is null)
            throw new GovernorateNotFoundException(governorate);

        return report;
    }
}
