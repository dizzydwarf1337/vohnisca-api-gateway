using System.Text.Json;
using System.Text.Json.Nodes;

namespace Tests;

// The way of an item: what the campaign service is asked, and an item of a card saved in two services.
public class CampaignItemTests
{
    private const string Card = "70a2ccc2-1013-4d2c-8b69-2782f0ade337", Item = "11111111-1111-4111-8111-111111111111",
        Copy = "22222222-2222-4222-8222-222222222222", Owner = "33333333-3333-4333-8333-333333333333", Key = "44444444-4444-4444-8444-444444444444";

    private static string Quoted(string? text) => JsonSerializer.Serialize(text);

    private static string CardOf(string? item, string more = "") => $$"""
        {"card":{"id":"{{Card}}","campaignId":"{{Owner}}","kind":"item","refId":{{Quoted(item)}},"refDeleted":false,"title":"Клинок",
         "isPublic":false,"order":1,"authorId":"{{Owner}}","createdAt":"2026-12-27T10:00:00Z","updatedAt":"2026-12-27T10:00:00Z"{{more}}} }
        """;

    private static string View(string id, bool mine, int revision, string? key = null) => $$"""
        {"Id":"{{id}}","Name":"Клинок","Description":"","Source":"","Weight":3,"ValueInCopper":100,"Rarity":"Common","Owner":null,"Visibility":"Private","ImagePath":null,
         "GrantedSpells":[],"AbilityScoreBonuses":{},"ArmorClassBonus":0,"IsMine":{{(mine ? "true" : "false")}},"CatalogKey":{{Quoted(key)}},"Revision":{{revision}}}
        """;

    private static async Task<GatewayHost> Host(string? item, int cards, bool mine, bool applied = false, string? author = null)
    {
        var host = await GatewayHost.Start();
        host.Answer("GetItemCardSource", $$"""{"source":{"campaignId":"{{Owner}}","itemId":{{Quoted(item)}},"ownerId":{{Quoted(author)}},"revision":4,"cards":{{cards}},"applied":{{(applied ? "true" : "false")}}} }""");
        host.Answer("GetCampaignCard", CardOf(item));
        host.Answers["GetItemById"] = _ => Task.FromResult($$"""{"IsSuccess":true,"Data":{{(
            (string?)host.Given("GetItemById")!["id"] == Copy || (string?)host.Given("GetItemById")!["Id"] == Copy ? View(Copy, true, 9) : View(Item, mine, 4, mine ? null : "item.blade"))}},"Error":null,"StatusCode":200}""");
        host.AnswerData("UpdateItem", $$"""{"Id":"{{Item}}","Revision":5}""");
        host.AnswerData("CreateItem", $$"""{"Id":"{{Copy}}","Revision":9}""");
        host.AnswerData("DeleteItem", "true");
        host.Answer("LinkItemCardSource", CardOf(Copy));
        return host;
    }

    private static async Task<(int Status, JsonElement Body)> Save(GatewayHost host, string? scope = null, string? item = Item)
    {
        using var form = new MultipartFormDataContent
        {
            { new StringContent(JsonSerializer.Serialize(new { itemId = item, scope, expectedRevision = 4, item = new { name = "Клинок", itemType = "gear" } })), "payload" },
        };
        using var answer = await host.Client.PutAsync($"/campaign-cards/{Card}/item", form);
        return ((int)answer.StatusCode, JsonDocument.Parse(await answer.Content.ReadAsStringAsync()).RootElement);
    }

    private static int Times(GatewayHost host, string method) => host.Asked.Count(a => a.Method == method);

    [Fact]
    public async Task One_s_own_item_is_changed_in_place_and_several_cards_ask_which()
    {
        await using var host = await Host(Item, 3, mine: true);
        var (status, body) = await Save(host);
        Assert.Equal((409, "card.item-shared"), (status, body.GetProperty("errorCode").GetString()));
        Assert.Equal(200, (await Save(host, "all")).Status);
        Assert.Equal((1, 0), (Times(host, "UpdateItem"), Times(host, "CreateItem")));

        var (_, own) = await Save(host, "this");
        Assert.Equal((true, Copy), (own.GetProperty("value").GetProperty("copied").GetBoolean(), own.GetProperty("value").GetProperty("itemId").GetString()));
    }

    [Fact]
    public async Task Somebody_else_s_item_becomes_a_copy_of_it_the_card_moves_to()
    {
        await using var host = await Host(Item, 1, mine: false);
        Assert.Equal(200, (await Save(host)).Status);
        Assert.Contains(Item, host.Given("CreateItem")!.ToJsonString());
        var link = host.Given("LinkItemCardSource")!;
        Assert.Equal((Item, Copy, 9), ((string?)link["fromItemId"], (string?)link["itemId"], (int)link["revision"]!));
        Assert.Equal(0, Times(host, "DeleteItem"));
    }

