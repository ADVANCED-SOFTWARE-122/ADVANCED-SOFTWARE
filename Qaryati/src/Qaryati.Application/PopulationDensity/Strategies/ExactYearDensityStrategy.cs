
namespace Qaryati.Application.PopulationDensity.Strategies;

public sealed class ExactYearDensityStrategy : IDensityYearStrategy
{
    public string Key => "exact";

    public DensityPopulation? Select(IReadOnlyList<DensityPopulation> records, int? year)
    {
        if (!year.HasValue) return null;
        return records.Where(x => x.Year == year.Value).OrderByDescending(x => x.Id).FirstOrDefault();
    }
}
