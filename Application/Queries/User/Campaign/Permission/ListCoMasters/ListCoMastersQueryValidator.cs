using FluentValidation;

namespace Application.Queries.User.Campaign.Permission.ListCoMasters;

public class ListCoMastersQueryValidator : AbstractValidator<ListCoMastersQuery>
{
    public ListCoMastersQueryValidator()
    {
        RuleFor(x => x.CampaignId).NotEmpty();
    }
}
