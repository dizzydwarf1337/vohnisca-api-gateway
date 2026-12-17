using FluentValidation;

namespace Application.Commands.User.Campaign.Plan.AddPlanMaterial;

public class AddPlanMaterialCommandValidator : AbstractValidator<AddPlanMaterialCommand>
{
    public AddPlanMaterialCommandValidator()
    {
        RuleFor(x => x.CampaignId).NotEmpty();
        RuleFor(x => x.PlanId).NotEmpty();
        RuleFor(x => x.IdempotencyKey).Must(key => Guid.TryParse(key, out _)).WithMessage("Idempotency-Key must be a UUID");
        RuleFor(x => x.ExpectedVersion).NotNull().GreaterThan(0);
        RuleFor(x => x.CardId).NotNull().NotEqual(Guid.Empty);
    }
}
