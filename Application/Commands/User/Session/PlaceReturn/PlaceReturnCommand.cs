using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;

namespace Application.Commands.User.Session.PlaceReturn;

// Step 12 (SetPlane): a token back from another plane put on a square of its return offer, no movement spent.
public class PlaceReturnCommand : UserRequest<SessionSceneData>
{
    public Guid SessionId { get; set; }
    public Guid TokenId { get; set; }
    public int Col { get; set; }
    public int Row { get; set; }
}
