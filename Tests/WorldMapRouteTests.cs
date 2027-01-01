using System.Text.Json;
using System.Text.Json.Nodes;
using ImageMagick;
using Microsoft.Extensions.Logging;

namespace Tests;

// The world map (workspace/2026-12-31-map/05-contract.md §8): the workshop's drawing and the campaign's card of it, what each service
// is asked and what comes back. The workshop answers in its envelope and PascalCase, the campaign service in camelCase with JSON-RPC
// errors.
public class WorldMapRouteTests
{
    private const string World = "aaaaaaaa-1111-4111-8111-111111111111", Other = "bbbbbbbb-2222-4222-8222-222222222222",
        Layer = "cccccccc-3333-4333-8333-333333333333", Card = "dddddddd-4444-4444-8444-444444444444",
        Campaign = "eeeeeeee-5555-4555-8555-555555555555", Owner = "ffffffff-6666-4666-8666-666666666666",
        Version = "99999999-7777-4777-8777-777777777777";

    private const string Done = """{"IsSuccess":true,"Data":{"Done":true},"Error":null,"StatusCode":200}""";

    // GetWorldMapQuery.Result as the workshop writes it: enums in camelCase (JsonStringEnumConverter(CamelCase)).
    private const string MapView = $$"""
        {"Map":{"Id":"{{World}}","Name":"Эрия","Description":"Тайное","Visibility":"private","OwnerId":"{{Owner}}","Owner":null,
          "MinCol":0,"MinRow":0,"Cols":512,"Rows":640,"MilesPerCell":2,"Units":"mi","Style":"book","GeneratorSettings":{"seed":7},
          "Revision":0,"State":"active","CopiedFromId":null,"CatalogKey":null,"TileBaseUrl":"https://tiles.example/",
          "CreatedAt":"2026-12-31T10:00:00Z","ChangedAt":"2026-12-31T10:00:00Z"},
         "Layers":[{"Id":"{{Layer}}","Kind":"terrain","Name":"Terrain","Order":0,"Opacity":1,"Props":{},"ChangedAtRevision":0}],
         "Objects":[],"Revision":0,"IsMine":true}
        """;

    private const string MapCard = $$$"""{"card":{"id":"{{{Card}}}","campaignId":"{{{Campaign}}}","kind":"world-map","refId":"{{{World}}}","title":"Эрия"}}""";

    private static string? Code(JsonElement body) => body.GetProperty("errorCode").GetString();

    private static List<string> Methods(GatewayHost host) => host.Asked.Select(a => a.Method).ToList();

    private static async Task<GatewayHost> CardHost()
    {
        var host = await GatewayHost.Start();
        host.AnswerData("CreateWorldMap", MapView);
        host.AnswerData("DeleteWorldMap", """{"State":"deleting"}""");
        host.Answer("CreateMapCard", MapCard);
        return host;
    }

    [Fact]
    public async Task A_new_world_is_made_first_and_the_card_gets_the_workshops_passport_not_the_clients()
    {
        await using var host = await CardHost();

        var (status, _, body) = await host.Send(HttpMethod.Post, $"/campaigns/{Campaign}/map-cards", new
        {
            title = "Карта",
            newWorld = new { name = "Эрия", cols = 512 },
            entry = new { name = "Чужой", visibility = "Public", data = new { id = Other } },
        });

        Assert.Equal(200, status);
        Assert.Equal(Card, body.GetProperty("value").GetProperty("id").GetString());
        Assert.Equal(new[] { "CreateWorldMap", "CreateMapCard" }, Methods(host));
        var made = host.Given("CreateWorldMap")!;
        Assert.Equal(("Эрия", 512, false), ((string?)made["name"], (int)made["cols"]!, made.ContainsKey("rows")));

        var asked = host.Given("CreateMapCard")!;
        Assert.Equal((Campaign, World, "Карта"), ((string?)asked["campaignId"], (string?)asked["worldId"], (string?)asked["title"]));
        var entry = asked["entry"]!.AsObject();
        Assert.Equal(("Эрия", "Private"), ((string?)entry["name"], (string?)entry["visibility"]));
        var data = entry["data"]!.AsObject();
        Assert.Equal(new[] { "catalogKey", "cols", "id", "minCol", "minRow", "name", "ownerId", "rows", "state", "visibility" }, data.Select(p => p.Key).Order(StringComparer.Ordinal));
        Assert.Equal((World, Owner, "Private", "active", 512), ((string?)data["id"], (string?)data["ownerId"], (string?)data["visibility"], (string?)data["state"], (int)data["cols"]!));
    }

