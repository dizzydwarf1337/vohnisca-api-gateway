using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;

namespace Application.Commands.User.Session.SetManySlotsATurn;

// Several spell slots may be spent in one turn, or one (the GM's).
public class SetManySlotsATurnCommand : UserRequest<SessionData>
{
    public Guid SessionId { get; set; }
    public bool On { get; set; }
}
