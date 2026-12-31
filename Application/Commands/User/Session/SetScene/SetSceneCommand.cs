using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;

namespace Application.Commands.User.Session.SetScene;

// The GM sets the scene: background, grid size and whether the fog is on.
public class SetSceneCommand : UserRequest<SessionSceneData>
{
    public Guid SessionId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Cols { get; set; }
    public int Rows { get; set; }
    public bool Fog { get; set; }
    // The background; none sent: the current scene's stays with KeepImage, else the new one has none.
    public byte[]? Image { get; set; }
    public string? ImageContentType { get; set; }
    public string? LibraryImageUrl { get; set; }
    public bool KeepImage { get; set; }
    // The campaign's scene (its card) without a map it is made from: left before, it is set as it was left, unless Fresh.
    public Guid? CardId { get; set; }
    public bool Fresh { get; set; }
}
