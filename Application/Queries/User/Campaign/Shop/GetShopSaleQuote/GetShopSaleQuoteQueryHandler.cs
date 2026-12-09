using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using Application.Commands.User.Campaign.Shop;
using MediatR;

namespace Application.Queries.User.Campaign.Shop.GetShopSaleQuote;

public class GetShopSaleQuoteQueryHandler(ICampaignRpcClient campaigns, ICharacterRpcClient characters)
    : IRequestHandler<GetShopSaleQuoteQuery, ApiResponse<ShopSaleQuoteData>>
{
    public async Task<ApiResponse<ShopSaleQuoteData>> Handle(GetShopSaleQuoteQuery request, CancellationToken ct)
    {
        var own = await ShopCharacterGuard.Own(characters, request.CharacterId, request.Token);
        if (!own.IsSuccess || own.Data is null)
            return ApiResponse<ShopSaleQuoteData>.Failure(own.Error ?? "Character unavailable", own.StatusCode);
        var shop = await campaigns.GetCampaignCard(request.CardId, request.Token);
        if (!shop.IsSuccess || shop.Data is null || own.Data.Campaign?.CampaignId?.ToString() != shop.Data.Card.CampaignId)
            return ApiResponse<ShopSaleQuoteData>.Failure("The character must belong to this campaign", 403);
        var item = own.Data.Items.FirstOrDefault(i => request.InstanceId is { } instance
            ? i.InstanceId == instance : i.InstanceId is null && i.ItemId == request.ItemRefId);
        if (item is null || item.ItemId != request.ItemRefId || item.Unresolved || item.IsEquipped)
            return ApiResponse<ShopSaleQuoteData>.Failure("Choose a resolved, unequipped inventory item", 400);
        var result = await campaigns.GetShopSaleQuote(request.CardId, request.ItemRefId, request.Token);
        return result.ToApiResponse(x => x.SaleQuote, "Sale quote unavailable");
    }
}
