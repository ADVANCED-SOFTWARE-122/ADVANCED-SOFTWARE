
namespace Qaryati.Application.PopulationDensity.Strategies;

public sealed class AsOfYearDensityStrategy : IDensityYearStrategy
{
    public string Key => "as-of";

    public DensityPopulation? Select(IReadOnlyList<DensityPopulation> records, int? year) =>
        records.Where(x => !year.HasValue || x.Year <= year.Value)
            .OrderByDescending(x => x.Year).ThenByDescending(x => x.Id).FirstOrDefault();
}
