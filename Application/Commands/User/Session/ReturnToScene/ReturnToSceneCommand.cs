using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;

namespace Application.Commands.User.Session.ReturnToScene;

// A scene the GM made at the table and left since is set again as it was left.
public class ReturnToSceneCommand : UserRequest<SessionSceneData>
{
    public Guid SessionId { get; set; }
    public Guid SceneId { get; set; }
}