    [Fact]
    public async Task A_world_there_is_goes_to_the_campaign_service_alone_and_without_a_passport()
    {
        await using var host = await CardHost();

        var (status, _, _) = await host.Send(HttpMethod.Post, $"/campaigns/{Campaign}/map-cards", new { worldId = World });

        Assert.Equal(200, status);
        Assert.Equal(new[] { "CreateMapCard" }, Methods(host));
        var asked = host.Given("CreateMapCard")!;
        Assert.Equal((World, false, false), ((string?)asked["worldId"], asked.ContainsKey("entry"), asked.ContainsKey("title")));
    }

    [Fact]
    public async Task Neither_world_or_both_are_refused_before_anything_is_made()
    {
        await using var host = await CardHost();

        foreach (var body in new object[] { new { title = "Карта" }, new { worldId = World, newWorld = new { name = "Эрия" } },
                     new { worldId = World, newWorld = "Эрия" }, new { newWorld = "Эрия" } })
        {
            var (status, _, answer) = await host.Send(HttpMethod.Post, $"/campaigns/{Campaign}/map-cards", body);
            Assert.Equal((422, "common.invalid-request"), (status, Code(answer)));
        }
        Assert.Empty(host.Asked);
    }

    [Fact]
    public async Task A_world_the_workshop_refuses_makes_no_card()
    {
        await using var host = await CardHost();
        host.Answer("CreateWorldMap", """
            {"IsSuccess":false,"Data":null,"Error":"From 64 to 2048","StatusCode":400,"ErrorCode":"validation.out-of-range","Args":{"min":64,"max":2048},
             "FieldErrors":[{"Field":"cols","Code":"validation.out-of-range","Args":{"min":64,"max":2048},"Text":"From 64 to 2048"}]}
            """);

        var (status, _, body) = await host.Send(HttpMethod.Post, $"/campaigns/{Campaign}/map-cards", new { newWorld = new { name = "Эрия", cols = 9 } });

        Assert.Equal((400, "validation.out-of-range"), (status, Code(body)));
        Assert.Equal(new[] { "CreateWorldMap" }, Methods(host));
    }

    [Fact]
    public async Task A_card_refused_takes_the_new_world_away_and_the_refusal_stays()
    {
        await using var host = await CardHost();
        host.Refused["CreateMapCard"] = """{"code":-32002,"message":"Forbidden","data":{"errorCode":"permission.denied","args":{"permission":"maps.edit"}}}""";

        var (status, _, body) = await host.Send(HttpMethod.Post, $"/campaigns/{Campaign}/map-cards", new { newWorld = new { name = "Эрия" } });

        Assert.Equal((403, "permission.denied"), (status, Code(body)));
        Assert.Equal(World, (string?)host.Given("DeleteWorldMap")!["id"]);
    }

    [Fact]
    public async Task A_card_lost_on_the_way_keeps_the_world_and_says_so_in_the_journal()
    {
        await using var host = await CardHost();
        host.Refused["CreateMapCard"] = """{"code":-32603,"message":"Internal error"}""";

        var (status, _, _) = await host.Send(HttpMethod.Post, $"/campaigns/{Campaign}/map-cards", new { newWorld = new { name = "Эрия" } });

        Assert.Equal(500, status);
        Assert.DoesNotContain("DeleteWorldMap", Methods(host));
        Assert.Contains(host.Log, l => l.Level == LogLevel.Error && l.Text.Contains(World) && l.Text.Contains("left in the workshop"));
    }

