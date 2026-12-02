namespace Qaryati.Application.Imports;

public interface IImportLookupRepository
{
    Task<Dictionary<string, int>> GetExistingVillagesAsync(
        IReadOnlyCollection<string> slugs,
        CancellationToken cancellationToken = default);

    Task<HashSet<(int VillageId, int ReferenceYear)>>
        GetExistingPopulationRecordsAsync(
            IReadOnlyCollection<int> villageIds,
            IReadOnlyCollection<int> referenceYears,
            CancellationToken cancellationToken = default);

    Task<HashSet<int>> GetExistingSourceIdsAsync(
        IReadOnlyCollection<int> sourceIds,
        CancellationToken cancellationToken = default);
}
