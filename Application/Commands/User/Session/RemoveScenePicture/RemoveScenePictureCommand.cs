using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;

namespace Application.Commands.User.Session.RemoveScenePicture;

// The GM takes a picture off the table.
public class RemoveScenePictureCommand : UserRequest<SessionSceneData>
{
    public Guid SessionId { get; set; }
    public Guid PictureId { get; set; }
}
