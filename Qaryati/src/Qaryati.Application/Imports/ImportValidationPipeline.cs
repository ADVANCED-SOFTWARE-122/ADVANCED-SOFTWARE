using FluentValidation;
using Qaryati.Contracts.DTO.Responses.Imports;

namespace Qaryati.Application.Imports;

public class ImportValidationPipeline<T>
    where T : class
{
    private readonly IValidator<T> _validator;

    public ImportValidationPipeline(IValidator<T> validator)
    {
        _validator = validator;
    }

    public async Task<List<ImportErrorResponse>> ValidateAsync(
        ImportRow<T> row,
        CancellationToken cancellationToken = default)
    {
        var errors = new List<ImportErrorResponse>();

        if (row.Error != null || row.Data == null)
        {
            errors.Add(new ImportErrorResponse
            {
                Row = row.RowNumber,
                Field = "Record",
                Message = row.Error ?? "Record is empty."
            });

            return errors;
        }

        var result = await _validator.ValidateAsync(
            row.Data,
            cancellationToken);

        foreach (var error in result.Errors)
        {
            errors.Add(new ImportErrorResponse
            {
                Row = row.RowNumber,
                Field = error.PropertyName,
                Message = error.ErrorMessage
            });
        }

        return errors;
    }
}
