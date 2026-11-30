using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using Application.Core.Responses;
using MediatR;

namespace Application.Queries.User.Campaign.Shop.GetShopPurchase;

public class GetShopPurchaseQueryHandler(ICampaignRpcClient campaigns) : IRequestHandler<GetShopPurchaseQuery, ApiResponse<ShopPurchaseData>>
{
    public async Task<ApiResponse<ShopPurchaseData>> Handle(GetShopPurchaseQuery request, CancellationToken cancellationToken)
    {
        var result = await campaigns.GetShopPurchase(request.PurchaseId, request.Token);
        return result.ToApiResponse(x => x.ShopPurchase, "Shop operation failed");
    }
}

