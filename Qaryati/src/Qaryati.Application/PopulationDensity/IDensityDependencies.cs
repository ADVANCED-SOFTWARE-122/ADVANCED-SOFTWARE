using Qaryati.Application.PopulationDensity;

public interface IDensityYearStrategy
{
    string Key { get; }
    DensityPopulation? Select(IReadOnlyList<DensityPopulation> records, int? year);
}
