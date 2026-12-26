using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Queries.User.Campaign.Stash.GetTransfer;

public class GetTransferQueryHandler(ICampaignRpcClient campaigns) : IRequestHandler<GetTransferQuery, ApiResponse<StashDepositData>>
{
    public async Task<ApiResponse<StashDepositData>> Handle(GetTransferQuery request, CancellationToken ct)
    {
        if (request.ReceiptId == Guid.Empty) return ApiResponse<StashDepositData>.Failure(Errors.Required.Saying("A movement id is required"), 400);
        var result = await campaigns.GetStashTransfer(request.ReceiptId, request.Token);
        return result.ToApiResponse(x => x.StashDeposit!, "Could not check the movement");
    }
}
