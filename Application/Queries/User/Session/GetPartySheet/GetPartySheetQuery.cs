using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;

namespace Application.Queries.User.Session.GetPartySheet;

// A party member's sheet, to look at (whoever plays in the session).
public class GetPartySheetQuery : UserRequest<SessionCharacterData>
{
    public Guid SessionId { get; set; }
    public Guid CharacterId { get; set; }
}
