using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;

namespace Application.Commands.User.Session.DismissEntity;

// Stage 6 (09-stage6-contract): its summoner (or the GM) lets a token something made go.
public class DismissEntityCommand : UserRequest<SessionData>
{
    public Guid SessionId { get; set; }
    public Guid TokenId { get; set; }
}
