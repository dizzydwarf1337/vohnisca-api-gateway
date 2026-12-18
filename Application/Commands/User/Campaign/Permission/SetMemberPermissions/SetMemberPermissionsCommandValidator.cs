using FluentValidation;

namespace Application.Commands.User.Campaign.Permission.SetMemberPermissions;

public class SetMemberPermissionsCommandValidator : AbstractValidator<SetMemberPermissionsCommand>
{
    public SetMemberPermissionsCommandValidator()
    {
        RuleFor(x => x.CampaignId).NotEmpty();
        RuleFor(x => x.TargetUserId).NotEmpty();
        RuleFor(x => x.Permissions).NotNull().Must(p => p!.Count <= 100);
        RuleFor(x => x.ExpectedVersion).NotNull().GreaterThanOrEqualTo(0);
    }
}
