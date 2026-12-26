using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Campaign.Shop.SellToShop;

public class SellToShopCommandHandler : IRequestHandler<SellToShopCommand, ApiResponse<ShopPurchaseData>>
{
    private readonly ICampaignRpcClient _campaignRpcClient;
    private readonly ICharacterRpcClient _characters;

    public SellToShopCommandHandler(ICampaignRpcClient campaignRpcClient, ICharacterRpcClient characters)
    {
        _campaignRpcClient = campaignRpcClient;
        _characters = characters;
    }

    public async Task<ApiResponse<ShopPurchaseData>> Handle(SellToShopCommand request, CancellationToken cancellationToken)
    {
        var input = new Dictionary<string, object?> { ["itemCardId"] = request.ItemCardId };
        if (request.StashId is { } stash) input["stashId"] = stash;
        var replay = await ShopReplay.Find(_campaignRpcClient, request.CardId, "sale", input, request.IdempotencyKey, request.Token);
        if (replay is not null) return replay;
        if (request.StashId is null)
        {
            var card = await _campaignRpcClient.GetCampaignCard(request.ItemCardId, request.Token);
            if (!card.IsSuccess || card.Data?.Card.Meta is not { } meta || !meta.TryGetProperty("holderId", out var holder) || !Guid.TryParse(holder.GetString(), out var characterId))
                return ApiResponse<ShopPurchaseData>.Failure(Errors.HeldItemUnavailable.Over(card.Error), 403);
            var own = await ShopCharacterGuard.Own(_characters, characterId, request.Token);
            if (!own.IsSuccess || own.Data is null)
                return ApiResponse<ShopPurchaseData>.From(own, Errors.ServiceUnavailable.Saying("Character unavailable"));
        }
        var result = await _campaignRpcClient.SellToShop(request.CardId, request.ItemCardId, request.Token, request.StashId, request.IdempotencyKey);
        return result.ToApiResponse(x => x.ShopPurchase, "Error selling to shop");
    }
}