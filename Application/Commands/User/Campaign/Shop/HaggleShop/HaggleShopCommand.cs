using System.Text.Json;
using Application.Core.ApiResponse;
using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Campaign.Shop.HaggleShop;

// The hero talks the keeper down. The bonus is the sheet's, asked for here: a client has no field to send one in.
public class HaggleShopCommand : UserRequest<JsonElement?>
{
    public Guid CardId { get; set; }
    public Guid CharacterId { get; set; }
}

public class HaggleShopCommandHandler(ICampaignRpcClient campaign, ICharacterRpcClient characters) : IRequestHandler<HaggleShopCommand, ApiResponse<JsonElement?>>
{
    public async Task<ApiResponse<JsonElement?>> Handle(HaggleShopCommand request, CancellationToken ct)
    {
        var bonus = await characters.GetHaggleBonus(request.CharacterId, request.Token);
        if (!bonus.IsSuccess || bonus.Data is null) return ApiResponse<JsonElement?>.From(bonus, Errors.CharacterNotFound, 404);
        return (await campaign.Item("HaggleShop", new() { ["cardId"] = request.CardId, ["characterId"] = request.CharacterId, ["bonus"] = bonus.Data.Bonus }, request.Token))
            .ToApiResponse(said => (JsonElement?)said.GetProperty("haggle"), "Error haggling");
    }
}
