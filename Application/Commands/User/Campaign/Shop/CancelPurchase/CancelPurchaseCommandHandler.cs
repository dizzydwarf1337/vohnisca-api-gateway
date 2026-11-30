using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using Application.Core.Responses;
using MediatR;

namespace Application.Commands.User.Campaign.Shop.CancelPurchase;

public class CancelPurchaseCommandHandler(ICampaignRpcClient campaigns) : IRequestHandler<CancelPurchaseCommand, ApiResponse<ShopPurchaseData>>
{
    public async Task<ApiResponse<ShopPurchaseData>> Handle(CancelPurchaseCommand request, CancellationToken cancellationToken)
    {
        var result = await campaigns.CancelPurchase(request.PurchaseId, request.Token);
        return result.ToApiResponse(x => x.ShopPurchase, "Shop operation failed");
    }
}

