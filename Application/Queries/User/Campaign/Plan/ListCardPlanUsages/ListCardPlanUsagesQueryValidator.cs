using FluentValidation;

namespace Application.Queries.User.Campaign.Plan.ListCardPlanUsages;

public class ListCardPlanUsagesQueryValidator : AbstractValidator<ListCardPlanUsagesQuery>
{
    public ListCardPlanUsagesQueryValidator()
    {
        RuleFor(x => x.CampaignId).NotEmpty();
        RuleFor(x => x.CardId).NotEmpty();
    }
}
