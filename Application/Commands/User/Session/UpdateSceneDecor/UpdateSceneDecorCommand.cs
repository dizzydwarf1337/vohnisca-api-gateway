using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;

namespace Application.Commands.User.Session.UpdateSceneDecor;

// The GM moves, resizes, turns, lights, puts out, hides, writes of or sets a check on what decks out the map (null: as it is).
public class UpdateSceneDecorCommand : UserRequest<SessionSceneData>
{
    public Guid SessionId { get; set; }
    public Guid DecorId { get; set; }
    public int? Col { get; set; }
    public int? Row { get; set; }
    public int? Size { get; set; }
    public int? Rotation { get; set; }
    public bool? Lit { get; set; }
    public bool? Hidden { get; set; }
    // What whoever examines it reads; empty: the look's own words.
    public string? Text { get; set; }
    // What searching it takes, whole; RemoveCheck: nothing any more.
    public DecorCheckData? Check { get; set; }
    public bool RemoveCheck { get; set; }
}
