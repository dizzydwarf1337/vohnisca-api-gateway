using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;

namespace Application.Commands.User.Session.UseFeature;

// A character uses a feature with an activation (its Automation) at tokens on the map.
public class UseFeatureCommand : UserRequest<CombatResultData>
{
    public Guid SessionId { get; set; }
    public Guid CharacterId { get; set; }
    public Guid FeatureId { get; set; }
    public List<Guid> TargetTokenIds { get; set; } = [];
    public List<CastDecisionData>? Decisions { get; set; }
    // Where a cone, a line or a sphere goes (an emanation needs none), and whom an area leaves alone.
    public double? AimCol { get; set; }
    public double? AimRow { get; set; }
    public List<Guid>? SparedTokenIds { get; set; }
    // Of the spell it casts (Divine Intervention, Contact Patron), as CastInputCommand's.
    public string? DamageType { get; set; }
    public string? Choice { get; set; }
    public string Mode { get; set; } = "normal";
    public double? CompanionCol { get; set; }
    public double? CompanionRow { get; set; }
}
