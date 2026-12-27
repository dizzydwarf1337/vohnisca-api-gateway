using FluentValidation;

namespace Application.Commands.User.Campaign.Trash.RestoreFromTrash;

public class RestoreFromTrashCommandValidator : AbstractValidator<RestoreFromTrashCommand>
{
    public RestoreFromTrashCommandValidator()
    {
        RuleFor(x => x.CampaignId).NotEmpty();
        RuleFor(x => x.DeletionId).NotEmpty();
    }
}
