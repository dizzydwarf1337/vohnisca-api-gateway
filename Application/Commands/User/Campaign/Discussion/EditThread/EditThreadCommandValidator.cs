using FluentValidation;

namespace Application.Commands.User.Campaign.Discussion.EditThread;

public class EditThreadCommandValidator : AbstractValidator<EditThreadCommand>
{
    public EditThreadCommandValidator()
    {
        RuleFor(x => x.ThreadId).NotEmpty();
        RuleFor(x => x.Title).NotEmpty().MaximumLength(255);
    }
}
