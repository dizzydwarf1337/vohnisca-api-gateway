using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;

namespace Application.Commands.User.Session.SettleDecor;

// The GM settles the check on a decoration: Outcome "success" | "failure" (played out without a roll) | "again" (another try).
public class SettleDecorCommand : UserRequest<CombatResultData>
{
    public Guid SessionId { get; set; }
    public Guid DecorId { get; set; }
    public string Outcome { get; set; } = string.Empty;
    // Who tried, or tries again; null: nobody, or everyone.
    public Guid? CharacterId { get; set; }
}
