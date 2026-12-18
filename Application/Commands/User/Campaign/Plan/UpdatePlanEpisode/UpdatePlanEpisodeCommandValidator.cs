using FluentValidation;

namespace Application.Commands.User.Campaign.Plan.UpdatePlanEpisode;

public class UpdatePlanEpisodeCommandValidator : AbstractValidator<UpdatePlanEpisodeCommand>
{
    public UpdatePlanEpisodeCommandValidator()
    {
        RuleFor(x => x.CampaignId).NotEmpty();
        RuleFor(x => x.PlanId).NotEmpty();
        RuleFor(x => x.EpisodeId).NotEmpty();
        RuleFor(x => x.IdempotencyKey).Must(key => Guid.TryParse(key, out _)).WithMessage("Idempotency-Key must be a UUID");
        RuleFor(x => x.ExpectedVersion).NotNull().GreaterThan(0);
    }
}
