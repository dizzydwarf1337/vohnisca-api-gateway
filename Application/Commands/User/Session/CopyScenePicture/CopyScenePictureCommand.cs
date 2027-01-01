using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;

namespace Application.Commands.User.Session.CopyScenePicture;

// The GM lays the same picture once more, a square aside: the last of the scene's pictures.
public class CopyScenePictureCommand : UserRequest<SessionSceneData>
{
    public Guid SessionId { get; set; }
    public Guid PictureId { get; set; }
}
