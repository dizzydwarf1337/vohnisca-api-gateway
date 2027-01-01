using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;

namespace Application.Commands.User.Session.AddSceneDecor;

// The GM decks out the map: a column, a torch, a tree... by its look. Size: its longer side in squares (null: the look's own);
// Lit: null - what sheds light is.
public class AddSceneDecorCommand : UserRequest<SessionSceneData>
{
    public Guid SessionId { get; set; }
    public string Look { get; set; } = string.Empty;
    public int Col { get; set; }
    public int Row { get; set; }
    public int? Size { get; set; }
    public int Rotation { get; set; }
    public bool Hidden { get; set; }
    public bool? Lit { get; set; }
}
