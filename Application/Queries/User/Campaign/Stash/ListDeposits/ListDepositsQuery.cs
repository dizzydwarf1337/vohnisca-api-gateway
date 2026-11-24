using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;

namespace Application.Queries.User.Campaign.Stash.ListDeposits;

public class ListDepositsQuery : UserRequest<List<StashDepositData>>
{
    public Guid StashId { get; set; }
}
