using System.Text.Json;
using Application.Commands.User.Session.AddSceneDecor;
using Application.Interfaces.RpcClients;
using static Tests.FeatureContractTests;

namespace Tests;

// What decks out the map (columns, torches, trees), who looks into it and lights it, and the check the GM set on that: what the browser sends reaches the session
// service as it was sent, and what the service says comes back whole.
public class SceneDecorContractTests
{
    private static readonly Guid Id = Guid.Parse("11111111-1111-4111-8111-111111111111");
    private static readonly Guid Torch = Guid.Parse("22222222-2222-4222-8222-222222222222");
    private static readonly Guid Hero = Guid.Parse("44444444-4444-4444-8444-444444444444");

    private const string Scene = """
        {"Scene":{"Name":"Cave","Decor":[{"Id":"22222222-2222-4222-8222-222222222222","Look":"torch","Col":3,"Row":4,"Size":2,"Rotation":270,"Lit":true,"Hidden":true,
          "Text":"It smells of pitch.","Searched":true,"Contents":[{"ItemId":"33333333-3333-4333-8333-333333333333","InstanceId":null,"Name":"Rope","Quantity":2,"CatalogKey":"item.rope","Guarded":true}],
          "Settled":true,"Tried":["44444444-4444-4444-8444-444444444444"],"Check":{"Check":"skill:Investigation","Dc":15,
            "Success":{"Text":"A click.","Secret":true,"Harm":null,"Shows":["55555555-5555-4555-8555-555555555555"],"Opens":["66666666-6666-4666-8666-666666666666"],"Light":false},
            "Failure":{"Text":null,"Secret":false,"Harm":{"Save":"dexterity","Dc":13,"Damage":"2d6","DamageType":"fire","HalfOnSave":true,"Condition":"prone","WithinFeet":10},
              "Shows":[],"Opens":[],"Light":null}}}]}}
        """;

    private const string Check = """{"check":"skill:Investigation","dc":15,"success":{"text":"A click.","secret":true,"harm":null,"shows":["55555555-5555-4555-8555-555555555555"],"opens":["66666666-6666-4666-8666-666666666666"],"light":false},"failure":{"text":null,"secret":false,"harm":{"save":"dexterity","dc":13,"damage":"2d6","damageType":"fire","halfOnSave":true,"condition":"prone","withinFeet":10},"shows":[],"opens":[],"light":null}}""";

    private static JsonElement DecorOf(JsonElement body) => body.GetProperty("value").GetProperty("scene").GetProperty("decor");

    [Fact]
    public async Task It_goes_with_all_that_was_said_of_it_and_comes_back_in_the_scene()
    {
        await using var host = await GatewayHost.Start();
        host.AnswerData("AddSceneDecor", Scene);

        var (status, text, body) = await host.Send(HttpMethod.Post, $"/sessions/{Id}/scene/decor", new { look = "torch", col = 3, row = 4, size = 2, rotation = 270, hidden = true, lit = false });

        Assert.True(status == 200, text);
        var given = host.Given("AddSceneDecor")!;
        Assert.Equal((Id, "torch", 3, 4, 2, 270, (true, false)), ((Guid)given["sessionId"]!, (string?)given["look"], (int)given["col"]!, (int)given["row"]!, (int)given["size"]!,
            (int)given["rotation"]!, ((bool)given["hidden"]!, (bool)given["lit"]!)));
        Assert.Equal($$"""[{"id":"{{Torch}}","look":"torch","col":3,"row":4,"size":2,"rotation":270,"lit":true,"hidden":true,"text":"It smells of pitch.","searched":true,"contents":[{"itemId":"33333333-3333-4333-8333-333333333333","name":"Rope","quantity":2,"instanceId":null,"catalogKey":"item.rope","guarded":true}],"check":{{Check}},"settled":true,"tried":["{{Hero}}"]}]""", DecorOf(body).GetRawText());
    }

    // The service then gives it the look's own size, and lights what sheds light.
    [Fact]
    public async Task What_was_not_said_of_it_is_not_made_up()
    {
        await using var host = await GatewayHost.Start();
        host.AnswerData("AddSceneDecor", Scene);

        var (status, text, _) = await host.Send(HttpMethod.Post, $"/sessions/{Id}/scene/decor", new { look = "tree", col = 0, row = 0 });

        Assert.True(status == 200, text);
        var given = host.Given("AddSceneDecor")!;
        Assert.DoesNotContain(given, p => p.Key is "size" or "lit" && p.Value is not null);
        Assert.Equal((0, false), ((int)given["rotation"]!, (bool)given["hidden"]!));
    }

