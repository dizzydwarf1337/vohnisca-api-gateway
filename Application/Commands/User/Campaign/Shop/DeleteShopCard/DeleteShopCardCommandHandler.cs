using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using Application.Core.Responses;
using MediatR;

namespace Application.Commands.User.Campaign.Shop.DeleteShopCard;

public class DeleteShopCardCommandHandler(ICampaignRpcClient campaigns) : IRequestHandler<DeleteShopCardCommand, ApiResponse<Unit>>
{
    public async Task<ApiResponse<Unit>> Handle(DeleteShopCardCommand request, CancellationToken cancellationToken)
    {
        var result = await campaigns.DeleteShopCard(request.CardId, request.Token);
        return result.ToApiResponse(_ => Unit.Value, "Shop operation failed");
    }
}

