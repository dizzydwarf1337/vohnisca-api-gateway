using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;

namespace Application.Commands.User.Session.SetPlayersDraw;

// Players may draw on the table, or the GM's side alone (the GM's).
public class SetPlayersDrawCommand : UserRequest<SessionData>
{
    public Guid SessionId { get; set; }
    public bool On { get; set; }
}
