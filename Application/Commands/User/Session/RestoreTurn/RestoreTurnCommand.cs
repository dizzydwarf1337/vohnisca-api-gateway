using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;

namespace Application.Commands.User.Session.RestoreTurn;

// The GM gives a combatant back all it has spent of its turn.
public class RestoreTurnCommand : UserRequest<SessionEncounterData>
{
    public Guid SessionId { get; set; }
    public Guid TokenId { get; set; }
}
