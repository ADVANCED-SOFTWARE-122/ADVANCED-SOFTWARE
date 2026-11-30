using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using global::CsvHelper;
using global::CsvHelper.Configuration;
using Qaryati.Application.Imports;
using Qaryati.Contracts.Enums.Imports;

namespace Qaryati.Infrastructure.Imports;

public class CsvImportParser : IImportParser
{
    public ImportFormat Format => ImportFormat.Csv;

    public async IAsyncEnumerable<ImportRow<T>> ParseAsync<T>(
        Stream stream,
        [EnumeratorCancellation]
        CancellationToken cancellationToken = default
    ) where T : class
    {
        using var reader = new StreamReader(
            stream,
            Encoding.UTF8,
            detectEncodingFromByteOrderMarks: true,
            leaveOpen: true
        );

        var configuration = new CsvConfiguration(
            CultureInfo.InvariantCulture)
        {
            PrepareHeaderForMatch =
                args => args.Header.Trim().ToLowerInvariant(),

            TrimOptions = TrimOptions.Trim,
            IgnoreBlankLines = true
        };

        using var csv = new CsvReader(reader, configuration);

        if (!await csv.ReadAsync())
            yield break;

        csv.ReadHeader();

        int rowNumber = 0;

        while (await csv.ReadAsync())
        {
            cancellationToken.ThrowIfCancellationRequested();

            rowNumber++;

            T? data = null;
            string? error = null;

            try
            {
                data = csv.GetRecord<T>();
            }
            catch (CsvHelperException)
            {
                error = "Invalid CSV record.";
            }

            yield return new ImportRow<T>(
                rowNumber,
                data,
                error
            );
        }
    }
}
