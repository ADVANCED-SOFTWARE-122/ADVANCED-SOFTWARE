
using FluentValidation;
using Qaryati.Contracts.DTO.Requests.Economy;

namespace Qaryati.Application.Validation;

public class UpdateEconomicActivityValidator
    : AbstractValidator<UpdateEconomicActivityRequest>
{
    public UpdateEconomicActivityValidator()
    {
        RuleFor(x => x.Name)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Economic activity name is required.")
            .Must(name => !string.IsNullOrWhiteSpace(name))
            .WithMessage("Economic activity name cannot contain only whitespace.")
            .MaximumLength(200)
            .WithMessage("Economic activity name must not exceed 200 characters.");

        RuleFor(x => x.Description)
            .MaximumLength(2000)
            .WithMessage("Description must not exceed 2000 characters.");

        RuleFor(x => x.Type)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("Economic activity type is required.")
            .IsInEnum()
            .WithMessage("Invalid economic activity type.");
    }
}
