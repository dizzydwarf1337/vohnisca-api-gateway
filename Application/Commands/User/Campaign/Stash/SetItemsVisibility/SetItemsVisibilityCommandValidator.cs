using FluentValidation;

namespace Application.Commands.User.Campaign.Stash.SetItemsVisibility;

public class SetItemsVisibilityCommandValidator : AbstractValidator<SetItemsVisibilityCommand>
{
    public SetItemsVisibilityCommandValidator()
    {
        RuleFor(x => x.StashId).NotEmpty();
        RuleFor(x => x.ItemIds).NotEmpty();
        RuleFor(x => x.IsOpen).NotNull();
    }
}