    [Fact]
    public async Task A_lost_answer_of_the_workshop_is_told_to_the_journal_and_makes_no_card()
    {
        await using var host = await CardHost();
        host.Refused["CreateWorldMap"] = """{"code":-32603,"message":"Internal error"}""";

        var (status, _, _) = await host.Send(HttpMethod.Post, $"/campaigns/{Campaign}/map-cards", new { newWorld = new { name = "Эрия" } });

        Assert.Equal(500, status);
        Assert.Equal(new[] { "CreateWorldMap" }, Methods(host));
        Assert.Contains(host.Log, l => l.Level == LogLevel.Error && l.Text.Contains(Campaign) && l.Text.Contains("may be left in the workshop"));
    }

    private const string NotSynced = """{"code":-32001,"message":"The WorldMap type is not in this service's copy of the workshop catalog.","data":{"errorCode":"card.source-not-synced"}}""";

    // A world made in the workshop a moment ago, before the feed reached the campaign service.
    [Fact]
    public async Task One_s_own_world_the_campaign_service_hasnt_heard_of_is_sent_again_with_its_passport()
    {
        await using var host = await CardHost();
        host.Refused["CreateMapCard"] = NotSynced;
        host.Answers["GetWorldMap"] = ct =>
        {
            host.Refused.TryRemove("CreateMapCard", out _);
            return Task.FromResult($$"""{"IsSuccess":true,"Data":{{MapView}},"Error":null,"StatusCode":200}""");
        };

        var (status, _, body) = await host.Send(HttpMethod.Post, $"/campaigns/{Campaign}/map-cards", new { worldId = World });

        Assert.Equal((200, Card), (status, body.GetProperty("value").GetProperty("id").GetString()));
        Assert.Equal(new[] { "CreateMapCard", "GetWorldMap", "CreateMapCard" }, Methods(host));
        Assert.Equal(World, (string?)host.Given("GetWorldMap")!["id"]);
        var entry = host.Given("CreateMapCard")!["entry"]!.AsObject();
        Assert.Equal((World, "Private"), ((string?)entry["data"]!["id"], (string?)entry["visibility"]));
    }

    // The campaign service takes the caller for the owner of a passport it is sent: nobody else's world gets one.
    [Fact]
    public async Task Somebody_else_s_world_the_campaign_service_hasnt_heard_of_stays_refused()
    {
        await using var host = await CardHost();
        host.Refused["CreateMapCard"] = NotSynced;
        host.AnswerData("GetWorldMap", MapView.Replace("\"IsMine\":true", "\"IsMine\":false"));

        var (status, _, body) = await host.Send(HttpMethod.Post, $"/campaigns/{Campaign}/map-cards", new { worldId = World });

        Assert.Equal((409, "card.source-not-synced"), (status, Code(body)));
        Assert.Equal(new[] { "CreateMapCard", "GetWorldMap" }, Methods(host));
        Assert.False(host.Given("CreateMapCard")!.ContainsKey("entry"));
    }

