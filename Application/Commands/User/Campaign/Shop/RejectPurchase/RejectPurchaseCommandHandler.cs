using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using Application.Core.Responses;
using MediatR;

namespace Application.Commands.User.Campaign.Shop.RejectPurchase;

public class RejectPurchaseCommandHandler(ICampaignRpcClient campaigns) : IRequestHandler<RejectPurchaseCommand, ApiResponse<ShopPurchaseData>>
{
    public async Task<ApiResponse<ShopPurchaseData>> Handle(RejectPurchaseCommand request, CancellationToken cancellationToken)
    {
        var result = await campaigns.RejectPurchase(request.PurchaseId, request.Reason, request.Token);
        return result.ToApiResponse(x => x.ShopPurchase, "Shop operation failed");
    }
}

