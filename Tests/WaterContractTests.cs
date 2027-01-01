using System.Text.Json;

namespace Tests;

// Deep water, kinds of doors and looks of containers go through both ways, and what the table says of them comes with its data.
public class WaterContractTests
{
    private static readonly Guid Id = Guid.Parse("11111111-1111-4111-8111-111111111111");
    private static readonly Guid Token = Guid.Parse("22222222-2222-4222-8222-222222222222");

    private const string Scene = """
        {"Scene":{"Terrain":[{"Id":"22222222-2222-4222-8222-222222222222","Name":"Deep water","CatalogKey":"terrain.preset.deepWater","Deep":true}],
         "Tokens":[{"Id":"22222222-2222-4222-8222-222222222222","Name":"Ape 2","CatalogKey":"npc.ape","NameNumber":2,"Submerged":true,"AirSeconds":180,
           "Movement":{"IgnoresDifficultTerrain":false,"Swims":true}},
          {"Id":"11111111-1111-4111-8111-111111111111","Name":"Box","Container":{"Opened":false,"Pile":false,"Look":"barrel","Rotation":90}}],
         "Doors":[{"Id":"22222222-2222-4222-8222-222222222222","Kind":"secret","Hidden":true}],
         "SeenFaintly":[3,4],"SeenClearly":[1]}}
        """;

    [Fact]
    public async Task What_the_map_has_of_water_doors_and_containers_reaches_the_browser()
    {
        await using var host = await GatewayHost.Start();
        host.AnswerData("SubmergeSceneToken", Scene);

        var (status, text, body) = await host.Send(HttpMethod.Put, $"/sessions/{Id}/scene/tokens/{Token}/submerged", new { under = true });

        Assert.True(status == 200, text);
        var given = host.Given("SubmergeSceneToken")!;
        Assert.Equal((Id, Token, true), ((Guid)given["sessionId"]!, (Guid)given["tokenId"]!, (bool)given["under"]!));
        var scene = body.GetProperty("value").GetProperty("scene");
        var water = scene.GetProperty("terrain")[0];
        Assert.Equal(("terrain.preset.deepWater", true), (water.GetProperty("catalogKey").GetString(), water.GetProperty("deep").GetBoolean()));
        var ape = scene.GetProperty("tokens")[0];
        Assert.Equal(("npc.ape", 2, true, 180, true), (ape.GetProperty("catalogKey").GetString(), ape.GetProperty("nameNumber").GetInt32(),
            ape.GetProperty("submerged").GetBoolean(), ape.GetProperty("airSeconds").GetInt32(), ape.GetProperty("movement").GetProperty("swims").GetBoolean()));
        var barrel = scene.GetProperty("tokens")[1].GetProperty("container");
        Assert.Equal(("barrel", 90), (barrel.GetProperty("look").GetString(), barrel.GetProperty("rotation").GetInt32()));
        var door = scene.GetProperty("doors")[0];
        Assert.Equal(("secret", true), (door.GetProperty("kind").GetString(), door.GetProperty("hidden").GetBoolean()));
        Assert.Equal(("[3,4]", "[1]"), (scene.GetProperty("seenFaintly").GetRawText(), scene.GetProperty("seenClearly").GetRawText()));
    }

    // A service of before sends none of it: nothing is under the water, and a container is a chest.
    [Fact]
    public async Task An_answer_without_them_is_read_as_before()
    {
        await using var host = await GatewayHost.Start();
        host.AnswerData("GetScene", """{"Scene":{"Terrain":[{"Name":"Water"}],"Tokens":[{"Name":"Box","Container":{"Opened":false,"Pile":false}}],"Doors":[{"Open":false}]}}""");

        var scene = (await host.Get($"/sessions/{Id}/scene")).GetProperty("scene");

        Assert.False(scene.GetProperty("terrain")[0].GetProperty("deep").GetBoolean());
        var box = scene.GetProperty("tokens")[0];
        Assert.Equal((false, JsonValueKind.Null), (box.GetProperty("submerged").GetBoolean(), box.GetProperty("airSeconds").ValueKind));
        Assert.Equal((JsonValueKind.Null, 0), (box.GetProperty("container").GetProperty("look").ValueKind, box.GetProperty("container").GetProperty("rotation").GetInt32()));
        Assert.Equal((JsonValueKind.Null, false), (scene.GetProperty("doors")[0].GetProperty("kind").ValueKind, scene.GetProperty("doors")[0].GetProperty("hidden").GetBoolean()));
    }

    [Theory]
    [InlineData("POST", "/sessions/{0}/scene/tokens", "AddSceneToken", "look", "barrel")]
    [InlineData("PUT", "/sessions/{0}/scene/tokens/{1}", "UpdateSceneToken", "look", "urn")]
    [InlineData("PUT", "/sessions/{0}/scene/doors", "PlaceSceneDoor", "kind", "portcullis")]
    public async Task What_the_GM_picks_goes_to_the_service(string method, string path, string rpc, string field, string value)
    {
        await using var host = await GatewayHost.Start();
        host.AnswerData(rpc, Scene);

        var (status, text, _) = await host.Send(new HttpMethod(method), string.Format(path, Id, Token), new Dictionary<string, object> { [field] = value });

        Assert.True(host.Given(rpc) is not null, $"{status} {text}");
        Assert.Equal(value, (string?)host.Given(rpc)![field]);
    }

    [Theory]
    [InlineData("POST", "/sessions/{0}/scene/tokens", "AddSceneToken", 0)]
    [InlineData("PUT", "/sessions/{0}/scene/tokens/{1}", "UpdateSceneToken", null)]
    public async Task How_a_container_is_turned_goes_to_the_service(string method, string path, string rpc, int? unsaid)
    {
        await using var host = await GatewayHost.Start();
        host.AnswerData(rpc, Scene);

        await host.Send(new HttpMethod(method), string.Format(path, Id, Token), new { rotation = 135 });
        Assert.Equal(135, (int?)host.Given(rpc)!["rotation"]);
        await host.Send(new HttpMethod(method), string.Format(path, Id, Token), new { look = "urn" });
        Assert.Equal(unsaid, (int?)host.Given(rpc)!["rotation"]);
    }

    [Fact]
    public async Task A_refusal_under_the_water_keeps_its_code_and_args()
    {
        await using var host = await GatewayHost.Start();
        host.Answer("SubmergeSceneToken", """
            {"IsSuccess":false,"Data":null,"Error":"Ape 2 is in the air","StatusCode":400,"ErrorCode":"water.in-air",
             "Args":{"creature":{"name":"Ape 2","catalogKey":"npc.ape","nameNumber":2}}}
            """);

        var (status, text, _) = await host.Send(HttpMethod.Put, $"/sessions/{Id}/scene/tokens/{Token}/submerged", new { under = true });

        Assert.Equal(400, status);
        Assert.Contains("water.in-air", text);
        Assert.Contains("npc.ape", text);
    }
}
