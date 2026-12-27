using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;

namespace Application.Commands.User.Campaign.Stash.RejectItemTake;

public class RejectItemTakeCommand : UserRequest<ItemRequestData>
{
    [System.Text.Json.Serialization.JsonIgnore]
    public Guid RequestId { get; set; }
    public string? Reason { get; set; }
}