using Qaryati.Application.PopulationDensity;

public interface IPopulationDensityRepository
{
    Task<DensitySnapshot> LoadAsync(IReadOnlyCollection<int> villageIds, CancellationToken ct);
}
