using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;

namespace Application.Commands.User.Campaign.Shop;

internal static class ShopCharacterGuard
{
    public static async Task<RpcResult<CharacterSheetData>> Own(ICharacterRpcClient characters, Guid id, string token)
    {
        var result = await characters.GetCharacterById(id, token);
        if (!result.IsSuccess || result.Data is null) return result;
        return string.Equals(result.Data.Access, "owner", StringComparison.OrdinalIgnoreCase)
            ? result : RpcResult<CharacterSheetData>.Failure(Errors.CharacterNotYours, 403);
    }
}
