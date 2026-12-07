using Qaryati.Application.Jobs;
using Qaryati.Contracts.Enums.Imports;
using Qaryati.Contracts.DTO.Responses.Imports;

namespace Qaryati.Application.Imports;

public interface IBackgroundImportService
{
    Task<ImportResultResponse> ImportInBackgroundAsync(Stream stream, ImportType type, ImportFormat format, IJobProgressReporter progressReporter, CancellationToken cancellationToken = default);
}
