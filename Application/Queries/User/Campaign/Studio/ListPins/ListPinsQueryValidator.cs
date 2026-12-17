using FluentValidation;

namespace Application.Queries.User.Campaign.Studio.ListPins;

public class ListPinsQueryValidator : AbstractValidator<ListPinsQuery>
{
    public ListPinsQueryValidator()
    {
        RuleFor(x => x.CampaignId).NotEmpty();
    }
}
