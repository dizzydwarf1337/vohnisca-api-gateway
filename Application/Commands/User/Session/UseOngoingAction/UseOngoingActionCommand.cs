using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;

namespace Application.Commands.User.Session.UseOngoingAction;

// An action an effect the character holds gives it (Hunter's Mark: move the mark), by the effect's cast.
public class UseOngoingActionCommand : UserRequest<CombatResultData>
{
    public Guid SessionId { get; set; }
    public Guid CharacterId { get; set; }
    public Guid CastId { get; set; }
    public Guid ActionId { get; set; }
    public List<Guid> TargetTokenIds { get; set; } = [];
    // Step 12 (Q4): where an action with an area lands (OngoingActionData.Area), in cells.
    public double? AimCol { get; set; }
    public double? AimRow { get; set; }
    // retransform (Animal Shapes): its answers to the spell's choices it asks anew (OngoingActionData.ReAsks).
    public List<CastDecisionData>? Decisions { get; set; }
}