    // One its author has hidden since can't be named as what the copy is of: by its author's id it is still known to be taken, and never to
    // be published.
    [Theory]
    [InlineData(Owner, true)]
    [InlineData(Key, false)]
    [InlineData(null, false)]
    public async Task An_item_made_anew_of_another_author_s_says_so(string? author, bool taken)
    {
        await using var host = await Host(Item, 1, mine: false, author: author);
        host.UserId = Key;
        var copied = host.Answers["GetItemById"];
        host.Answers["GetItemById"] = ct => Times(host, "CreateItem") > 0 ? copied(ct)
            : Task.FromResult("""{"IsSuccess":false,"Data":null,"Error":"Item not found","StatusCode":404,"ErrorCode":"item.not-found"}""");
        Assert.Equal(200, (await Save(host)).Status);
        var made = host.Given("CreateItem")!;
        Assert.Null((string?)made["fromItemId"]);
        Assert.Equal(taken, (bool)made["isTaken"]!);
    }

    [Fact]
    public async Task A_copy_no_card_took_is_deleted()
    {
        await using var host = await Host(Item, 1, mine: false);
        host.Refused["LinkItemCardSource"] = """{"code":-32009,"message":"Held","data":{"code":"item.held-as-it-was"}}""";
        Assert.Equal(409, (await Save(host)).Status);
        Assert.Equal(1, Times(host, "DeleteItem"));
    }

    [Fact]
    public async Task A_save_sent_again_after_its_answer_was_lost_makes_no_second_copy()
    {
        await using var host = await Host(Copy, 1, mine: true, applied: true);
        Assert.Equal(200, (await Save(host)).Status);
        Assert.Equal((0, 0), (Times(host, "CreateItem"), Times(host, "UpdateItem")));

        await using var changed = await Host(Copy, 1, mine: true);
        Assert.Equal(409, (await Save(changed)).Status);
    }

    [Fact]
    public async Task What_the_masters_are_told_of_an_unidentified_item_reaches_them()
    {
        await using var host = await GatewayHost.Start();
        host.Answer("GetCampaignCard", CardOf(Item, ""","isUnidentified":true,"unidentified":{"name":"Ржавый клинок","description":null},"real":{"title":"Клинок"}"""));
        var card = await host.Get($"/campaign-cards/{Card}");
        Assert.True(card.GetProperty("isUnidentified").GetBoolean());
        Assert.Equal("Ржавый клинок", card.GetProperty("unidentified").GetProperty("name").GetString());

        host.Answer("GetCampaignCard", CardOf(null, ""","isUnidentified":true"""));
        card = await host.Get($"/campaign-cards/{Card}");
        Assert.Equal(JsonValueKind.Null, card.GetProperty("real").ValueKind);
    }

    public static TheoryData<string, string, string, string?> Calls => new()
    {
        { "give", "GiveItem", """{"targets":[{"characterId":"33333333-3333-4333-8333-333333333333","quantity":2}]}""", """{"targets":[{"characterId":"33333333-3333-4333-8333-333333333333","quantity":2}]}""" },
        { "take-back", "TakeBackItem", """{"quantity":2}""", """{"quantity":2}""" },
        { "take-back", "TakeBackItem", "{}", "{}" },
        { "identify", "IdentifyItem", "{}", "{}" },
        { "curse/reveal", "RevealItemCurse", "{}", "{}" },
    };

    [Theory]
    [MemberData(nameof(Calls))]
    public async Task The_service_is_asked_with_what_the_client_sent(string path, string method, string body, string? expected)
    {
        await using var host = await GatewayHost.Start();
        host.Answer(method, CardOf(Item));
        var (status, text, answer) = await host.Send(HttpMethod.Post, $"/campaign-item-cards/{Card}/{path}", JsonNode.Parse(body), Key);
        Assert.True(status == 200, text);
        Assert.Equal(Card, answer.GetProperty("value").GetProperty("id").GetString());
        var asked = host.Given(method)!.DeepClone().AsObject();
        Assert.Equal((Card, Key), ((string?)asked["cardId"], (string?)asked["idempotencyKey"]));
        asked.Remove("cardId");
        asked.Remove("idempotencyKey");
        Assert.True(JsonNode.DeepEquals(JsonNode.Parse(expected!), asked), asked.ToJsonString());
    }

    [Fact]
    public async Task A_request_for_an_item_is_made_only_for_a_character_of_one_s_own()
    {
        await using var host = await GatewayHost.Start();
        host.Refused["GetCharacterById"] = """{"code":-32004,"message":"Character not found"}""";
        var (status, _, _) = await host.Send(HttpMethod.Post, $"/campaign-item-cards/{Card}/requests", new { characterId = Owner, quantity = 1 }, Key);
        Assert.InRange(status, 400, 499);
        Assert.Equal(0, Times(host, "RequestItem"));
    }

    [Fact]
    public async Task What_is_cleared_is_sent_as_null()
    {
        await using var host = await GatewayHost.Start();
        host.Answer("SetItemUnidentified", CardOf(Item));
        Assert.Equal(200, (await host.Send(HttpMethod.Delete, $"/campaign-item-cards/{Card}/unidentified")).Status);
        Assert.True(host.Given("SetItemUnidentified")!.TryGetPropertyValue("unidentified", out var sent) && sent is null);
    }
}
