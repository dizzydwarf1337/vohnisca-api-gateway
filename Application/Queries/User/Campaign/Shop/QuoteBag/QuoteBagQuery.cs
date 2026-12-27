using System.Text.Json;
using Application.Commands.User.Campaign.Shop;
using Application.Commands.User.Campaign.Shop.MakeShopDeal;
using Application.Core.ApiResponse;
using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Queries.User.Campaign.Shop.QuoteBag;

// What this shop gives for each thing the hero carries. The bag is the sheet's, never the client's.
public class QuoteBagQuery : UserRequest<JsonElement?>
{
    public Guid CardId { get; set; }
    public Guid CharacterId { get; set; }
}

public class QuoteBagQueryHandler(ICampaignRpcClient campaign, ICharacterRpcClient characters) : IRequestHandler<QuoteBagQuery, ApiResponse<JsonElement?>>
{
    public async Task<ApiResponse<JsonElement?>> Handle(QuoteBagQuery request, CancellationToken ct)
    {
        var own = await ShopCharacterGuard.Own(characters, request.CharacterId, request.Token);
        if (!own.IsSuccess || own.Data is null) return ApiResponse<JsonElement?>.From(own, Errors.ServiceUnavailable.Saying("Character unavailable"));
        return (await campaign.Item("QuoteBag", new()
        {
            ["cardId"] = request.CardId, ["characterId"] = request.CharacterId,
            ["items"] = own.Data.Items.Where(row => row.Quantity > 0)
                .Select(row => new { itemRefId = row.ItemId, instanceId = row.InstanceId, quantity = row.Quantity, isUnavailable = !row.IsForSale() }).ToList(),
        }, request.Token)).ToApiResponse(said => (JsonElement?)said.GetProperty("bag"), "Error quoting the bag");
    }
}
