using System.Text.Json;
using System.Text.Json.Nodes;

namespace Tests;

// The stat block of an NPC card, saved in two services: which creature is changed, and that no copy is left when a step fails.
public class CardStatBlockTests
{
    private const string Card = "70a2ccc2-1013-4d2c-8b69-2782f0ade337", Npc = "11111111-1111-4111-8111-111111111111",
        Copy = "22222222-2222-4222-8222-222222222222", Owner = "33333333-3333-4333-8333-333333333333";

    private static string Quoted(string? text) => JsonSerializer.Serialize(text);

    private static string CardOf(string? npc) => $$"""
        {"card":{"id":"{{Card}}","campaignId":"{{Owner}}","kind":"npc","refId":{{Quoted(npc)}},"refDeleted":false,"title":"Глеб",
         "isPublic":false,"order":1,"authorId":"{{Owner}}","createdAt":"2026-12-27T10:00:00Z","updatedAt":"2026-12-27T10:00:00Z"} }
        """;

    private static string View(string npc, bool mine, int revision, string? key = null, string missing = "[]") => $$"""
        {"NpcId":"{{npc}}","IsMine":{{(mine ? "true" : "false")}},"CatalogKey":{{Quoted(key)}},
         "StatBlock":{"Name":"Волк","MaxHitPoints":null,"ArmorClass":null},"Computed":{"Missing":{{missing}}},"Revision":{{revision}}}
        """;

    private static async Task<GatewayHost> Host(string? npc, int cards, bool applied = false, string? author = null)
    {
        var host = await GatewayHost.Start();
        host.Answer("GetNpcCardSource", $$"""
            {"source":{"cardId":"{{Card}}","campaignId":"{{Owner}}","title":"Глеб","isRenamed":true,"npcId":{{Quoted(npc)}},"ownerId":{{Quoted(author)}},"revision":4,"cards":{{cards}},
             "applied":{{(applied ? "true" : "false")}},"statBlock":{"name":"Волк"} } }
            """);
        host.Answer("GetCampaignCard", CardOf(npc));
        host.Answer("StoreNpcSource", "null");
        host.AnswerData("DeleteNpc", "true");
        return host;
    }

    private static Task<(int Status, string Text, JsonElement Body)> Save(GatewayHost host, string? npc = Npc, string? scope = null, int? revision = 4)
        => host.Send(HttpMethod.Put, $"/campaign-cards/{Card}/stat-block", new { npcId = npc, scope, expectedRevision = revision, statBlock = new { name = "Волк", armorClass = 14 } });

    private static int Times(GatewayHost host, string method) => host.Asked.Count(a => a.Method == method);

    [Fact]
    public async Task One_s_own_creature_of_one_card_is_changed_in_place()
    {
        await using var host = await Host(Npc, 1);
        host.AnswerData("GetNpcStatBlock", View(Npc, true, 4));
        host.AnswerData("SaveNpcStatBlock", View(Npc, true, 5));
        var (status, text, body) = await Save(host);
        Assert.True(status == 200, text);
        Assert.False(body.GetProperty("value").GetProperty("copied").GetBoolean());
        var saved = host.Given("SaveNpcStatBlock")!;
        Assert.Equal((Npc, 4, null), ((string?)saved["npcId"], (int)saved["expectedRevision"]!, (string?)saved["fromNpcId"]));
        Assert.Equal((Npc, 5), ((string?)host.Given("StoreNpcSource")!["npcId"], (int)host.Given("StoreNpcSource")!["revision"]!));
        Assert.Equal(0, Times(host, "LinkNpcCardSource"));
    }