    [Fact]
    public async Task Only_what_changed_of_it_goes()
    {
        await using var host = await GatewayHost.Start();
        host.AnswerData("UpdateSceneDecor", Scene);

        var (status, text, body) = await host.Send(HttpMethod.Put, $"/sessions/{Id}/scene/decor/{Torch}", new { col = 0, lit = false });

        Assert.True(status == 200, text);
        var given = host.Given("UpdateSceneDecor")!;
        Assert.DoesNotContain(given, p => p.Key is "row" or "size" or "rotation" or "hidden" or "text" or "check");
        Assert.Equal((Id, Torch, 0, false), ((Guid)given["sessionId"]!, (Guid)given["decorId"]!, (int)given["col"]!, (bool)given["lit"]!));
        Assert.Equal(Torch, Assert.Single(DecorOf(body).EnumerateArray()).GetProperty("id").GetGuid());

        await host.Send(HttpMethod.Put, $"/sessions/{Id}/scene/decor/{Torch}", new { row = 7, size = 6, rotation = 90, hidden = false, text = "" });

        given = host.Given("UpdateSceneDecor")!;
        Assert.Equal((7, 6, 90, false, ""), ((int)given["row"]!, (int)given["size"]!, (int)given["rotation"]!, (bool)given["hidden"]!, (string?)given["text"]));
    }

    [Fact]
    public async Task The_check_on_it_goes_whole_and_is_taken_off()
    {
        await using var host = await GatewayHost.Start();
        host.AnswerData("UpdateSceneDecor", Scene);

        var (status, text, _) = await host.Send(HttpMethod.Put, $"/sessions/{Id}/scene/decor/{Torch}", new { check = JsonSerializer.Deserialize<JsonElement>(Check) });

        Assert.True(status == 200, text);
        var given = host.Given("UpdateSceneDecor")!;
        Assert.False((bool)given["removeCheck"]!);
        var check = given["check"]!;
        Assert.Equal(("skill:Investigation", 15), ((string?)check["Check"], (int)check["Dc"]!));
        var (success, harm) = (check["Success"]!, check["Failure"]!["Harm"]!);
        Assert.Equal(("A click.", true, false), ((string?)success["Text"], (bool)success["Secret"]!, (bool)success["Light"]!));
        Assert.Equal(("55555555-5555-4555-8555-555555555555", "66666666-6666-4666-8666-666666666666"), ((string?)success["Shows"]![0], (string?)success["Opens"]![0]));
        Assert.Equal(("dexterity", 13, "2d6", "fire", true, "prone", 10), ((string?)harm["Save"], (int)harm["Dc"]!, (string?)harm["Damage"], (string?)harm["DamageType"],
            (bool)harm["HalfOnSave"]!, (string?)harm["Condition"], (int)harm["WithinFeet"]!));

        await host.Send(HttpMethod.Put, $"/sessions/{Id}/scene/decor/{Torch}", new { removeCheck = true });

        Assert.True((bool)host.Given("UpdateSceneDecor")!["removeCheck"]!);
    }

    [Fact]
    public async Task What_its_check_guards_is_marked_row_by_row()
    {
        await using var host = await GatewayHost.Start();
        host.AnswerData("SetContainerContents", Scene);

        var (status, text, _) = await host.Send(HttpMethod.Put, $"/sessions/{Id}/scene/tokens/{Torch}/contents", new
        {
            contents = new object[] { new { itemId = Hero, quantity = 2, guarded = true }, new { itemId = Hero, quantity = 1 } },
        });

        Assert.True(status == 200, text);
        Assert.Equal([(2, true), (1, false)], host.Given("SetContainerContents")!["contents"]!.AsArray().Select(r => ((int)r!["Quantity"]!, (bool)r["Guarded"]!)));
    }

    [Theory]
    [InlineData("success", true)]
    [InlineData("again", false)]
    public async Task The_gm_settles_its_check(string outcome, bool someone)
    {
        await using var host = await GatewayHost.Start();
        host.AnswerData("SettleDecor", """{"Log":["Asha searches the bookshelf — succeeds"],"LogEvents":[{"Code":"decor.settled","Text":"Asha searches the bookshelf — succeeds","Args":{}}]}""");

        var (status, text, body) = await host.Send(HttpMethod.Post, $"/sessions/{Id}/scene/decor/{Torch}/settle", new { outcome, characterId = someone ? Hero : (Guid?)null });

        Assert.True(status == 200, text);
        var given = host.Given("SettleDecor")!;
        Assert.Equal((Id, Torch, outcome, someone ? Hero : (Guid?)null), ((Guid)given["sessionId"]!, (Guid)given["decorId"]!, (string?)given["outcome"], (Guid?)given["characterId"]));
        Assert.Equal("decor.settled", body.GetProperty("value").GetProperty("logEvents")[0].GetProperty("code").GetString());
    }

