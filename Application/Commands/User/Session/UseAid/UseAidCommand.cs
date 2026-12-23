using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;

namespace Application.Commands.User.Session.UseAid;

// Stage 7: a token does for another what the other's aid offers (rouse, free, stabilize), within its reach.
public class UseAidCommand : UserRequest<SessionData>
{
    public Guid SessionId { get; set; }
    public Guid ActorTokenId { get; set; }
    public string AidId { get; set; } = "";
    public Guid TargetTokenId { get; set; }
}
