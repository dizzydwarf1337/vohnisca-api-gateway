using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;

namespace Application.Commands.User.Session.TouchMarker;

// bead-touch (Delayed Blast Fireball): a character within 5 feet touches a marker that asks a save of whoever touches it;
// AimCol/AimRow: where it throws it on a success (none: it lets it be).
public class TouchMarkerCommand : UserRequest<SessionData>
{
    public Guid SessionId { get; set; }
    public Guid CharacterId { get; set; }
    public Guid MarkerTokenId { get; set; }
    public double? AimCol { get; set; }
    public double? AimRow { get; set; }
}