    [Fact]
    public async Task One_of_several_cards_asks_which_to_change()
    {
        await using var host = await Host(Npc, 3);
        host.AnswerData("GetNpcStatBlock", View(Npc, true, 4));
        host.AnswerData("SaveNpcStatBlock", View(Npc, true, 5));
        var (status, _, body) = await Save(host);
        Assert.Equal((409, "card.source-shared", 3), (status, body.GetProperty("errorCode").GetString(), body.GetProperty("args").GetProperty("count").GetInt32()));
        Assert.Equal(0, Times(host, "SaveNpcStatBlock"));

        Assert.Equal(200, (await Save(host, scope: "all")).Status);
        Assert.Equal(Npc, (string?)host.Given("SaveNpcStatBlock")!["npcId"]);

        host.AnswerData("SaveNpcStatBlock", View(Copy, true, 1));
        host.Answer("LinkNpcCardSource", CardOf(Copy));
        var (only, _, copied) = await Save(host, scope: "this");
        Assert.Equal((200, true), (only, copied.GetProperty("value").GetProperty("copied").GetBoolean()));
        Assert.Equal(Npc, (string?)host.Given("SaveNpcStatBlock")!["fromNpcId"]);
    }

    [Fact]
    public async Task A_catalog_creature_becomes_a_copy_and_the_card_moves_to_it()
    {
        await using var host = await Host(Npc, 5);
        host.AnswerData("GetNpcStatBlock", View(Npc, false, 4, "npc.wolf"));
        host.AnswerData("SaveNpcStatBlock", View(Copy, true, 1));
        host.Answer("LinkNpcCardSource", CardOf(Copy));
        var (status, text, body) = await Save(host);
        Assert.True(status == 200, text);
        Assert.Equal((Copy, true), (body.GetProperty("value").GetProperty("npcId").GetString(), body.GetProperty("value").GetProperty("copied").GetBoolean()));
        var link = host.Given("LinkNpcCardSource")!;
        Assert.Equal((Npc, Copy, "Волк", 1), ((string?)link["fromNpcId"], (string?)link["npcId"], (string?)link["fromName"], (int)link["revision"]!));
        Assert.Equal(0, Times(host, "DeleteNpc"));
    }

    // The workshop asks the campaign about another master's creature itself: it is told the card.
    [Fact]
    public async Task The_workshop_is_told_the_card_a_creature_is_read_through()
    {
        await using var host = await Host(Npc, 1);
        host.AnswerData("GetNpcStatBlock", View(Npc, false, 4));
        host.AnswerData("SaveNpcStatBlock", View(Copy, true, 1));
        host.Answer("LinkNpcCardSource", CardOf(Copy));
        Assert.Equal(200, (await Save(host)).Status);
        Assert.Equal(Card, (string?)host.Given("GetNpcStatBlock")!["cardId"]);
        Assert.Equal((Card, Npc), ((string?)host.Given("SaveNpcStatBlock")!["cardId"], (string?)host.Given("SaveNpcStatBlock")!["fromNpcId"]));
    }

    // One it doesn't show: made anew out of what the campaign keeps.
    [Fact]
    public async Task A_creature_the_workshop_hides_is_made_anew()
    {
        await using var host = await Host(Npc, 1);
        host.Refused["GetNpcStatBlock"] = """{"code":400,"message":"NPC not found","data":{"errorCode":"npc.not-found"}}""";
        host.AnswerData("SaveNpcStatBlock", View(Copy, true, 1));
        host.Answer("LinkNpcCardSource", CardOf(Copy));
        Assert.Equal(200, (await Save(host)).Status);
        Assert.Null((string?)host.Given("SaveNpcStatBlock")!["fromNpcId"]);
        Assert.Null((string?)host.Given("SaveNpcStatBlock")!["npcId"]);

        host.AnswerData("PreviewNpcStatBlock", """{"StatBlock":{},"Computed":{"ProficiencyBonus":2},"FieldErrors":[]}""");
        var shown = await host.Get($"/campaign-cards/{Card}/stat-block");
        Assert.Equal((true, false, 4), (shown.GetProperty("simplified").GetBoolean(), shown.GetProperty("isMine").GetBoolean(), shown.GetProperty("revision").GetInt32()));
        Assert.Equal(2, shown.GetProperty("computed").GetProperty("proficiencyBonus").GetInt32());
    }

