using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;

namespace Application.Commands.User.Session.LightDecor;

// A character lights a torch, a hearth, candles within 5 ft of it, or puts it out.
public class LightDecorCommand : UserRequest<SessionData>
{
    public Guid SessionId { get; set; }
    public Guid CharacterId { get; set; }
    public Guid DecorId { get; set; }
    public bool Lit { get; set; }
}
