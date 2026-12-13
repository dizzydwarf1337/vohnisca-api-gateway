using FluentValidation;

namespace Application.Commands.User.Campaign.Discussion.DeleteThread;

public class DeleteThreadCommandValidator : AbstractValidator<DeleteThreadCommand>
{
    public DeleteThreadCommandValidator() => RuleFor(x => x.ThreadId).NotEmpty();
}
