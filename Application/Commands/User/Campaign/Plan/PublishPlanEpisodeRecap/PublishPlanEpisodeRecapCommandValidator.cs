using FluentValidation;

namespace Application.Commands.User.Campaign.Plan.PublishPlanEpisodeRecap;

public class PublishPlanEpisodeRecapCommandValidator : AbstractValidator<PublishPlanEpisodeRecapCommand>
{
    public PublishPlanEpisodeRecapCommandValidator()
    {
        RuleFor(x => x.CampaignId).NotEmpty();
        RuleFor(x => x.PlanId).NotEmpty();
        RuleFor(x => x.EpisodeId).NotEmpty();
        RuleFor(x => x.IdempotencyKey).Must(key => Guid.TryParse(key, out _)).WithMessage("Idempotency-Key must be a UUID");
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.IsPublic).NotNull();
    }
}
