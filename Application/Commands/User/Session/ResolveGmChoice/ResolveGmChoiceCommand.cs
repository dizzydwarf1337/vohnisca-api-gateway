using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;

namespace Application.Commands.User.Session.ResolveGmChoice;

// Step 12 (1a): the GM's answer to a cast's choice — the bestiary template it gets, or none to decline (the slot stays spent).
public class ResolveGmChoiceCommand : UserRequest<SessionData>
{
    public Guid SessionId { get; set; }
    public Guid ChoiceId { get; set; }
    public Guid? TemplateId { get; set; }
}
