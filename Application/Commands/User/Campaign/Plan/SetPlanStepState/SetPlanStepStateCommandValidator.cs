using FluentValidation;

namespace Application.Commands.User.Campaign.Plan.SetPlanStepState;

public class SetPlanStepStateCommandValidator : AbstractValidator<SetPlanStepStateCommand>
{
    public SetPlanStepStateCommandValidator()
    {
        RuleFor(x => x.CampaignId).NotEmpty();
        RuleFor(x => x.PlanId).NotEmpty();
        RuleFor(x => x.StepId).NotEmpty();
        RuleFor(x => x.IdempotencyKey).Must(key => Guid.TryParse(key, out _)).WithMessage("Idempotency-Key must be a UUID");
        RuleFor(x => x.ExpectedVersion).NotNull().GreaterThan(0);
        RuleFor(x => x.State).NotEmpty().Must(s => s is "pending" or "done" or "skipped");
    }
}
