using FluentValidation;

namespace Application.Commands.User.Campaign.Plan.AddPlanStep;

public class AddPlanStepCommandValidator : AbstractValidator<AddPlanStepCommand>
{
    public AddPlanStepCommandValidator()
    {
        RuleFor(x => x.CampaignId).NotEmpty();
        RuleFor(x => x.PlanId).NotEmpty();
        RuleFor(x => x.IdempotencyKey).Must(key => Guid.TryParse(key, out _)).WithMessage("Idempotency-Key must be a UUID");
        RuleFor(x => x.ExpectedVersion).NotNull().GreaterThan(0);
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
    }
}
