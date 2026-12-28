using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;

namespace Application.Queries.User.Character.GetRestSwaps;

public class GetRestSwapsQuery : UserRequest<List<RestSwapRow>>
{
    public Guid CharacterId { get; set; }
    public bool LongRest { get; set; }
    public Guid? CampaignId { get; set; }
}
