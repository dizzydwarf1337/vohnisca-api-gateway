using System.Text.Json.Serialization;
using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;

namespace Application.Commands.User.Campaign.Stash.SubmitDeposit;

public class SubmitDepositCommand : UserRequest<StashDepositData>
{
    [JsonIgnore] public Guid StashId { get; set; }
    public Guid CharacterId { get; set; }
    public Guid ItemRefId { get; set; }
    public Guid? InstanceId { get; set; }
    public int Quantity { get; set; } = 1;
}
