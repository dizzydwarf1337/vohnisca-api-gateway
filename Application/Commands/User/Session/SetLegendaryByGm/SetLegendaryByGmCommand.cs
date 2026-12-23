using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;

namespace Application.Commands.User.Session.SetLegendaryByGm;

// The GM takes legendary actions at any time of the fight, or only right after another creature's turn.
public class SetLegendaryByGmCommand : UserRequest<SessionData>
{
    public Guid SessionId { get; set; }
    public bool LegendaryByGm { get; set; }
}
