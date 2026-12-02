
using FluentValidation;
using Qaryati.Contracts.DTO.Requests.PopulationDensity;
using Qaryati.Contracts.DTO.Responses.PopulationDensity;

namespace Qaryati.Application.PopulationDensity;

public sealed class PopulationDensityService(IPopulationDensityRepository repository,
    IEnumerable<IDensityYearStrategy> strategies, IValidator<VillageDensityRequest> villageValidator,
    IValidator<CompareVillageDensityRequest> compareValidator) : IPopulationDensityService
{
    private readonly IReadOnlyDictionary<string, IDensityYearStrategy> _strategies =
        strategies.ToDictionary(x => x.Key, StringComparer.OrdinalIgnoreCase);

    public async Task<VillageDensityResponse> GetVillageAsync(int villageId, VillageDensityRequest request, CancellationToken ct = default)
    {
        await villageValidator.ValidateAndThrowAsync(request, ct);
        if (villageId <= 0) throw new DensityVillageNotFoundException(villageId);

        var snapshot = await repository.LoadAsync([villageId], ct);
        var village = snapshot.Villages.SingleOrDefault(x => x.Id == villageId)
            ?? throw new DensityVillageNotFoundException(villageId);

        return Map(village, snapshot, _strategies[request.Strategy], request.Year);
    }

    public async Task<DensityComparisonResponse> CompareAsync(CompareVillageDensityRequest request, CancellationToken ct = default)
    {
        await compareValidator.ValidateAndThrowAsync(request, ct);

        var snapshot = await repository.LoadAsync(request.VillageIds, ct);
        var villages = snapshot.Villages.ToDictionary(x => x.Id);

        foreach (var id in request.VillageIds)
            if (!villages.ContainsKey(id)) throw new DensityVillageNotFoundException(id);

        var strategy = _strategies[request.Strategy];
        var mapped = request.VillageIds.Select(id => Map(villages[id], snapshot, strategy, request.Year))
            .OrderByDescending(x => x.DensityPerKm2.HasValue)
            .ThenByDescending(x => x.DensityPerKm2)
            .ThenBy(x => x.VillageId).ToArray();

        var values = mapped.Where(x => x.DensityPerKm2.HasValue)
            .Select(x => x.DensityPerKm2!.Value).Order().ToArray();

        double? average = values.Length == 0 ? null : Math.Round(values.Average(), 3);
        double? median = values.Length == 0 ? null : Math.Round(values.Length % 2 == 1
            ? values[values.Length / 2]
            : (values[values.Length / 2 - 1] + values[values.Length / 2]) / 2, 3);

        return new DensityComparisonResponse(strategy.Key, request.Year, "km2", mapped.Length, values.Length,
            average, median, mapped.Select((x, i) => new DensityComparisonItem(
                x.DensityPerKm2.HasValue ? i + 1 : 0, x)).ToArray());
    }

    private static VillageDensityResponse Map(DensityVillage village, DensitySnapshot snapshot,
        IDensityYearStrategy strategy, int? year)
    {
        var population = strategy.Select(snapshot.Populations.Where(x => x.VillageId == village.Id).ToArray(), year);

        var area = snapshot.Areas.Where(x => x.VillageId == village.Id && x.Area.HasValue &&
                double.IsFinite(x.Area.Value) && x.Area.Value > 0)
            .OrderBy(x => x.Id).Select(x => x.Area).FirstOrDefault();

        string status = population is null ? "missing-population" : !area.HasValue ? "missing-area" : "ok";
        double? density = population is null || !area.HasValue
            ? null : Math.Round(population.Population / area.Value, 3);

        return new VillageDensityResponse(village.Id, village.Name, village.Governorate,
            population?.Year, population?.Population, area, density, status);
    }
}
