using Qaryati.Contracts.Enums.Imports;

namespace Qaryati.Application.Imports;

public interface IImportParser
{
    ImportFormat Format { get; }

    IAsyncEnumerable<ImportRow<T>> ParseAsync<T>(
        Stream stream,
        CancellationToken cancellationToken = default
    ) where T : class;
}
