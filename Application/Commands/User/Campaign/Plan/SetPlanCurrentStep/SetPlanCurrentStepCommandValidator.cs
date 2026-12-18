using FluentValidation;

namespace Application.Commands.User.Campaign.Plan.SetPlanCurrentStep;

public class SetPlanCurrentStepCommandValidator : AbstractValidator<SetPlanCurrentStepCommand>
{
    public SetPlanCurrentStepCommandValidator()
    {
        RuleFor(x => x.CampaignId).NotEmpty();
        RuleFor(x => x.PlanId).NotEmpty();
        RuleFor(x => x.IdempotencyKey).Must(key => Guid.TryParse(key, out _)).WithMessage("Idempotency-Key must be a UUID");
        RuleFor(x => x.ExpectedVersion).NotNull().GreaterThan(0);
    }
}
