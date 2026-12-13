using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Campaign.Shop.BuyFromShop;

public class BuyFromShopCommandHandler : IRequestHandler<BuyFromShopCommand, ApiResponse<ShopPurchaseData>>
{
    private readonly ICampaignRpcClient _campaignRpcClient;
    private readonly ICharacterRpcClient _characters;

    public BuyFromShopCommandHandler(ICampaignRpcClient campaignRpcClient, ICharacterRpcClient characters)
    {
        _campaignRpcClient = campaignRpcClient;
        _characters = characters;
    }

    public async Task<ApiResponse<ShopPurchaseData>> Handle(BuyFromShopCommand request, CancellationToken cancellationToken)
    {
        var input = new Dictionary<string, object?> { ["goodId"] = request.GoodId, ["quantity"] = request.Quantity };
        if (request.CharacterId is { } selectedCharacter) input["characterId"] = selectedCharacter;
        if (request.StashId is { } stash) input["stashId"] = stash;
        var replay = await ShopReplay.Find(_campaignRpcClient, request.CardId, "purchase", input, request.IdempotencyKey, request.Token);
        if (replay is not null) return replay;
        if (request.CharacterId.HasValue == request.StashId.HasValue)
            return ApiResponse<ShopPurchaseData>.Failure("Choose one character or stash", 400);
        if (request.CharacterId is { } characterId)
        {
            var own = await ShopCharacterGuard.Own(_characters, characterId, request.Token);
            if (!own.IsSuccess || own.Data is null)
                return ApiResponse<ShopPurchaseData>.Failure(own.Error ?? "Character unavailable", own.StatusCode);
            var shop = await _campaignRpcClient.GetCampaignCard(request.CardId, request.Token);
            if (!shop.IsSuccess || shop.Data is null)
                return ApiResponse<ShopPurchaseData>.Failure(shop.Error ?? "Shop unavailable", shop.StatusCode);
            if (!own.Data.IsMemberOf(shop.Data.Card.CampaignId))
                return ApiResponse<ShopPurchaseData>.Failure("The character must belong to this campaign", 403);
        }
        var result = await _campaignRpcClient.BuyFromShop(
            request.CardId, request.GoodId, request.Quantity, request.CharacterId, request.Token, request.StashId, request.IdempotencyKey);
        return result.ToApiResponse(x => x.ShopPurchase, "Error buying from shop");
    }
}