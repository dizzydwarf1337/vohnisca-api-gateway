using FluentValidation;

namespace Application.Queries.User.Campaign.Permission.GetMyPermissions;

public class GetMyPermissionsQueryValidator : AbstractValidator<GetMyPermissionsQuery>
{
    public GetMyPermissionsQueryValidator()
    {
        RuleFor(x => x.CampaignId).NotEmpty();
    }
}
