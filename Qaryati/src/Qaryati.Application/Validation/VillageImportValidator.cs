using FluentValidation;
using Qaryati.Contracts.DTO.Requests.Imports;

namespace Qaryati.Application.Validation;

public class VillageImportValidator
    : AbstractValidator<VillageImportRequest>
{
    public VillageImportValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(150);

        RuleFor(x => x.Slug)
            .NotEmpty()
            .MaximumLength(150)
            .Matches(@"^[a-z0-9]+(?:-[a-z0-9]+)*$")
            .WithMessage("Invalid village slug format.");

        RuleFor(x => x.Governorate)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.Description)
            .MaximumLength(2000);
    }
}
