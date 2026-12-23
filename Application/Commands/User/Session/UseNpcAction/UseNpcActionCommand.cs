using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;

namespace Application.Commands.User.Session.UseNpcAction;

// Stage 8: the GM uses an action of a token's stat block (an NPC's, a summoned creature's) at tokens on the map.
public class UseNpcActionCommand : UserRequest<CombatResultData>
{
    public Guid SessionId { get; set; }
    public Guid TokenId { get; set; }
    public Guid ActionId { get; set; }
    public List<Guid> TargetTokenIds { get; set; } = [];
    public List<CastDecisionData>? Decisions { get; set; }
    public double? AimCol { get; set; }
    public double? AimRow { get; set; }
    public List<Guid>? SparedTokenIds { get; set; }
    public string Mode { get; set; } = "normal";
}
