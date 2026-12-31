using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;

namespace Application.Commands.User.Session.AddScenePicture;

// The GM lays a picture on the table: its place and size in squares, as decimals; it may lie beyond the map's edge.
public class AddScenePictureCommand : UserRequest<SessionSceneData>
{
    public Guid SessionId { get; set; }
    public double X { get; set; }
    public double Y { get; set; }
    public double Width { get; set; }
    public double Height { get; set; }
    public bool Hidden { get; set; }
    public byte[]? Image { get; set; }
    public string? ImageContentType { get; set; }
    public string? LibraryImageUrl { get; set; }
}