    // The route's ids go over the body's, and what the client left out isn't sent: the workshop's defaults stand.
    [Fact]
    public async Task The_workshops_routes_reach_their_methods()
    {
        await using var host = await GatewayHost.Start();
        host.AnyAnswer = Done;

        foreach (var (verb, path, body, method) in new (HttpMethod, string, object?, string)[]
                 {
                     (HttpMethod.Get, "/workshop/world-maps?scope=mine&page=2", null, "ListWorldMaps"),
                     (HttpMethod.Post, "/workshop/world-maps", new { name = "Эрия", style = "atlas" }, "CreateWorldMap"),
                     (HttpMethod.Get, $"/workshop/world-maps/{World}", null, "GetWorldMap"),
                     (HttpMethod.Get, $"/workshop/world-maps/{World}/overview", null, "GetWorldMapOverview"),
                     (HttpMethod.Delete, $"/workshop/world-maps/{World}", null, "DeleteWorldMap"),
                     (HttpMethod.Get, $"/workshop/world-maps/{World}/revision?editorSession=tab-1", null, "GetWorldMapRevision"),
                     (HttpMethod.Post, $"/workshop/world-maps/{World}/changes", new { id = Other, ops = new[] { new { op = "delete", objectId = Other, baseRevision = 3 } }, editorSession = "tab-1" }, "ApplyWorldMapChanges"),
                     (HttpMethod.Put, $"/workshop/world-maps/{World}/visibility", new { visibility = "Public" }, "SetWorldMapVisibility"),
                     (HttpMethod.Post, $"/workshop/world-maps/{World}/copy", null, "CopyWorldMap"),
                     (HttpMethod.Get, $"/workshop/world-maps/{World}/versions", null, "ListWorldMapVersions"),
                     (HttpMethod.Post, $"/workshop/world-maps/{World}/versions/{Version}/restore", null, "RestoreWorldMapVersion"),
                 })
        {
            var (status, text, _) = await host.Send(verb, path, body);
            Assert.True(status == 200, $"{verb} {path}: {status} {text}");
            Assert.Equal(method, host.Asked.Last().Method);
        }

        var list = host.Given("ListWorldMaps")!;
        Assert.Equal(("mine", 2, 20, false), ((string?)list["scope"], (int)list["page"]!, (int)list["pageSize"]!, list.ContainsKey("search")));
        Assert.Equal(("Эрия", "atlas", false), ((string?)host.Given("CreateWorldMap")!["name"], (string?)host.Given("CreateWorldMap")!["style"], host.Given("CreateWorldMap")!.ContainsKey("cols")));
        Assert.Equal(World, (string?)host.Given("GetWorldMapOverview")!["id"]);
        Assert.Equal("tab-1", (string?)host.Given("GetWorldMapRevision")!["editorSession"]);
        var changes = host.Given("ApplyWorldMapChanges")!;
        Assert.Equal((World, "delete", "tab-1"), ((string?)changes["id"], (string?)changes["ops"]![0]!["op"], (string?)changes["editorSession"]));
        Assert.Equal((World, "Public"), ((string?)host.Given("SetWorldMapVisibility")!["id"], (string?)host.Given("SetWorldMapVisibility")!["visibility"]));
        Assert.Equal(World, (string?)host.Given("CopyWorldMap")!["id"]);
        Assert.Equal((World, Version), ((string?)host.Given("RestoreWorldMapVersion")!["id"], (string?)host.Given("RestoreWorldMapVersion")!["versionId"]));
    }

    [Fact]
    public async Task The_workshops_answer_comes_in_camel_case_and_its_not_found_is_a_404()
    {
        await using var host = await GatewayHost.Start();
        host.AnswerData("GetWorldMap", MapView);

        var map = await host.Get($"/workshop/world-maps/{World}");
        Assert.Equal(("Эрия", true, "terrain"), (map.GetProperty("map").GetProperty("name").GetString(), map.GetProperty("isMine").GetBoolean(),
            map.GetProperty("layers")[0].GetProperty("kind").GetString()));

        foreach (var (method, path) in new[] { ("GetWorldMap", ""), ("GetWorldMapOverview", "/overview") })
        {
            host.Answer(method, """{"IsSuccess":false,"Data":null,"Error":"World map not found","StatusCode":0,"ErrorCode":"world-map.not-found","Args":null,"FieldErrors":null}""");
            var (status, _, body) = await host.Send(HttpMethod.Get, $"/workshop/world-maps/{World}{path}");
            Assert.Equal((404, "world-map.not-found"), (status, Code(body)));
        }
    }

