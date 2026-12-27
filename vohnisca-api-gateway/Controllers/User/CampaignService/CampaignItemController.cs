using System.Text.Json;
using Application.Commands.User.Campaign.Card.SaveCardItem;
using Application.Commands.User.Campaign.Item.SendItem;
using Application.Queries.User.Campaign.Card.GetCardItem;
using Microsoft.AspNetCore.Mvc;
using vohnisca_api_gateway.Controllers.User.WorkshopService;

namespace vohnisca_api_gateway.Controllers.User.CampaignService;

// The way of an item between the campaign and its characters, and what is known of it. Who may do what the campaign service decides.
[Route("campaign-item-cards/{id:guid}")]
public class CampaignItemController : BaseController
{
    public record TakeBackBody(int? Quantity);
    public record RequestBody(Guid CharacterId, int Quantity = 1, string? Note = null);
    public record OpenBody(List<Guid> ItemIds, List<Guid>? UserIds);
    public record LootBody(JsonElement? Target, JsonElement? Coins, JsonElement? Items, string? Title);
    public record UnidentifiedBody(string? Name, string? Description);
    public record CurseBody(string? Text);

    // A field that must be there to be cleared.
    private static readonly JsonElement None = JsonSerializer.SerializeToElement<object?>(null);

    private Task<IActionResult> Send(string method, string? answer, Guid? own, params (string Name, object? Value)[] parameters)
        => HandleResponse(new SendItemCommand
        {
            Method = method, Answer = answer, OwnCharacter = own,
            Parameters = parameters.Where(p => p.Value is not null).ToDictionary(p => p.Name, p => p.Value!),
        });

    private Task<IActionResult> Card(string method, Guid id, params (string Name, object? Value)[] parameters)
        => Send(method, "card", null, [("cardId", id), .. parameters]);

    // From a character back to the campaign: a part of a stack, or all of it.
    [HttpPost("take-back")]
    public Task<IActionResult> TakeBack(Guid id, TakeBackBody body) => Card("TakeBackItem", id, ("quantity", body.Quantity));

    // A player asks for the item of a card for a character of their own.
    [HttpPost("requests")]
    public Task<IActionResult> Ask(Guid id, RequestBody body)
        => Send("RequestItem", "itemRequest", body.CharacterId, ("cardId", id), ("characterId", body.CharacterId), ("quantity", body.Quantity), ("note", body.Note));

    // What a player sees of the item until it is identified.
    [HttpPut("unidentified")]
    public Task<IActionResult> Disguise(Guid id, UnidentifiedBody body) => Card("SetItemUnidentified", id, ("unidentified", new { name = body.Name, description = body.Description }));

    [HttpDelete("unidentified")]
    public Task<IActionResult> Undisguise(Guid id) => Card("SetItemUnidentified", id, ("unidentified", None));

    [HttpPost("identify")]
    public Task<IActionResult> Identify(Guid id) => Card("IdentifyItem", id);

    [HttpPost("/item-instances/{instanceId:guid}/identify")]
    public Task<IActionResult> IdentifyInstance(Guid instanceId) => Send("IdentifyItem", "card", null, ("instanceId", instanceId));

    [HttpPut("curse")]
    public Task<IActionResult> Curse(Guid id, CurseBody body) => Card("SetItemCurse", id, ("curse", new { text = body.Text }));

    [HttpDelete("curse")]
    public Task<IActionResult> Uncurse(Guid id) => Card("SetItemCurse", id, ("curse", None));

    [HttpPost("curse/reveal")]
    public Task<IActionResult> RevealCurse(Guid id) => Card("RevealItemCurse", id);

    // Container or stash: what lies in it unseen by the players, and opening it with all, some or none of that.
    [HttpGet("/campaign-cards/{id:guid}/hidden-contents")]
    public Task<IActionResult> HiddenContents(Guid id) => Send("ListHiddenContents", "cards", null, ("cardId", id));

    [HttpPost("/campaign-cards/{id:guid}/open")]
    public Task<IActionResult> Open(Guid id, OpenBody body) => Card("OpenContainer", id, ("itemIds", body.ItemIds), ("userIds", body.UserIds));

    [HttpPost("/campaigns/{campaignId:guid}/loot")]
    public Task<IActionResult> PlaceLoot(Guid campaignId, LootBody body)
        => Send("PlaceLoot", null, null, ("campaignId", campaignId), ("target", body.Target), ("coins", body.Coins), ("items", body.Items), ("title", body.Title));

    [HttpGet("/campaigns/{campaignId:guid}/item-requests")]
    public Task<IActionResult> Requests(Guid campaignId, [FromQuery] string? status) => Send("ListItemRequests", "itemRequests", null, ("campaignId", campaignId), ("status", status));

    [HttpPost("/item-requests/{requestId:guid}/cancel")]
    public Task<IActionResult> Cancel(Guid requestId) => Send("CancelItemRequest", "itemRequest", null, ("requestId", requestId));

    // The item of a card, edited from the card: saving somebody else's makes a copy of one's own.
    [HttpGet("/campaign-cards/{id:guid}/item")]
    public Task<IActionResult> GetItem(Guid id) => HandleResponse(new GetCardItemQuery { CardId = id });

    // Multipart, as the workshop's own item form: "payload" { itemId, scope, expectedRevision, item: { the form } } and "file".
    [HttpPut("/campaign-cards/{id:guid}/item")]
    public async Task<IActionResult> SaveItem(Guid id, [FromForm] string payload, [FromForm] IFormFile? file)
    {
        if (WorkshopPayload.Read<SaveCardItemCommand>(payload) is not { Item: not null } command) return BadRequest();
        command.CardId = id;
        (command.Item.Image, command.Item.ImageContentType, command.Item.LibraryImageUrl) = await PictureAsync(file, "item");
        return await HandleResponse(command);
    }
}
