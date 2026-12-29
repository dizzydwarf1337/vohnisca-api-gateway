using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;

namespace Application.Commands.User.Session.SetPortions;

// How much of its own food and water a hero takes each day: full, half or none (its player's or the GM's).
public class SetPortionsCommand : UserRequest<SessionData>
{
    public Guid SessionId { get; set; }
    public Guid CharacterId { get; set; }
    public string Food { get; set; } = string.Empty;
    public string Water { get; set; } = string.Empty;
}
