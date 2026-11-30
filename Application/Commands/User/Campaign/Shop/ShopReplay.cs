using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;

namespace Application.Commands.User.Campaign.Shop;

public static class ShopReplay
{
    public static async Task<ApiResponse<ShopPurchaseData>?> Find(ICampaignRpcClient campaigns, Guid shopId,
        string command, Dictionary<string, object?> input, string? key, string token)
    {
        if (string.IsNullOrWhiteSpace(key)) return null;
        var result = await campaigns.FindShopRequest(shopId, command, input, key, token);
        if (!result.IsSuccess)
            return ApiResponse<ShopPurchaseData>.Failure(result.Error ?? "Could not check the original shop request", result.StatusCode);
        return result.Data?.ShopPurchase is { } original ? ApiResponse<ShopPurchaseData>.Success(original) : null;
    }
}
