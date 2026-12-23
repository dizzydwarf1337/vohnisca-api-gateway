using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;

namespace Application.Commands.User.Session.PreviewAim;

// Whom an area aimed at a point would take (08-stage5-contract, aim-preview): one of SpellId and FeatureId.
public class PreviewAimCommand : UserRequest<AimPreviewData>
{
    public Guid SessionId { get; set; }
    public Guid CharacterId { get; set; }
    public Guid? SpellId { get; set; }
    public Guid? FeatureId { get; set; }
    public List<CastDecisionData>? Decisions { get; set; }
    public double AimCol { get; set; }
    public double AimRow { get; set; }
    // The slot it would be cast with: an area that grows with it is previewed at that size (null: the spell's level).
    public int? SlotLevel { get; set; }
}
