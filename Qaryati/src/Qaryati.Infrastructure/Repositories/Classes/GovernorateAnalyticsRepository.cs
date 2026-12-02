using Microsoft.EntityFrameworkCore;
using Qaryati.Application.Repositories.Interfaces;
using Qaryati.Contracts.DTO.Responses.Analytics;
using Qaryati.Infrastructure.Analytics;
using Qaryati.Infrastructure.Persistence;
using System.Data;

namespace Qaryati.Infrastructure.Repositories.Classes;

public class GovernorateAnalyticsRepository : IGovernorateAnalyticsRepository
{
    private readonly QaryatiDbContext _context;

    public GovernorateAnalyticsRepository(QaryatiDbContext context)
    {
        _context = context;
    }

    public async Task<GovernorateReportResponse?> GetReportAsync(string governorate, CancellationToken cancellationToken = default)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.RepeatableRead, cancellationToken);

        await _context.Database.ExecuteSqlRawAsync("REFRESH MATERIALIZED VIEW CONCURRENTLY governorate_analytics;", cancellationToken);
        await _context.Database.ExecuteSqlRawAsync("REFRESH MATERIALIZED VIEW CONCURRENTLY governorate_facility_distribution;", cancellationToken);

        var report = await _context.Database.SqlQuery<GovernorateAnalyticsRow>($"""
            SELECT *
            FROM governorate_analytics
            WHERE "Governorate" = {governorate}
            """).SingleOrDefaultAsync(cancellationToken);

        if (report is null)
        {
            await transaction.CommitAsync(cancellationToken);
            return null;
        }

        var facilities = await _context.Database.SqlQuery<FacilityDistributionResponse>($"""
            SELECT "Type", "Count", "Percentage"
            FROM governorate_facility_distribution
            WHERE "Governorate" = {governorate}
            ORDER BY "Count" DESC, "Type"
            """).ToListAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);

        return new GovernorateReportResponse
        {
            Governorate = report.Governorate,
            TotalVillages = report.TotalVillages,
            TotalPopulation = report.TotalPopulation,
            VillagesWithPopulation = report.VillagesWithPopulation,
            TotalArea = report.TotalArea,
            PopulationDensity = report.PopulationDensity,
            VillagesWithDensityData = report.VillagesWithDensityData,
            TotalFacilities = report.TotalFacilities,
            FacilityDistribution = facilities,
            VillagesWithSources = report.VillagesWithSources,
            TotalSources = report.TotalSources,
            SourceCoveragePercentage = report.SourceCoveragePercentage,
            GeneratedAtUtc = report.GeneratedAtUtc
        };
    }
}
