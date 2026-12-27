using System.Text.Json;
using Application.Commands.User.Campaign.Item.SendItem;
using Application.Commands.User.Campaign.Item.TransferToHero;
using Application.Commands.User.Campaign.Shop.HaggleShop;
using Application.Commands.User.Campaign.Shop.MakeShopDeal;
using Application.Queries.User.Campaign.Shop.QuoteBag;
using Microsoft.AspNetCore.Mvc;

namespace vohnisca_api_gateway.Controllers.User.CampaignService;

// Deals, the master's shelf, haggling and services of a shop, the heroes' coins in a stash, and what waits for a decision. Who may do
// what the campaign service decides; here only what it cannot see is looked after: whose the hero is and what is on their sheet.
[Route("campaign-shop-cards/{id:guid}")]
public class CampaignTradeController : CampaignPassController
{
    public record DecideBody(JsonElement Decisions);
    public record CancelBody(List<Guid>? LineIds = null);
    public record GoodsBody(JsonElement Goods);
    public record RestockBody(List<Guid>? GoodIds = null);
    public record CashBody(int? Cash);
    public record ServiceBody(string? Name, JsonElement? Description, int? PriceCoins, int? Order, JsonElement? Effect);
    public record HeroBody(Guid CharacterId);
    public record CopyBody(Guid CampaignId, Guid? ChapterId = null);
    public record ReadyShopBody(string Key, Guid? ChapterId = null);
    public record CoinsBody(Guid CharacterId, JsonElement Coins, string? Note = null);
    public record SplitBody(JsonElement Shares, JsonElement? Coins = null);
    public record DecideCoinsBody(bool Approve, string? Reason = null);
    public record MemberBody(Guid? UserId);
    public record WantBody(Guid CharacterId, bool IsWanted);
    public record AutoAdmitBody(bool AutoAdmit);
    public record ActiveHeroBody(Guid? CharacterId);



    // ---- deals ----

    [HttpPost("deals")]
    public Task<IActionResult> MakeDeal(Guid id, MakeShopDealCommand command)
    {
        command.CardId = id;
        return HandleResponse(command);
    }

    [HttpGet("/shop-deals/{dealId:guid}")]
    public Task<IActionResult> GetDeal(Guid dealId) => Send("GetShopDeal", "deal", null, ("dealId", dealId));

