using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;

namespace Application.Commands.User.Session.PreviewCast;

// Contract 15 (step 11, 4): the numbers a cast of the spell at that slot would have with the CastModifiers chosen; spends nothing.
public class PreviewCastCommand : UserRequest<CastNumbersData>
{
    public Guid SessionId { get; set; }
    public Guid CharacterId { get; set; }
    public Guid SpellId { get; set; }
    public int? SlotLevel { get; set; }
    public List<Guid>? CastModifiers { get; set; }
}
