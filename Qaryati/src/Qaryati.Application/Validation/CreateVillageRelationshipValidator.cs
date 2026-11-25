
using FluentValidation;
using Qaryati.Contracts.DTO.Requests.VillageRelationships;

namespace Qaryati.Application.Validation;

public class CreateVillageRelationshipValidator : AbstractValidator<CreateVillageRelationshipRequest>
{
    public CreateVillageRelationshipValidator()
    {
        RuleFor(x => x.RelatedVillageId).GreaterThan(0).WithMessage("Related village ID must be positive.");
        RuleFor(x => x.Type).IsInEnum().WithMessage("Invalid village relationship type.");
    }
}
