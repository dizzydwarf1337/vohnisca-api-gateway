using Application.Core.Validation;
using FluentValidation;

namespace Application.Queries.User.Campaign.Card.ListCampaignCards;

public class ListCampaignCardsQueryValidator : AbstractValidator<ListCampaignCardsQuery>
{
    public const int LargestPage = 100;

    public ListCampaignCardsQueryValidator()
    {
        RuleFor(x => x.CampaignId).NotEmpty();
        RuleFor(x => x.Kind).Must(CardKinds.IsKnown)
            .WithMessage($"Kind must be one of {string.Join(", ", CardKinds.All)}.");
        RuleFor(x => x.Page).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, LargestPage);
        RuleFor(x => x.Search).MaximumLength(200);
        RuleFor(x => x.Visibility).Must(x => x is null or "all" or "public" or "private");
        RuleFor(x => x.ItemMode).Must(x => x is null or "items" or "containers");
        RuleFor(x => x.Roles).Must(x => x is null || x.Length <= 2);
        RuleForEach(x => x.Roles).Must(x => x is "bestiary" or "character");
        RuleFor(x => x.CreatureTypes).Must(x => x is null || x.Length <= 50);
        RuleForEach(x => x.CreatureTypes).NotEmpty().MaximumLength(80);
        RuleFor(x => x.ChallengeRatings).Must(x => x is null || x.Length <= 50);
        RuleForEach(x => x.ChallengeRatings).Must(x => double.IsFinite(x) && x >= 0 && x <= 100);
    }
}
