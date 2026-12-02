namespace Qaryati.Application.Imports;

public record ImportRow<T>(
    int RowNumber,
    T? Data,
    string? Error = null
) where T : class;
