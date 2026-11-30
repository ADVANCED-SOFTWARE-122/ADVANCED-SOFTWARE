using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using CsvHelper;
using CsvHelper.Configuration;
using Qaryati.Application.Imports;
using Qaryati.Contracts.Enums.Imports;

namespace Qaryati.Infrastructure.Imports;

public class CsvImportParser : IImportParser
{
    public ImportFormat Format => ImportFormat.Csv;

    private static async Task<bool> ReadSafelyAsync(
        CsvReader csv)
    {
        try
        {
            return await csv.ReadAsync();
        }
        catch (CsvHelperException)
        {
            throw new ImportParsingException(
                "Malformed CSV file.");
        }
    }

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
            IgnoreBlankLines = true,
            ExceptionMessagesContainRawData = false
        };

        using var csv = new CsvReader(reader, configuration);

        if (!await ReadSafelyAsync(csv))
            yield break;

        try
        {
            csv.ReadHeader();
        }
        catch (CsvHelperException)
        {
            throw new ImportParsingException(
                "Invalid CSV header.");
        }

        int rowNumber = 0;

        while (await ReadSafelyAsync(csv))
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
