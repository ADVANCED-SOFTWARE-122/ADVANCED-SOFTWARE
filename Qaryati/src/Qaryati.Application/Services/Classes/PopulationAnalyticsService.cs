
using FluentValidation;
using Qaryati.Contracts.DTO.Requests.PopulationAnalytics;
using Qaryati.Contracts.DTO.Responses.PopulationAnalytics;

namespace Qaryati.Application.PopulationAnalytics;

public sealed class PopulationAnalyticsService(IPopulationAnalyticsRepository repository,
    IEnumerable<IPopulationGrowthStrategy> strategies, IValidator<PopulationAnalyticsRequest> validator,
    IValidator<ComparePopulationGrowthRequest> compareValidator) : IPopulationAnalyticsService
{
    private readonly IReadOnlyDictionary<string, IPopulationGrowthStrategy> _strategies =
        strategies.ToDictionary(x => x.Key, StringComparer.OrdinalIgnoreCase);

    public async Task<VillagePopulationAnalyticsResponse> AnalyzeAsync(int villageId, PopulationAnalyticsRequest request, CancellationToken ct = default)
    {
        await validator.ValidateAndThrowAsync(request, ct);
        if (villageId <= 0) throw new PopulationAnalyticsVillageNotFoundException(villageId);

        var snapshot = await repository.GetAsync([villageId], ct);
        var village = snapshot.Villages.SingleOrDefault(x => x.Id == villageId)
            ?? throw new PopulationAnalyticsVillageNotFoundException(villageId);

        return AnalyzeVillage(village, snapshot.Records, _strategies[request.Strategy], request.FromYear, request.ToYear);
    }

    public async Task<PopulationComparisonResponse> CompareAsync(ComparePopulationGrowthRequest request, CancellationToken ct = default)
    {
        await compareValidator.ValidateAndThrowAsync(request, ct);

        var snapshot = await repository.GetAsync(request.VillageIds, ct);
        var lookup = snapshot.Villages.ToDictionary(x => x.Id);

        foreach (var id in request.VillageIds)
            if (!lookup.ContainsKey(id)) throw new PopulationAnalyticsVillageNotFoundException(id);

        var strategy = _strategies[request.Strategy];

        var items = request.VillageIds.Select(id =>
        {
            var analysis = AnalyzeVillage(lookup[id], snapshot.Records, strategy, request.FromYear, request.ToYear);
            return new VillagePopulationComparisonItem(id, analysis.VillageName, analysis.RecordCount, analysis.FirstYear,
                analysis.LastYear, analysis.TotalChange, analysis.OverallGrowthPercent);
        }).OrderByDescending(x => x.OverallGrowthPercent.HasValue)
          .ThenByDescending(x => x.OverallGrowthPercent)
          .ThenBy(x => x.VillageId)
          .ToArray();

        return new PopulationComparisonResponse(strategy.Key, items);
    }

    private static VillagePopulationAnalyticsResponse AnalyzeVillage(PopulationVillage village,
        IReadOnlyList<PopulationObservation> records, IPopulationGrowthStrategy strategy, int? fromYear, int? toYear)
    {
        var history = records.Where(x => x.VillageId == village.Id &&
                (!fromYear.HasValue || x.Year >= fromYear.Value) &&
                (!toYear.HasValue || x.Year <= toYear.Value))
            .GroupBy(x => x.Year)
            .Select(g => g.OrderByDescending(x => x.Id).First())
            .OrderBy(x => x.Year)
            .ToArray();

        var points = history.Select(x => new PopulationPointResponse(x.Year, x.Population)).ToArray();
        var periods = new List<PopulationGrowthPeriodResponse>();

        for (var i = 1; i < history.Length; i++)
        {
            var before = history[i - 1];
            var after = history[i];
            var years = after.Year - before.Year;
            var change = (long)after.Population - before.Population;

            periods.Add(new PopulationGrowthPeriodResponse(before.Year, after.Year, years, before.Population,
                after.Population, change, Round(strategy.Calculate(before.Population, after.Population, years))));
        }

        long? totalChange = history.Length < 2 ? null : (long)history[^1].Population - history[0].Population;

        double? overall = history.Length < 2 ? null : Round(strategy.Calculate(history[0].Population,
            history[^1].Population, history[^1].Year - history[0].Year));

        return new VillagePopulationAnalyticsResponse(village.Id, village.Name, strategy.Key, history.Length,
            history.Length == 0 ? null : history[0].Year, history.Length == 0 ? null : history[^1].Year,
            totalChange, overall, points, periods);
    }

    private static double? Round(double? value) => value.HasValue ? Math.Round(value.Value, 4) : null;
}
