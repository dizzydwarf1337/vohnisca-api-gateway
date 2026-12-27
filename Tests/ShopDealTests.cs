using System.Text.Json.Nodes;

namespace Tests;

// Baskets, haggling and stash coins: what of a request is the client's word and what the gateway finds out itself.
public class ShopDealTests
{
    private const string Shop = "70a2ccc2-1013-4d2c-8b69-2782f0ade337", Hero = "11111111-1111-4111-8111-111111111111", Worn = "22222222-2222-4222-8222-222222222222",
        Rope = "33333333-3333-4333-8333-333333333333", Good = "44444444-4444-4444-8444-444444444444", Key = "55555555-5555-4555-8555-555555555555";

    private static async Task<GatewayHost> Host(string access = "owner")
    {
        var host = await GatewayHost.Start();
        host.AnswerData("GetCharacterById", $$"""
            {"id":"{{Hero}}","access":"{{access}}","reservedCopper":70,"items":[{"itemId":"{{Rope}}","quantity":3},{"itemId":"{{Worn}}","quantity":1,"isEquipped":true}]}
            """);
        host.Answer("MakeShopDeal", """{"deal":{"id":"d","status":"processing"}}""");
        host.Answer("QuoteBag", """{"bag":{"items":[]}}""");
        host.Answer("HaggleShop", """{"haggle":{"success":true}}""");
        host.AnswerData("GetHaggleBonus", """{"bonus":7,"proficient":true}""");
        return host;
    }

    [Fact]
    public async Task A_basket_goes_whole_and_what_cannot_be_sold_is_marked()
    {
        await using var host = await Host();
        var (status, text, body) = await host.Send(HttpMethod.Post, $"/campaign-shop-cards/{Shop}/deals", new
        {
            characterId = Hero,
            lines = new object[]
            {
                new { goodId = Good, quantity = 2, expectedUnitPrice = 90 },
                new { sellItem = new { itemRefId = Rope, isUnavailable = true } },
                new { sellItem = new { itemRefId = Worn, isUnavailable = false } },
            },
        }, Key);
        Assert.True(status == 200, text);
        Assert.Equal("d", body.GetProperty("value").GetProperty("id").GetString());
        var asked = host.Given("MakeShopDeal")!;
        Assert.Equal((Shop, Hero, Key), ((string?)asked["cardId"], (string?)asked["characterId"], (string?)asked["idempotencyKey"]));
        var lines = asked["lines"]!.AsArray();
        Assert.Equal((Good, 2, 90), ((string?)lines[0]!["goodId"], (int)lines[0]!["quantity"]!, (int)lines[0]!["expectedUnitPrice"]!));
        // The client's word about its own bag is not taken.
        Assert.Equal((false, true), ((bool)lines[1]!["sellItem"]!["isUnavailable"]!, (bool)lines[2]!["sellItem"]!["isUnavailable"]!));
    }

    [Fact]
    public async Task Nobody_deals_quotes_or_moves_coins_with_somebody_else_s_hero()
    {
        await using var host = await Host("viewer");
        var line = new object[] { new { goodId = Good } };
        Assert.Equal(403, (await host.Send(HttpMethod.Post, $"/campaign-shop-cards/{Shop}/deals", new { characterId = Hero, lines = line }, Key)).Status);
        Assert.Equal(403, (await host.Send(HttpMethod.Get, $"/campaign-shop-cards/{Shop}/bag-quote?characterId={Hero}")).Status);
        Assert.Equal(403, (await host.Send(HttpMethod.Post, $"/stashes/{Shop}/coin-deposits", new { characterId = Hero, coins = new { gp = 1 } }, Key)).Status);
        Assert.DoesNotContain(host.Asked, a => a.Method is "MakeShopDeal" or "QuoteBag" or "DepositStashCoins");
    }

    [Fact]
    public async Task The_haggling_bonus_is_the_sheet_s_whatever_the_client_sends()
    {
        await using var host = await Host();
        Assert.Equal(200, (await host.Send(HttpMethod.Post, $"/campaign-shop-cards/{Shop}/haggle", new { characterId = Hero, bonus = 40 })).Status);
        Assert.Equal(7, (int)host.Given("HaggleShop")!["bonus"]!);

        host.Refused["GetHaggleBonus"] = """{"code":-32004,"message":"Character not found"}""";
        host.Asked.Clear();
        Assert.InRange((await host.Send(HttpMethod.Post, $"/campaign-shop-cards/{Shop}/haggle", new { characterId = Hero })).Status, 400, 499);
        Assert.DoesNotContain(host.Asked, a => a.Method == "HaggleShop");
    }

    [Fact]
    public async Task The_bag_is_quoted_from_the_sheet()
    {
        await using var host = await Host();
        await host.Get($"/campaign-shop-cards/{Shop}/bag-quote?characterId={Hero}");
        var items = host.Given("QuoteBag")!["items"]!.AsArray();
        Assert.Equal([(Rope, 3, false), (Worn, 1, true)], items.Select(i => ((string)i!["itemRefId"]!, (int)i["quantity"]!, (bool)i["isUnavailable"]!)));
    }

    [Fact]
    public async Task Coins_kept_aside_are_told_of_on_the_sheet()
    {
        await using var host = await Host();
        Assert.Equal(70, (await host.Get($"/characters/{Hero}")).GetProperty("reservedCopper").GetInt32());
    }

    // A null that clears must reach the service; a field not sent must not.
    [Fact]
    public async Task What_clears_a_setting_is_sent_as_null()
    {
        await using var host = await Host();
        host.Answer("SetShopCash", """{"card":{}}""");
        host.Answer("SetActiveHero", """{"activeCharacterId":null}""");
        host.Answer("SaveShopService", """{"service":{}}""");
        await host.Send(HttpMethod.Put, $"/campaign-shop-cards/{Shop}/cash", new { cash = (int?)null });
        await host.Send(HttpMethod.Put, $"/campaigns/{Shop}/active-hero", new { characterId = (string?)null });
        await host.Send(HttpMethod.Put, $"/campaign-shop-cards/{Shop}/services/{Good}", new { priceCoins = 5 });
        Assert.True(host.Given("SetShopCash")!.ContainsKey("cash"));
        Assert.True(host.Given("SetActiveHero")!.ContainsKey("characterId"));
        Assert.Equal(["cardId", "priceCoins", "serviceId"], host.Given("SaveShopService")!.Select(p => p.Key).Order());
    }

    [Fact]
    public async Task Decisions_reach_the_service_as_they_were_sent()
    {
        await using var host = await Host();
        host.Answer("DecideShopDeal", """{"deal":{},"refusals":[]}""");
        await host.Send(HttpMethod.Post, $"/shop-deals/{Shop}/decisions", new { decisions = new[] { new { lineId = Good, approve = true, unitPrice = 5 } } });
        Assert.True(JsonNode.DeepEquals(JsonNode.Parse($$"""[{"lineId":"{{Good}}","approve":true,"unitPrice":5}]"""), host.Given("DecideShopDeal")!["decisions"]));
    }

    [Fact]
    public async Task Ready_shops_are_asked_for_without_empty_filters()
    {
        await using var host = await Host();
        host.AnswerData("ListReadyShops", """{"Items":[],"Total":0}""");
        await host.Get("/workshop/ready-shops?kind=inn&settlement=&locale=ru");
        Assert.True(JsonNode.DeepEquals(JsonNode.Parse("""{"kind":"inn","locale":"ru","page":1,"pageSize":20}"""), host.Given("ListReadyShops")), host.Given("ListReadyShops")!.ToJsonString());
    }
}
