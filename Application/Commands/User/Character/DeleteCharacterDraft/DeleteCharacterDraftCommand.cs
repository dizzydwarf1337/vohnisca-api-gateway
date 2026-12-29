using Application.Core.Mediatr.Requests.UserRequest;

namespace Application.Commands.User.Character.DeleteCharacterDraft;

public class DeleteCharacterDraftCommand : UserRequest<bool>
{
    public Guid DraftId { get; set; }
}
