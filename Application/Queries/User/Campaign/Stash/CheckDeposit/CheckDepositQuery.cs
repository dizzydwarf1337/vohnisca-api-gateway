using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;
using System.Text.Json.Serialization;

namespace Application.Queries.User.Campaign.Stash.CheckDeposit;

public class CheckDepositQuery : UserRequest<StashDepositData?>
{
    [JsonIgnore] public Guid StashId { get; set; }
    public Guid CharacterId { get; set; }
    public Guid ItemRefId { get; set; }
    public Guid? InstanceId { get; set; }
    public int Quantity { get; set; }
}
