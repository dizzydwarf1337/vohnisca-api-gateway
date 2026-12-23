using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;

namespace Application.Commands.User.Session.UseRemedy;

// Stage 7 (11-stages-7-9-contract): a token does one of its remedies (stand up, break free), paying its cost.
public class UseRemedyCommand : UserRequest<SessionData>
{
    public Guid SessionId { get; set; }
    public Guid TokenId { get; set; }
    public string RemedyId { get; set; } = "";
}
