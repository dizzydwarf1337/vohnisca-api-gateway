using FluentValidation;

namespace Application.Queries.User.Campaign.Studio.SearchCampaign;

public class SearchCampaignQueryValidator : AbstractValidator<SearchCampaignQuery>
{
    public SearchCampaignQueryValidator()
    {
        RuleFor(x => x.CampaignId).NotEmpty();
        RuleFor(x => x.Q).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Limit).InclusiveBetween(1, 10).When(x => x.Limit is not null);
    }
}
