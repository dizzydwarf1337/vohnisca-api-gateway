using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;

namespace Application.Commands.User.Session.SetHeroicOnFailure;

// Heroic Inspiration is offered on failed rolls only, or on any (the GM's).
public class SetHeroicOnFailureCommand : UserRequest<SessionData>
{
    public Guid SessionId { get; set; }
    public bool On { get; set; }
}
