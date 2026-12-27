using FluentValidation;

namespace Application.Commands.User.Campaign.Chapter.AcquireChapterLock;

public class AcquireChapterLockCommandValidator : AbstractValidator<AcquireChapterLockCommand>
{
    public AcquireChapterLockCommandValidator()
    {
        RuleFor(x => x.ChapterId).NotEmpty();
    }
}
