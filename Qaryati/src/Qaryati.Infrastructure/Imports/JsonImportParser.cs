using System.Runtime.CompilerServices;
using System.Text.Json;
using Qaryati.Application.Imports;
using Qaryati.Contracts.Enums.Imports;

namespace Qaryati.Infrastructure.Imports;

public class JsonImportParser : IImportParser
{
    public ImportFormat Format => ImportFormat.Json;

    public async IAsyncEnumerable<ImportRow<T>> ParseAsync<T>(
        Stream stream,
        [EnumeratorCancellation]
        CancellationToken cancellationToken = default
    ) where T : class
    {
        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            MaxDepth = 16
        };

        int rowNumber = 0;

        await foreach (var element in
            JsonSerializer.DeserializeAsyncEnumerable<JsonElement>(
                stream,
                options,
                cancellationToken))
        {
            rowNumber++;

            T? data = null;
            string? error = null;

            try
            {
                data = element.Deserialize<T>(options);

                if (data is null)
                    error = "Record cannot be null.";
            }
            catch (JsonException)
            {
                error = "Invalid record format.";
            }

            yield return new ImportRow<T>(
                rowNumber,
                data,
                error
            );
        }
    }
}