    // By its author's id alone is it still known to be taken, and never to be published.
    [Theory]
    [InlineData(Owner, true)]
    [InlineData(Copy, false)]
    [InlineData(null, false)]
    public async Task A_creature_made_anew_of_another_author_s_says_so(string? author, bool taken)
    {
        await using var host = await Host(Npc, 1, author: author);
        host.UserId = Copy;
        host.Refused["GetNpcStatBlock"] = """{"code":400,"message":"NPC not found","data":{"errorCode":"npc.not-found"}}""";
        host.AnswerData("SaveNpcStatBlock", View(Copy, true, 1));
        host.Answer("LinkNpcCardSource", CardOf(Copy));
        Assert.Equal(200, (await Save(host)).Status);
        Assert.Equal(taken, (bool)host.Given("SaveNpcStatBlock")!["isTaken"]!);
    }

    // The class an NPC was made of may be in no list any more: the form still calls it by its name.
    [Fact]
    public async Task The_classes_of_a_creature_come_with_its_stat_block()
    {
        await using var host = await Host(Npc, 1);
        host.AnswerData("GetNpcStatBlock", View(Npc, true, 4).Replace("\"Revision\"", $$""" "Classes":[{"Id":"{{Copy}}","Name":"Warden"}],"Revision" """));
        var shown = (await host.Get($"/campaign-cards/{Card}/stat-block")).GetProperty("classes")[0];
        Assert.Equal((Copy, "Warden"), (shown.GetProperty("id").GetString(), shown.GetProperty("name").GetString()));
    }

    // The picture of a monster belongs to its own copies: a creature made anew can't have it, and must still be saved.
    [Fact]
    public async Task A_picture_that_can_t_be_taken_is_left_out()
    {
        await using var host = await Host(Npc, 1);
        host.Refused["GetNpcStatBlock"] = """{"code":400,"message":"NPC not found","data":{"errorCode":"npc.not-found"}}""";
        var asked = 0;
        host.Answers["PreviewNpcStatBlock"] = _ => Task.FromResult("""{"IsSuccess":true,"Error":null,"StatusCode":200,"Data":""" + (asked++ == 0
            ? """{"StatBlock":null,"Computed":null,"FieldErrors":[{"Field":"imagePath","Code":"image.unavailable"}]}"""
            : """{"StatBlock":{},"Computed":{"ProficiencyBonus":2},"FieldErrors":[]}""") + "}");
        var shown = await host.Get($"/campaign-cards/{Card}/stat-block");
        Assert.Equal((2, JsonValueKind.Null, "Волк"), (asked, shown.GetProperty("statBlock").GetProperty("imagePath").ValueKind, shown.GetProperty("statBlock").GetProperty("name").GetString()));
        Assert.Equal(2, shown.GetProperty("computed").GetProperty("proficiencyBonus").GetInt32());
    }

    [Theory]
    [InlineData(-32009, "npc.changed", 409)]
    [InlineData(-32005, "card.not-found", 404)]
    public async Task A_refused_link_leaves_no_copy(int refused, string code, int status)
    {
        await using var host = await Host(Npc, 1);
        host.AnswerData("GetNpcStatBlock", View(Npc, false, 4));
        host.AnswerData("SaveNpcStatBlock", View(Copy, true, 1));
        host.Refused["LinkNpcCardSource"] = $$"""{"code":{{refused}},"message":"refused","data":{"errorCode":"{{code}}"} }""";
        var (answered, _, body) = await Save(host);
        Assert.Equal((status, code), (answered, body.GetProperty("errorCode").GetString()));
        Assert.Equal((1, 0), (Times(host, "LinkNpcCardSource"), Times(host, "AbandonNpcCopy")));
        Assert.Equal(Copy, (string?)host.Given("DeleteNpc")!["npcId"]);
    }

