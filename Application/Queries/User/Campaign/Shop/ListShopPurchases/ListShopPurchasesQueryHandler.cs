using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using Application.Core.Responses;
using MediatR;

namespace Application.Queries.User.Campaign.Shop.ListShopPurchases;

public class ListShopPurchasesQueryHandler(ICampaignRpcClient campaigns) : IRequestHandler<ListShopPurchasesQuery, ApiResponse<PaginationResponse<ShopPurchaseData>>>
{
    public async Task<ApiResponse<PaginationResponse<ShopPurchaseData>>> Handle(ListShopPurchasesQuery request, CancellationToken cancellationToken)
    {
        var result = await campaigns.ListShopPurchases(request.CampaignId, request.Page, request.PageSize, request.Status, request.Token);
        return result.ToApiResponse(x => x, "Shop operation failed");
    }
}

