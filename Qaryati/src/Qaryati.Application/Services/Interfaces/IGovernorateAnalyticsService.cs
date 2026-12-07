using Qaryati.Contracts.DTO.Responses.Analytics;

namespace Qaryati.Application.Services.Interfaces;

public interface IGovernorateAnalyticsService
{
    Task<GovernorateReportResponse> GetReportAsync(string governorate, CancellationToken cancellationToken = default);
}