    [Theory]
    [InlineData(false, 1)]
    [InlineData(true, 0)]
    public async Task A_link_without_an_answer_is_settled_before_the_copy_goes(bool linked, int deleted)
    {
        await using var host = await Host(Npc, 1);
        host.AnswerData("GetNpcStatBlock", View(Npc, false, 4));
        host.AnswerData("SaveNpcStatBlock", View(Copy, true, 1));
        host.Refused["LinkNpcCardSource"] = """{"code":-32603,"message":"Internal error"}""";
        host.Answer("AbandonNpcCopy", $$"""{"linked":{{(linked ? "true" : "false")}}}""");
        Assert.Equal(linked ? 200 : 500, (await Save(host)).Status);
        Assert.Equal((2, 1, deleted), (Times(host, "LinkNpcCardSource"), Times(host, "AbandonNpcCopy"), Times(host, "DeleteNpc")));
    }

    // Whether the card took it isn't known: a creature too many is better than a card without one.
    [Fact]
    public async Task A_copy_nobody_can_ask_about_is_kept()
    {
        await using var host = await Host(Npc, 1);
        host.AnswerData("GetNpcStatBlock", View(Npc, false, 4));
        host.AnswerData("SaveNpcStatBlock", View(Copy, true, 1));
        foreach (var method in new[] { "LinkNpcCardSource", "AbandonNpcCopy" }) host.Refused[method] = """{"code":-32603,"message":"Internal error"}""";
        Assert.Equal(500, (await Save(host)).Status);
        Assert.Equal((3, 0), (Times(host, "AbandonNpcCopy"), Times(host, "DeleteNpc")));
    }

    [Fact]
    public async Task The_same_save_sent_again_makes_no_second_copy()
    {
        await using var host = await Host(Copy, 1, applied: true);
        host.AnswerData("GetNpcStatBlock", View(Copy, true, 1));
        var (status, _, body) = await Save(host);
        Assert.Equal((200, Copy), (status, body.GetProperty("value").GetProperty("npcId").GetString()));
        Assert.Equal(0, Times(host, "SaveNpcStatBlock"));

        await using var another = await Host(Copy, 1);
        Assert.Equal(409, (await Save(another)).Status);
    }

    [Fact]
    public async Task Two_at_once_leave_the_copy_of_the_first()
    {
        await using var host = await Host(Npc, 1);
        host.AnswerData("GetNpcStatBlock", View(Npc, false, 4));
        host.AnswerData("SaveNpcStatBlock", View(Copy, true, 1));
        host.Answer("LinkNpcCardSource", CardOf(Owner));
        Assert.Equal(200, (await Save(host)).Status);
        Assert.Equal(Copy, (string?)host.Given("DeleteNpc")!["npcId"]);
    }

    [Fact]
    public async Task Numbers_given_at_the_table_are_kept_only_in_one_s_own_stat_block()
    {
        foreach (var mine in new[] { true, false })
        {
            await using var host = await Host(Npc, 1);
            host.AnswerData("GetNpcStatBlock", View(Npc, mine, 4, missing: """["maxHitPoints"]"""));
            host.AnswerData("SaveNpcStatBlock", View(Npc, true, 5));
            host.AnswerData("PlaceWorkshopNpc", "{}");
            await host.Send(HttpMethod.Post, $"/sessions/{Card}/scene/workshop-npcs",
                new { cardId = Card, col = 1, row = 1, count = 3, fill = new { maxHitPoints = 9, armorClass = 12, save = true } });
            var placed = host.Given("PlaceWorkshopNpc")!;
            Assert.Equal((3, Card, 9), ((int)placed["count"]!, (string?)placed["cardId"], (int)placed["fill"]!["MaxHitPoints"]!));
            Assert.Equal(mine ? 1 : 0, Times(host, "SaveNpcStatBlock"));
            if (!mine) continue;
            var saved = host.Given("SaveNpcStatBlock")!["statBlock"]!;
            Assert.Equal((9, null), ((int)saved["maxHitPoints"]!, saved["armorClass"]));
        }
    }

    // From a plan: the table finds the place itself, which (0, 0) in the square's stead would take from it.
    [Fact]
    public async Task A_creature_placed_with_no_square_named_goes_without_one()
    {
        await using var host = await Host(Npc, 1);
        host.AnswerData("PlaceWorkshopNpc", "{}");
        var (status, text, _) = await host.Send(HttpMethod.Post, $"/sessions/{Card}/scene/workshop-npcs", new { npcId = Npc, count = 2, hidden = true });
        Assert.True(status == 200, text);
        var placed = host.Given("PlaceWorkshopNpc")!;
        Assert.Equal((null, null, 2), ((int?)placed["col"], (int?)placed["row"], (int)placed["count"]!));
    }

