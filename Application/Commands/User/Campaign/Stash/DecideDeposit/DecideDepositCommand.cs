using System.Text.Json.Serialization;
using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;

namespace Application.Commands.User.Campaign.Stash.DecideDeposit;

public class DecideDepositCommand : UserRequest<StashDepositData>
{
    [JsonIgnore] public Guid DepositId { get; set; }
    [JsonIgnore] public bool Approve { get; set; }
    // Why it is refused, for the player who asked.
    public string? Reason { get; set; }
}
