using FluentValidation;

namespace Application.Commands.User.Campaign.Chapter.ReleaseChapterLock;

public class ReleaseChapterLockCommandValidator : AbstractValidator<ReleaseChapterLockCommand>
{
    public ReleaseChapterLockCommandValidator()
    {
        RuleFor(x => x.ChapterId).NotEmpty();
        RuleFor(x => x.LockToken).NotEmpty();
    }
}