    [Fact]
    public async Task Chunks_are_read_by_a_rect_of_chunks_negative_ones_too_and_the_card_has_its_fog()
    {
        await using var host = await GatewayHost.Start();
        host.AnyAnswer = Done;
        host.Answer("GetCampaignMapChunks", """{"chunks":[],"deleted":[]}""");

        await host.Get($"/workshop/world-maps/{World}/chunks?layerId={Layer}&rect=-2,-1,3,4&since=17");
        var world = host.Given("GetWorldMapChunks")!;
        Assert.Equal((World, Layer, 17L), ((string?)world["id"], (string?)world["layerId"], (long)world["since"]!));
        Assert.True(JsonNode.DeepEquals(JsonNode.Parse("""{"cx0":-2,"cy0":-1,"cx1":3,"cy1":4}"""), world["rect"]), world.ToJsonString());

        await host.Get($"/campaign-map-cards/{Card}/chunks?layerId=fog&rect=-2,-1,3,4");
        var card = host.Given("GetCampaignMapChunks")!;
        Assert.Equal((Card, "fog", false), ((string?)card["cardId"], (string?)card["layerId"], card.ContainsKey("since")));
        Assert.True(JsonNode.DeepEquals(JsonNode.Parse("[-2,-1,3,4]"), card["rect"]), card.ToJsonString());

        await host.Get($"/workshop/world-maps/{World}/chunks?layerId={Layer}");
        Assert.False(host.Given("GetWorldMapChunks")!.ContainsKey("rect"));
    }

    // Dropped, a rect that doesn't read would be the whole layer.
    [Fact]
    public async Task A_rect_that_doesnt_read_is_refused_not_dropped()
    {
        await using var host = await GatewayHost.Start();
        host.AnyAnswer = Done;

        foreach (var path in new[] { $"/workshop/world-maps/{World}/chunks?layerId={Layer}&rect=1,2,3", $"/campaign-map-cards/{Card}/chunks?layerId=fog&rect=a,b,c,d",
                     $"/campaign-map-cards/{Card}/chunks?layerId=fog&rect=1.5,2,3,4" })
        {
            var (status, _, body) = await host.Send(HttpMethod.Get, path);
            Assert.Equal((422, "map.invalid-rect"), (status, Code(body)));
        }
        Assert.Empty(host.Asked);
    }

    // Dropped, a bad ref would read as a place the reader may not see.
    [Fact]
    public async Task Mentioned_places_that_dont_read_are_refused_not_dropped()
    {
        await using var host = await GatewayHost.Start();
        host.AnyAnswer = Done;

        foreach (var refs in new[] { Card, $"{Card}:{Other}:{Card}", $"{Card}:{Other},", $"{Card}:mA", $"{Card}:{Other.Replace("-", "")}" })
        {
            var (status, _, body) = await host.Send(HttpMethod.Get, $"/campaigns/{Campaign}/map-objects/resolve?refs={Uri.EscapeDataString(refs)}");
            Assert.Equal((422, "common.invalid-request"), (status, Code(body)));
        }
        Assert.Empty(host.Asked);
    }

