using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;

namespace Application.Commands.User.Session.UpdateScenePicture;

// The GM moves, resizes, turns, hides or locks a picture on the table (null: as it is). Front: over the others, or under them.
public class UpdateScenePictureCommand : UserRequest<SessionSceneData>
{
    public Guid SessionId { get; set; }
    public Guid PictureId { get; set; }
    public double? X { get; set; }
    public double? Y { get; set; }
    public double? Width { get; set; }
    public double? Height { get; set; }
    public bool? Hidden { get; set; }
    public double? Rotation { get; set; }
    public bool? Locked { get; set; }
    public bool? Front { get; set; }
}
