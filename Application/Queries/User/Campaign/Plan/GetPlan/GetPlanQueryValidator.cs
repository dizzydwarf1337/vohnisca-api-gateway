using FluentValidation;

namespace Application.Queries.User.Campaign.Plan.GetPlan;

public class GetPlanQueryValidator : AbstractValidator<GetPlanQuery>
{
    public GetPlanQueryValidator()
    {
        RuleFor(x => x.CampaignId).NotEmpty();
        RuleFor(x => x.PlanId).NotEmpty();
    }
}
