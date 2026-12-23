using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;

namespace Application.Commands.User.Session.AnswerReaction;

// A reaction on offer, taken (OptionId: how) or let pass (no OptionId).
public class AnswerReactionCommand : UserRequest<CombatResultData>
{
    public Guid SessionId { get; set; }
    public Guid OfferId { get; set; }
    public string? OptionId { get; set; }
    public List<Guid>? TargetTokenIds { get; set; }
    public string? Mode { get; set; }
    public string? DamageType { get; set; }
    public string? Choice { get; set; }
    public List<CastDecisionData>? Decisions { get; set; }
    public double? AimCol { get; set; }
    public double? AimRow { get; set; }
    public double? CompanionCol { get; set; }
    public double? CompanionRow { get; set; }
    public List<Guid>? SparedTokenIds { get; set; }
}
