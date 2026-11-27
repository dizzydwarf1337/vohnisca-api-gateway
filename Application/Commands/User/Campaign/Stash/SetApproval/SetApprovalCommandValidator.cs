using FluentValidation;

namespace Application.Commands.User.Campaign.Stash.SetApproval;

public class SetApprovalCommandValidator : AbstractValidator<SetApprovalCommand>
{
    public SetApprovalCommandValidator()
    {
        RuleFor(x => x.StashId).NotEmpty();
        RuleFor(x => x.RequireApproval).NotNull();
    }
}
