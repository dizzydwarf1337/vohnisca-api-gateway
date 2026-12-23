using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;

namespace Application.Commands.User.Session.AttackOdds;

// Stage 7: what an attack would roll with against each candidate, counted by the server for one aim. What it attacks
// with: one of AttackId (a weapon option or an NPC's attack), SpellId, FeatureId, CapabilityId, or Custom (the GM's).
// Mode: the roller's own choice, "normal" | "advantage" | "disadvantage".
public class AttackOddsCommand : UserRequest<List<TargetOddsData>>
{
    public Guid SessionId { get; set; }
    public Guid AttackerTokenId { get; set; }
    public string? AttackId { get; set; }
    public Guid? SpellId { get; set; }
    public Guid? FeatureId { get; set; }
    public Guid? CapabilityId { get; set; }
    public OddsCustomData? Custom { get; set; }
    public List<Guid> TargetTokenIds { get; set; } = [];
    public string Mode { get; set; } = "normal";
}
