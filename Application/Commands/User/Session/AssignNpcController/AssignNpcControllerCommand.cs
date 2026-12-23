using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;

namespace Application.Commands.User.Session.AssignNpcController;

// Step 12 (1b): the GM gives an NPC to a character in the session to command (null: takes it back).
public class AssignNpcControllerCommand : UserRequest<SessionSceneData>
{
    public Guid SessionId { get; set; }
    public Guid TokenId { get; set; }
    public Guid? CharacterId { get; set; }
}
