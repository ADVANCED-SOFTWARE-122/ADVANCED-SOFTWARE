using Qaryati.Contracts.DTO.Responses.Analytics;

namespace Qaryati.Application.Repositories.Interfaces;

public interface IGovernorateAnalyticsRepository
{
    Task<GovernorateReportResponse?> GetReportAsync(string governorate, CancellationToken cancellationToken = default);
}
