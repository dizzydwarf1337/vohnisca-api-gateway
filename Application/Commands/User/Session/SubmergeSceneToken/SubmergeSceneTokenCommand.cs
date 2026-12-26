using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;

namespace Application.Commands.User.Session.SubmergeSceneToken;

// A creature in deep water goes under it (Under) or comes up to the surface.
public class SubmergeSceneTokenCommand : UserRequest<SessionSceneData>
{
    public Guid SessionId { get; set; }
    public Guid TokenId { get; set; }
    public bool Under { get; set; }
}