    [Fact]
    public async Task The_campaigns_routes_reach_their_methods()
    {
        await using var host = await GatewayHost.Start();
        host.Answer("GetCampaignMap", """{"card":{"id":"x"},"world":{"map":null,"layers":[],"objects":[]},"stale":false,"loading":true}""");
        host.Answer("GetCampaignMapRevision", """{"world":4,"layer":2}""");
        host.Answer("GetCampaignMapChanges", """{"full":false,"revision":{"world":5,"layer":3}}""");
        host.Answer("ApplyCampaignMapChanges", """{"revision":3,"applied":[{"index":0,"op":"state","objectId":"o"}],"conflicts":[]}""");
        host.Answer("MarkMapObjectsSeen", """{"isSuccess":true}""");
        host.Answer("FindOnMap", $$"""[{"cardId":"{{Card}}","objectId":"{{Other}}","point":[1.5,2],"rumored":true}]""");
        host.Answer("SearchMapObjects", $$"""[{"cardId":"{{Card}}","cardTitle":"The North","objectId":"{{Other}}","name":"Старый замок","icon":"castle","point":[1.5,2]}]""");
        host.Answer("ResolveMapObjects", $$"""[{"cardId":"{{Card}}","objectId":"{{Other}}","name":"Старый замок","icon":"castle","point":[1.5,2]}]""");
        host.Answer("GetWorldMapUsage", """{"mine":1,"others":2}""");
        host.Answer("GetWorldMapPinnedObjects", $$"""["{{Other}}"]""");

        Assert.True((await host.Get($"/campaign-map-cards/{Card}")).GetProperty("loading").GetBoolean());
        await host.Get($"/campaign-map-cards/{Card}/revision?editorSession=tab-1");
        Assert.Equal("tab-1", (string?)host.Given("GetCampaignMapRevision")!["editorSession"]);
        await host.Get($"/campaign-map-cards/{Card}/changes?world=12&layer=3&visibleKey=0123456789abcdef0123456789abcdef01234567");
        Assert.True(JsonNode.DeepEquals(JsonNode.Parse("""{"world":12,"layer":3}"""), host.Given("GetCampaignMapChanges")!["since"]));
        Assert.Equal("0123456789abcdef0123456789abcdef01234567", (string?)host.Given("GetCampaignMapChanges")!["visibleKey"]);
        await host.Get($"/campaign-map-cards/{Card}/changes?world=12&layer=3");
        Assert.False(host.Given("GetCampaignMapChanges")!.ContainsKey("visibleKey"));

        var (applied, _, _) = await host.Send(HttpMethod.Post, $"/campaign-map-cards/{Card}/changes",
            new { ops = new[] { new { op = "state", objectId = Other, isPublic = true } }, editorSession = "tab-1" });
        var apply = host.Given("ApplyCampaignMapChanges")!;
        Assert.Equal((200, Card, "state", "tab-1"), (applied, (string?)apply["cardId"], (string?)apply["ops"]![0]!["op"], (string?)apply["editorSession"]));

        var (seen, _, _) = await host.Send(HttpMethod.Post, $"/campaign-map-cards/{Card}/seen", new { objectIds = new[] { Other } });
        Assert.Equal((200, Other), (seen, (string?)host.Given("MarkMapObjectsSeen")!["objectIds"]![0]));

        var places = await host.Get($"/campaigns/{Campaign}/map-places?targetType=card&targetId={Other}");
        Assert.Equal((Other, true), (places[0].GetProperty("objectId").GetString(), places[0].GetProperty("rumored").GetBoolean()));
        Assert.Equal((Campaign, "card", Other), ((string?)host.Given("FindOnMap")!["campaignId"], (string?)host.Given("FindOnMap")!["targetType"], (string?)host.Given("FindOnMap")!["targetId"]));

        var found = await host.Get($"/campaigns/{Campaign}/map-objects?query={Uri.EscapeDataString("замок")}&limit=5");
        Assert.Equal(("Старый замок", "castle"), (found[0].GetProperty("name").GetString(), found[0].GetProperty("icon").GetString()));
        var search = host.Given("SearchMapObjects")!;
        Assert.Equal((Campaign, "замок", 5), ((string?)search["campaignId"], (string?)search["query"], (int?)search["limit"]));
        await host.Get($"/campaigns/{Campaign}/map-objects?query=sea");
        Assert.False(host.Given("SearchMapObjects")!.ContainsKey("limit"));

        var resolved = await host.Get($"/campaigns/{Campaign}/map-objects/resolve?refs={Card}:{Other},{Other.ToUpperInvariant()}:{Card}");
        Assert.Equal("Старый замок", resolved[0].GetProperty("name").GetString());
        var resolve = host.Given("ResolveMapObjects")!;
        Assert.Equal(Campaign, (string?)resolve["campaignId"]);
        Assert.True(JsonNode.DeepEquals(JsonNode.Parse($$"""[{"cardId":"{{Card}}","objectId":"{{Other}}"},{"cardId":"{{Other}}","objectId":"{{Card}}"}]"""), resolve["refs"]),
            resolve.ToJsonString());

        Assert.Equal(2, (await host.Get($"/workshop/world-maps/{World}/usage")).GetProperty("others").GetInt32());
        Assert.Equal(World, (string?)host.Given("GetWorldMapUsage")!["worldId"]);
        Assert.Equal(Other, (await host.Get($"/workshop/world-maps/{World}/pinned"))[0].GetString());
        Assert.Equal(World, (string?)host.Given("GetWorldMapPinnedObjects")!["worldId"]);
    }

