using System.Text.Json.Serialization;
using Application.Core.Mediatr.Requests.UserRequest;

namespace Application.Commands.User.Character.SaveCharacterDraft;

public class SaveCharacterDraftCommand : UserRequest<bool>
{
    [JsonIgnore] public Guid DraftId { get; set; }
    // The creator's own text; the client that writes it reads it.
    public string Data { get; set; } = string.Empty;
}