    [Fact]
    public async Task A_hero_searches_it_and_reads_what_came_of_it()
    {
        await using var host = await GatewayHost.Start();
        host.AnswerData("SearchDecor", """{"Log":["Asha searches the bookshelf"],"LogEvents":[{"Code":"decor.searched","Text":"Asha searches the bookshelf","Args":{"object":{"code":"object.container"}}}]}""");

        var (status, text, body) = await host.Send(HttpMethod.Post, $"/sessions/{Id}/characters/{Hero}/decor/{Torch}/search", null);

        Assert.True(status == 200, text);
        var given = host.Given("SearchDecor")!;
        Assert.Equal((Id, Hero, Torch), ((Guid)given["sessionId"]!, (Guid)given["characterId"]!, (Guid)given["decorId"]!));
        Assert.Equal("decor.searched", body.GetProperty("value").GetProperty("logEvents")[0].GetProperty("code").GetString());
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task A_hero_lights_it_or_puts_it_out(bool lit)
    {
        await using var host = await GatewayHost.Start();
        host.AnswerData("LightDecor", $$"""{"Id":"{{Id}}"}""");

        var (status, text, body) = await host.Send(HttpMethod.Post, $"/sessions/{Id}/characters/{Hero}/decor/{Torch}/light", new { lit });

        Assert.True(status == 200, text);
        var given = host.Given("LightDecor")!;
        Assert.Equal((Id, Hero, Torch, lit), ((Guid)given["sessionId"]!, (Guid)given["characterId"]!, (Guid)given["decorId"]!, (bool)given["lit"]!));
        Assert.Equal(Id, body.GetProperty("value").GetProperty("id").GetGuid());
    }

    [Fact]
    public async Task It_is_taken_off_by_its_id()
    {
        await using var host = await GatewayHost.Start();
        host.AnswerData("RemoveSceneDecor", """{"Scene":{"Name":"Cave","Decor":[]}}""");

        var (status, text, body) = await host.Send(HttpMethod.Delete, $"/sessions/{Id}/scene/decor/{Torch}");

        Assert.True(status == 200, text);
        var given = host.Given("RemoveSceneDecor")!;
        Assert.Equal((Id, Torch), ((Guid)given["sessionId"]!, (Guid)given["decorId"]!));
        Assert.Empty(DecorOf(body).EnumerateArray());
    }

    [Fact]
    public void A_scene_of_a_service_without_it_is_read_as_before()
        => Assert.Equal(JsonValueKind.Null, Relayed<SceneData>("""{"name":"Cave"}""").GetProperty("decor").ValueKind);

    [Theory]
    [InlineData("POST", "/sessions/{0}/scene/decor", "AddSceneDecor", "decor.unknown-look", 400)]
    [InlineData("PUT", "/sessions/{0}/scene/decor/{1}", "UpdateSceneDecor", "decor.sheds-no-light", 400)]
    [InlineData("DELETE", "/sessions/{0}/scene/decor/{1}", "RemoveSceneDecor", "decor.not-found", 404)]
    [InlineData("POST", "/sessions/{0}/characters/{2}/decor/{1}/search", "SearchDecor", "object.get-closer", 400)]
    [InlineData("POST", "/sessions/{0}/scene/decor/{1}/settle", "SettleDecor", "decor.check-over", 400)]
    [InlineData("POST", "/sessions/{0}/characters/{2}/decor/{1}/light", "LightDecor", "decor.not-by-hand", 400)]
    public async Task A_refusal_keeps_its_code_and_status(string method, string path, string rpc, string code, int status)
    {
        await using var host = await GatewayHost.Start();
        host.Answer(rpc, $$"""{"IsSuccess":false,"Data":null,"Error":"No","StatusCode":{{status}},"ErrorCode":"{{code}}"}""");

        var (given, _, body) = await host.Send(new HttpMethod(method), string.Format(path, Id, Torch, Hero), method == "DELETE" ? null : new { });

        Assert.Equal((status, code, "No"), (given, body.GetProperty("errorCode").GetString(), body.GetProperty("error").GetString()));
    }

    [Fact]
    public async Task The_key_of_a_repeat_goes_with_it()
    {
        var (_, sent, headers, _) = await Sent(client => client.AddSceneDecor(
            new AddSceneDecorCommand { SessionId = Id, Look = "tree", Token = "verified-token", IdempotencyKey = "the-key" }, "verified-token"),
            new { Scene = (object?)null });
        Assert.Contains("Idempotency-Key: the-key", headers);
        Assert.False(sent.TryGetProperty("token", out _) || sent.TryGetProperty("idempotencyKey", out _));
    }
}