    [HttpGet("/campaigns/{campaignId:guid}/shop-deals")]
    public Task<IActionResult> ListDeals(Guid campaignId, [FromQuery] Guid? shopId, [FromQuery] bool? isOpen, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        => Send("ListShopDeals", null, null, ("campaignId", campaignId), ("shopId", shopId), ("isOpen", isOpen), ("page", page), ("pageSize", pageSize));

    [HttpPost("/shop-deals/{dealId:guid}/decisions")]
    public Task<IActionResult> DecideDeal(Guid dealId, DecideBody body) => Send("DecideShopDeal", null, null, ("dealId", dealId), ("decisions", body.Decisions));

    [HttpPost("/shop-deals/{dealId:guid}/cancel")]
    public Task<IActionResult> CancelDeal(Guid dealId, CancelBody body) => Send("CancelShopDeal", "deal", null, ("dealId", dealId), ("lineIds", body.LineIds));

    [HttpGet("bag-quote")]
    public Task<IActionResult> QuoteBag(Guid id, [FromQuery] Guid characterId) => HandleResponse(new QuoteBagQuery { CardId = id, CharacterId = characterId });

    // ---- the shelf ----

    [HttpPost("goods/batch")]
    public Task<IActionResult> AddGoods(Guid id, GoodsBody body) => Send("AddShopGoods", "results", null, ("cardId", id), ("goods", body.Goods));

    [HttpPost("restock")]
    public Task<IActionResult> Restock(Guid id, RestockBody body) => Send("RestockShop", "goods", null, ("cardId", id), ("goodIds", body.GoodIds));

    [HttpPut("cash")]
    public Task<IActionResult> SetCash(Guid id, CashBody body) => Send("SetShopCash", "card", null, ("cardId", id), ("cash", body.Cash is { } cash ? cash : None));

    [HttpGet("offers")]
    public Task<IActionResult> Offers(Guid id) => Send("ListShopOffers", "offers", null, ("cardId", id));

    [HttpDelete("/shop-goods/{goodId:guid}/offers/{userId:guid}")]
    public Task<IActionResult> RemoveOffer(Guid goodId, Guid userId) => Send("RemoveShopOffer", null, null, ("goodId", goodId), ("targetUserId", userId));

    [HttpGet("services")]
    public Task<IActionResult> Services(Guid id, [FromQuery] Guid? characterId) => Send("ListShopServices", "services", null, ("cardId", id), ("characterId", characterId));

    [HttpPost("services")]
    public Task<IActionResult> AddService(Guid id, ServiceBody body) => Service(id, null, body);

    [HttpPut("services/{serviceId:guid}")]
    public Task<IActionResult> UpdateService(Guid id, Guid serviceId, ServiceBody body) => Service(id, serviceId, body);

    private Task<IActionResult> Service(Guid id, Guid? serviceId, ServiceBody body)
        => Send("SaveShopService", "service", null, ("cardId", id), ("serviceId", serviceId), ("name", body.Name), ("description", body.Description),
            ("priceCoins", body.PriceCoins), ("order", body.Order), ("effect", body.Effect));

    [HttpDelete("services/{serviceId:guid}")]
    public Task<IActionResult> RemoveService(Guid id, Guid serviceId) => Send("RemoveShopService", null, null, ("cardId", id), ("serviceId", serviceId));

    [HttpPost("haggle")]
    public Task<IActionResult> Haggle(Guid id, HeroBody body) => HandleResponse(new HaggleShopCommand { CardId = id, CharacterId = body.CharacterId });

    [HttpGet("haggles")]
    public Task<IActionResult> Haggles(Guid id) => Send("ListShopHaggles", "haggles", null, ("cardId", id));

    [HttpDelete("haggles/{characterId:guid}")]
    public Task<IActionResult> ResetHaggle(Guid id, Guid characterId) => Send("ResetShopHaggle", null, null, ("cardId", id), ("characterId", characterId));

    [HttpPost("copy")]
    public Task<IActionResult> Copy(Guid id, CopyBody body) => Send("CopyShop", null, null, ("cardId", id), ("campaignId", body.CampaignId), ("chapterId", body.ChapterId));

    [HttpPost("/campaigns/{campaignId:guid}/ready-shops")]
    public Task<IActionResult> TakeReadyShop(Guid campaignId, ReadyShopBody body)
        => Send("TakeReadyShop", "card", null, ("campaignId", campaignId), ("key", body.Key), ("chapterId", body.ChapterId), ("locale", Locale));

    // ---- stashes ----

    [HttpPost("/stashes/{stashId:guid}/coin-deposits")]
    public Task<IActionResult> DepositCoins(Guid stashId, CoinsBody body)
        => Send("DepositStashCoins", "coinRequest", body.CharacterId, ("cardId", stashId), ("characterId", body.CharacterId), ("coins", body.Coins));

    [HttpPost("/stashes/{stashId:guid}/coin-requests")]
    public Task<IActionResult> RequestCoins(Guid stashId, CoinsBody body)
        => Send("RequestStashCoins", "coinRequest", body.CharacterId, ("cardId", stashId), ("characterId", body.CharacterId), ("coins", body.Coins), ("note", body.Note));

    [HttpGet("/stashes/{stashId:guid}/coin-requests")]
    public Task<IActionResult> CoinRequests(Guid stashId) => Send("ListStashCoinRequests", "coinRequests", null, ("cardId", stashId));

    [HttpPost("/stashes/{stashId:guid}/coin-split")]
    public Task<IActionResult> SplitCoins(Guid stashId, SplitBody body) => Send("SplitStashCoins", "coinRequests", null, ("cardId", stashId), ("shares", body.Shares), ("coins", body.Coins));

    [HttpPost("/stash-coin-requests/{requestId:guid}/decision")]
    public Task<IActionResult> DecideCoins(Guid requestId, DecideCoinsBody body)
        => Send("DecideStashCoins", "coinRequest", null, ("requestId", requestId), ("approve", body.Approve), ("reason", body.Reason));

    [HttpPost("/stash-coin-requests/{requestId:guid}/cancel")]
    public Task<IActionResult> CancelCoins(Guid requestId) => Send("CancelStashCoins", "coinRequest", null, ("requestId", requestId));

    [HttpPut("/stashes/{stashId:guid}/treasurer")]
    public Task<IActionResult> SetTreasurer(Guid stashId, MemberBody body) => Send("SetStashTreasurer", "stash", null, ("cardId", stashId), ("userId", body.UserId is { } user ? user : None));

    [HttpGet("/stashes/{stashId:guid}/wants")]
    public Task<IActionResult> Wants(Guid stashId) => Send("ListStashWants", "wants", null, ("cardId", stashId));

    [HttpPut("/campaign-item-cards/{cardId:guid}/want")]
    public Task<IActionResult> SetWant(Guid cardId, WantBody body)
        => Send("SetStashWant", null, body.CharacterId, ("cardId", cardId), ("characterId", body.CharacterId), ("isWanted", body.IsWanted));

    // ---- the campaign ----

    [HttpPost("/campaigns/{campaignId:guid}/hero-transfers")]
    public Task<IActionResult> TransferToHero(Guid campaignId, TransferToHeroCommand command)
    {
        command.CampaignId = campaignId;
        return HandleResponse(command);
    }

    [HttpGet("/campaigns/{campaignId:guid}/decisions")]
    public Task<IActionResult> Decisions(Guid campaignId) => Send("ListDecisions", "decisions", null, ("campaignId", campaignId));

    [HttpPut("/campaigns/{campaignId:guid}/auto-admit")]
    public Task<IActionResult> SetAutoAdmit(Guid campaignId, AutoAdmitBody body) => Send("SetAutoAdmit", "campaign", null, ("campaignId", campaignId), ("autoAdmit", body.AutoAdmit));

    [HttpGet("/campaigns/{campaignId:guid}/active-hero")]
    public Task<IActionResult> ActiveHero(Guid campaignId) => Send("GetActiveHero", null, null, ("campaignId", campaignId));

    [HttpPut("/campaigns/{campaignId:guid}/active-hero")]
    public Task<IActionResult> SetActiveHero(Guid campaignId, ActiveHeroBody body)
        => Send("SetActiveHero", null, body.CharacterId, ("campaignId", campaignId), ("characterId", body.CharacterId is { } hero ? hero : None));
}