    [Fact]
    public async Task A_campaign_refusal_keeps_its_code_and_status()
    {
        await using var host = await GatewayHost.Start();
        host.Refused["GetCampaignMap"] = """{"code":-32002,"message":"Forbidden","data":{"errorCode":"common.forbidden"}}""";
        host.Refused["GetWorldMapUsage"] = """{"code":-32002,"message":"Forbidden","data":{"errorCode":"common.forbidden"}}""";
        host.Refused["ApplyCampaignMapChanges"] = """
            {"code":-32602,"message":"Validation failed","data":{"ops":["A batch of changes is at most 900 KB."],"errorCode":"map.batch-too-large","args":{"maxKb":900},
             "fieldErrors":[{"field":"ops","code":"map.batch-too-large","args":{"maxKb":900},"text":"A batch of changes is at most 900 KB."}]}}
            """;

        Assert.Equal((403, "common.forbidden"), await Refusal(host, HttpMethod.Get, $"/campaign-map-cards/{Card}"));
        Assert.Equal((403, "common.forbidden"), await Refusal(host, HttpMethod.Get, $"/workshop/world-maps/{World}/usage"));
        Assert.Equal((422, "map.batch-too-large"), await Refusal(host, HttpMethod.Post, $"/campaign-map-cards/{Card}/changes", new { ops = Array.Empty<object>() }));
    }

    private static async Task<(int, string?)> Refusal(GatewayHost host, HttpMethod verb, string path, object? body = null)
    {
        var (status, _, answer) = await host.Send(verb, path, body);
        return (status, Code(answer));
    }

    // ---- Tiles: cut by the browser, kept as they came ----

    private static byte[] WebP(uint side, MagickFormat format = MagickFormat.WebP)
    {
        using var image = new MagickImage(MagickColors.SteelBlue, side, side);
        image.Strip();
        return image.ToByteArray(format);
    }

    private static async Task<(int Status, JsonElement Body)> Upload(GatewayHost host, int places, params byte[][] files)
    {
        var payload = new { layerId = Layer, tiles = Enumerable.Range(0, places).Select(i => new { z = 0, x = i % 16, y = i / 16 }) };
        using var form = new MultipartFormDataContent { { new StringContent(JsonSerializer.Serialize(payload)), "payload" } };
        for (var i = 0; i < files.Length; i++) form.Add(new ByteArrayContent(files[i]), "files", $"{i}.webp");
        using var answer = await host.Client.PostAsync($"/workshop/world-maps/{World}/tiles", form);
        return ((int)answer.StatusCode, JsonDocument.Parse(await answer.Content.ReadAsStringAsync()).RootElement);
    }

    private static async Task<GatewayHost> TileHost()
    {
        var host = await GatewayHost.Start();
        host.AnswerData("AddWorldMapTiles", """{"Tiles":[{"Z":0,"X":0,"Y":0,"Key":"world-maps/a/1.webp"},{"Z":0,"X":1,"Y":0,"Key":"world-maps/a/2.webp"}]}""");
        return host;
    }

    [Fact]
    public async Task Tiles_not_sent_as_a_form_are_refused_in_the_envelope()
    {
        await using var host = await TileHost();

        var (status, _, body) = await host.Send(HttpMethod.Post, $"/workshop/world-maps/{World}/tiles", new { layerId = Layer });

        Assert.Equal((422, "common.invalid-request"), (status, Code(body)));
        Assert.Empty(host.Asked);
    }

