using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Queries.User.Campaign.Stash.ListDeposits;

public class ListDepositsQueryHandler(ICampaignRpcClient campaigns)
    : IRequestHandler<ListDepositsQuery, ApiResponse<List<StashDepositData>>>
{
    public async Task<ApiResponse<List<StashDepositData>>> Handle(ListDepositsQuery request, CancellationToken ct)
    {
        var result = await campaigns.ListStashDeposits(request.StashId, request.Token);
        return result.ToApiResponse(x => x.StashDeposits, "Could not load deposits");
    }
}
