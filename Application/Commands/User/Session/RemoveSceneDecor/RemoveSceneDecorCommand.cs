using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;

namespace Application.Commands.User.Session.RemoveSceneDecor;

// The GM takes it off the map.
public class RemoveSceneDecorCommand : UserRequest<SessionSceneData>
{
    public Guid SessionId { get; set; }
    public Guid DecorId { get; set; }
}
