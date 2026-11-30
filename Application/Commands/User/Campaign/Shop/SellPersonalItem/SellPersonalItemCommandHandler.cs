using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Campaign.Shop.SellPersonalItem;

public class SellPersonalItemCommandHandler(ICampaignRpcClient campaigns, ICharacterRpcClient characters)
    : IRequestHandler<SellPersonalItemCommand, ApiResponse<ShopPurchaseData>>
{
    public async Task<ApiResponse<ShopPurchaseData>> Handle(SellPersonalItemCommand request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.IdempotencyKey))
            return ApiResponse<ShopPurchaseData>.Failure("Idempotency-Key is required", 400);
        var replay = await ShopReplay.Find(campaigns, request.CardId, "personal-sale", new()
        {
            ["characterId"] = request.CharacterId, ["itemRefId"] = request.ItemRefId,
            ["instanceId"] = request.InstanceId, ["quantity"] = request.Quantity, ["personal"] = true,
        }, request.IdempotencyKey, request.Token);
        if (replay is not null) return replay;
        var own = await ShopCharacterGuard.Own(characters, request.CharacterId, request.Token);
        if (!own.IsSuccess || own.Data is null)
            return ApiResponse<ShopPurchaseData>.Failure(own.Error ?? "Character unavailable", own.StatusCode);
        var shop = await campaigns.GetCampaignCard(request.CardId, request.Token);
        if (!shop.IsSuccess || shop.Data is null || own.Data.Campaign?.CampaignId?.ToString() != shop.Data.Card.CampaignId)
            return ApiResponse<ShopPurchaseData>.Failure("The character must belong to this campaign", 403);
        var item = own.Data.Items.FirstOrDefault(i => request.InstanceId is { } instance
            ? i.InstanceId == instance : i.InstanceId is null && i.ItemId == request.ItemRefId);
        if (item is null || item.ItemId != request.ItemRefId || item.Unresolved || item.IsEquipped)
            return ApiResponse<ShopPurchaseData>.Failure("Choose a resolved, unequipped inventory item", 400);
        var result = await campaigns.SellPersonalItem(request.CardId, request.CharacterId, request.ItemRefId,
            request.InstanceId, request.Quantity, request.IdempotencyKey, request.Token);
        return result.ToApiResponse(x => x.ShopPurchase, "Personal sale failed");
    }
}

