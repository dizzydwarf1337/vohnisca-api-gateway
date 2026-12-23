using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;

namespace Application.Commands.User.Session.GiveCondition;

// F-06, 1.17: the GM gives a creature a condition by hand, named by its definition (ConditionInfoData.Id); SourceTokenId
// only for one that needs a source.
public class GiveConditionCommand : UserRequest<CombatResultData>
{
    public Guid SessionId { get; set; }
    public Guid TokenId { get; set; }
    public Guid ConditionId { get; set; }
    public Guid? SourceTokenId { get; set; }
}
