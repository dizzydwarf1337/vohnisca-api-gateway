using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;

namespace Application.Commands.User.Session.SetSceneFreePlacement;

// The GM's setting: tokens placed and moved by the GM anywhere (a taken cell, a wall), for the whole scene.
public class SetSceneFreePlacementCommand : UserRequest<SessionSceneData>
{
    public Guid SessionId { get; set; }
    public bool FreePlacement { get; set; }
}
