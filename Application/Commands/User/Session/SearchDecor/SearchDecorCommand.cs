using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;

namespace Application.Commands.User.Session.SearchDecor;

// A character looks for what lies in a decoration within 5 ft of it.
public class SearchDecorCommand : UserRequest<CombatResultData>
{
    public Guid SessionId { get; set; }
    public Guid CharacterId { get; set; }
    public Guid DecorId { get; set; }
}
