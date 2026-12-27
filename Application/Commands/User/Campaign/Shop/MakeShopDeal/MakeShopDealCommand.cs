using System.Text.Json;
using Application.Core.ApiResponse;
using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Campaign.Shop.MakeShopDeal;

// A basket: what is bought, what is sold and what services are asked for, as one deal.
public class MakeShopDealCommand : UserRequest<JsonElement?>
{
    public Guid CardId { get; set; }
    public Guid? CharacterId { get; set; }
    public Guid? StashId { get; set; }
    public List<DealLine> Lines { get; set; } = [];

    public record DealLine(Guid? GoodId = null, Guid? ServiceId = null, SoldItem? SellItem = null, int Quantity = 1, int? ExpectedUnitPrice = null);
    public record SoldItem(Guid ItemRefId, Guid? InstanceId = null);
}

public class MakeShopDealCommandHandler(ICampaignRpcClient campaign, ICharacterRpcClient characters) : IRequestHandler<MakeShopDealCommand, ApiResponse<JsonElement?>>
{
    public async Task<ApiResponse<JsonElement?>> Handle(MakeShopDealCommand request, CancellationToken ct)
    {
        SheetItemRow[] bag = [];
        if (request.CharacterId is { } id)
        {
            var own = await ShopCharacterGuard.Own(characters, id, request.Token);
            if (!own.IsSuccess || own.Data is null) return ApiResponse<JsonElement?>.From(own, Errors.ServiceUnavailable.Saying("Character unavailable"));
            bag = own.Data.Items;
        }
        var parameters = new Dictionary<string, object>
        {
            ["cardId"] = request.CardId,
            // A thing that cannot be sold is told of with its line: it holds neither the rest nor a repeat of a deal that has sold it.
            ["lines"] = request.Lines.Select(line => new
            {
                goodId = line.GoodId, serviceId = line.ServiceId, quantity = line.Quantity, expectedUnitPrice = line.ExpectedUnitPrice,
                sellItem = line.SellItem is not { } sold ? null : new { itemRefId = sold.ItemRefId, instanceId = sold.InstanceId, isUnavailable = !bag.Any(row => row.IsSold(sold)) },
            }).ToList(),
        };
        if (request.CharacterId is { } character) parameters["characterId"] = character;
        if (request.StashId is { } stash) parameters["stashId"] = stash;
        if (request.IdempotencyKey is { } key) parameters["idempotencyKey"] = key;
        return (await campaign.Item("MakeShopDeal", parameters, request.Token)).ToApiResponse(said => (JsonElement?)said.GetProperty("deal"), "Error making a deal");
    }
}

internal static class SoldItems
{
    public static bool IsSold(this SheetItemRow row, MakeShopDealCommand.SoldItem sold) => row.IsForSale() && row.ItemId == sold.ItemRefId && row.InstanceId == sold.InstanceId;

    public static bool IsForSale(this SheetItemRow row) => row is { Unresolved: false, IsEquipped: false };
}
