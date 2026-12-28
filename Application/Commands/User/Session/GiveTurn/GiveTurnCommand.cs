using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;

namespace Application.Commands.User.Session.GiveTurn;

// The GM ends the turn going on and gives the next one to this combatant.
public class GiveTurnCommand : UserRequest<SessionEncounterData>
{
    public Guid SessionId { get; set; }
    // The turn going on, as the client saw it (EndTurnCommand.TurnId): it ends.
    public Guid TurnId { get; set; }
    public Guid TokenId { get; set; }
}
