using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;

namespace Application.Commands.User.Session.SetRestChoices;

// 5e (08-stage5-contract): what the owner or the GM picks for a character's rest choices, by the feature (SourceId)
// and the choice's Key; a decision with neither OptionId nor Value drops its pending pick.
public class SetRestChoicesCommand : UserRequest<SessionData>
{
    public Guid SessionId { get; set; }
    public Guid CharacterId { get; set; }
    public List<RestChoiceDecisionData> Decisions { get; set; } = [];
}

// known-forms: EntityId — a form added; with Replaces — the known one it takes the place of (a long rest).
public record RestChoiceDecisionData(Guid SourceId, Guid Key, Guid? OptionId = null, int? Value = null, Guid? EntityId = null,
    Guid? Replaces = null);
