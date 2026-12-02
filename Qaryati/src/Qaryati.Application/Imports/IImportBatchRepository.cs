using Qaryati.Domain.Villages;
using Qaryati.Domain.Population;

namespace Qaryati.Application.Imports;

public interface IImportBatchRepository
{
    Task InsertVillagesAsync(
        IReadOnlyCollection<Village> villages,
        CancellationToken cancellationToken = default);

    Task InsertPopulationRecordsAsync(
        IReadOnlyCollection<PopulationRecord> records,
        CancellationToken cancellationToken = default);
}
