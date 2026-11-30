using FluentValidation;
using Qaryati.Contracts.DTO.Requests.Imports;

namespace Qaryati.Application.Validation;

public class PopulationImportValidator
    : AbstractValidator<PopulationImportRequest>
{
    public PopulationImportValidator()
    {
        RuleFor(x => x.VillageSlug)
            .NotEmpty()
            .MaximumLength(150)
            .Matches(@"^[a-z0-9]+(?:-[a-z0-9]+)*$");

        RuleFor(x => x.Population)
            .NotNull()
            .GreaterThanOrEqualTo(0);

        RuleFor(x => x.ReferenceYear)
            .NotNull()
            .InclusiveBetween(1, 2027);

        RuleFor(x => x.SourceId)
            .GreaterThan(0)
            .When(x => x.SourceId.HasValue);

        RuleFor(x => x.Notes)
            .MaximumLength(2000);
    }
}
