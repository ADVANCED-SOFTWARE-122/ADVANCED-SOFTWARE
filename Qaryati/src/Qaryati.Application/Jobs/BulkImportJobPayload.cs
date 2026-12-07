using Qaryati.Contracts.Enums.Imports;

namespace Qaryati.Application.Jobs;

public class BulkImportJobPayload
{
    public ImportType Type { get; set; }
    public ImportFormat Format { get; set; }
}
