using FluentValidation;

namespace Application.Commands.User.Campaign.Plan.ReorderPlanMaterials;

public class ReorderPlanMaterialsCommandValidator : AbstractValidator<ReorderPlanMaterialsCommand>
{
    public ReorderPlanMaterialsCommandValidator()
    {
        RuleFor(x => x.CampaignId).NotEmpty();
        RuleFor(x => x.PlanId).NotEmpty();
        RuleFor(x => x.IdempotencyKey).Must(key => Guid.TryParse(key, out _)).WithMessage("Idempotency-Key must be a UUID");
        RuleFor(x => x.ExpectedVersion).NotNull().GreaterThan(0);
        RuleFor(x => x.MaterialIds).NotNull();
    }
}