    [Fact]
    public async Task Tiles_reach_the_workshop_byte_for_byte()
    {
        await using var host = await TileHost();
        var first = WebP(512);
        var second = WebP(8);

        var (status, body) = await Upload(host, 2, first, second);

        Assert.Equal(200, status);
        Assert.Equal("world-maps/a/2.webp", body.GetProperty("value").GetProperty("tiles")[1].GetProperty("key").GetString());
        var asked = host.Given("AddWorldMapTiles")!;
        Assert.Equal((World, Layer), ((string?)asked["id"], (string?)asked["layerId"]));
        var tiles = asked["tiles"]!.AsArray();
        Assert.Equal((Convert.ToBase64String(first), Convert.ToBase64String(second)), ((string?)tiles[0]!["data"], (string?)tiles[1]!["data"]));
        Assert.Equal((1, 0, 0), ((int)tiles[1]!["x"]!, (int)tiles[1]!["y"]!, (int)tiles[1]!["z"]!));
    }

    [Fact]
    public async Task A_tile_too_large_too_heavy_or_not_a_webp_and_a_17th_one_are_refused_before_the_workshop()
    {
        await using var host = await TileHost();
        var heavy = new byte[300 * 1024 + 1];
        "RIFF"u8.CopyTo(heavy);
        "WEBP"u8.CopyTo(heavy.AsSpan(8));

        foreach (var (places, files, code) in new (int, byte[][], string)[]
                 {
                     (1, [WebP(600)], "world-map.bad-tile"),
                     (1, [heavy], "world-map.bad-tile"),
                     (1, [WebP(8, MagickFormat.Png)], "world-map.bad-tile"),
                     (17, Enumerable.Range(0, 17).Select(_ => WebP(8)).ToArray(), "validation.out-of-range"),
                     (2, [WebP(8)], "validation.out-of-range"),
                     (0, [], "validation.out-of-range"),
                 })
        {
            var (status, body) = await Upload(host, places, files);
            Assert.Equal((422, code), (status, Code(body)));
        }
        Assert.Empty(host.Asked);
    }

    [Fact]
    public async Task A_payload_that_doesnt_read_is_refused_before_the_workshop()
    {
        await using var host = await TileHost();

        foreach (var payload in new[] { "not json", $$"""{"tiles":[{"z":0,"x":0,"y":0}]}""", $$"""{"layerId":"{{Layer}}","tiles":[null]}""",
                     $$"""{"layerId":"{{Layer}}","tiles":[{}]}""", $$"""{"layerId":"{{Layer}}","tiles":[{"z":0,"x":1}]}""" })
        {
            using var form = new MultipartFormDataContent { { new StringContent(payload), "payload" }, { new ByteArrayContent(WebP(8)), "files", "0.webp" } };
            using var answer = await host.Client.PostAsync($"/workshop/world-maps/{World}/tiles", form);
            var body = JsonDocument.Parse(await answer.Content.ReadAsStringAsync()).RootElement;
            Assert.Equal((422, "common.invalid-request"), ((int)answer.StatusCode, Code(body)));
        }
        Assert.Empty(host.Asked);
    }

    [Fact]
    public async Task A_tile_the_workshop_reads_otherwise_is_refused_the_same_way()
    {
        await using var host = await TileHost();
        host.Answer("AddWorldMapTiles", """
            {"IsSuccess":false,"Data":null,"Error":"A tile is a WebP of up to 512 px a side and 300 KB","StatusCode":400,"ErrorCode":"world-map.bad-tile",
             "Args":{"side":512,"kilobytes":300},"FieldErrors":[{"Field":"tiles[0].data","Code":"world-map.bad-tile","Args":{"side":512,"kilobytes":300},"Text":"No"}]}
            """);

        var (status, body) = await Upload(host, 1, WebP(8));

        Assert.Equal((422, "world-map.bad-tile"), (status, Code(body)));
        Assert.Equal(512, body.GetProperty("args").GetProperty("side").GetInt32());
    }
}
