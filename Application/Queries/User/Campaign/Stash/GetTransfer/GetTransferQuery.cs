using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;

namespace Application.Queries.User.Campaign.Stash.GetTransfer;

public class GetTransferQuery : UserRequest<StashDepositData>
{
    public Guid ReceiptId { get; set; }
}