    // The card's own picture goes with it; one that can't be had doesn't stop the placing.
    [Theory]
    [InlineData("upload")]
    [InlineData("library")]
    [InlineData("broken")]
    [InlineData("none")]
    public async Task A_creature_of_a_card_is_placed_with_the_cards_picture(string kind)
    {
        await using var host = await Host(Npc, 1);
        const string url = "https://art.example/gleb.webp";
        host.AnswerData("PlaceWorkshopNpc", "{}");
        if (kind != "none")
            host.Answer("GetCampaignCard", CardOf(Npc).Replace("\"kind\":\"npc\"", $"\"kind\":\"npc\",\"meta\":{{\"imageId\":\"{Copy}\"}}"));
        using var drawn = new ImageMagick.MagickImage(ImageMagick.MagickColors.Red, 8, 8);
        var (mime, data) = kind == "library" ? ("application/vnd.vohnisca.artwork", Guid.Parse(Owner).ToByteArray())
            : ("image/png", kind == "broken" ? [1, 2, 3] : drawn.ToByteArray(ImageMagick.MagickFormat.Png));
        host.Answer("GetCampaignImage", $$"""{"image":{"id":"{{Copy}}","mimeType":"{{mime}}","data":"{{Convert.ToBase64String(data)}}"} }""");
        host.AnswerData("ResolveImage", $$"""{"Data":null,"MimeType":null,"Url":"{{url}}"}""");

        // Whatever the client says of the picture is not listened to.
        var (status, text, _) = await host.Send(HttpMethod.Post, $"/sessions/{Card}/scene/workshop-npcs", new { cardId = Card, col = 1, row = 1, libraryImageUrl = "https://elsewhere.example/x.png" });
        Assert.True(status == 200, text);
        var placed = host.Given("PlaceWorkshopNpc")!;
        Assert.Equal((kind == "upload", kind == "upload" ? "image/webp" : null, kind == "library" ? url : null),
            (placed["image"] is not null, (string?)placed["imageContentType"], (string?)placed["libraryImageUrl"]));
    }

    [Fact]
    public async Task A_creature_just_made_is_told_to_the_campaign_before_its_card()
    {
        await using var host = await Host(Npc, 1);
        host.AnswerData("GetNpcStatBlock", View(Npc, true, 1));
        host.Refused["CreateNpcCard"] = """{"code":-32001,"message":"not yet","data":{"errorCode":"card.source-not-synced"}}""";
        host.Answers["StoreNpcSource"] = _ =>
        {
            host.Refused.TryRemove("CreateNpcCard", out var _);
            return Task.FromResult("null");
        };
        host.Answer("CreateNpcCard", CardOf(Npc));
        var (status, text, _) = await host.Send(HttpMethod.Post, $"/campaigns/{Owner}/npc-cards", new { refId = Npc, title = "Глеб", gmNote = "Боится волков", isPublic = true });
        Assert.True(status == 200, text);
        Assert.Equal(("Боится волков", true), ((string?)host.Given("CreateNpcCard")!["gmNote"], (bool)host.Given("CreateNpcCard")!["isPublic"]!));
    }

    [Fact]
    public async Task Where_an_entry_is_used_comes_as_the_campaign_tells_it()
    {
        await using var host = await GatewayHost.Start();
        host.Answer("ListSourceUses", """{"cards":[{"title":"Глеб"}],"others":2}""");
        var uses = await host.Get($"/sources/{Npc}/uses");
        Assert.Equal(("Глеб", 2), (uses.GetProperty("cards")[0].GetProperty("title").GetString(), uses.GetProperty("others").GetInt32()));
        Assert.Equal(Npc, (string?)host.Given("ListSourceUses")!["refId"]);
    }
}
