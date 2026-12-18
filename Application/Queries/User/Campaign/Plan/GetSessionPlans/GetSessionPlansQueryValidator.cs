using FluentValidation;

namespace Application.Queries.User.Campaign.Plan.GetSessionPlans;

public class GetSessionPlansQueryValidator : AbstractValidator<GetSessionPlansQuery>
{
    public GetSessionPlansQueryValidator()
    {
        RuleFor(x => x.CampaignId).NotEmpty();
        RuleFor(x => x.SessionId).NotEmpty();
    }
}
