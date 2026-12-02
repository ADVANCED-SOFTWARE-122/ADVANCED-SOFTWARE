using Qaryati.Contracts.Enums.Imports;
using Qaryati.Contracts.DTO.Responses.Imports;

namespace Qaryati.Application.Imports;

public interface IImportService
{
    Task<ImportResultResponse> ImportAsync(
        Stream stream,
        ImportType type,
        ImportFormat format,
        CancellationToken cancellationToken = default);
}
