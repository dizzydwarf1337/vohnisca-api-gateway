using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;
using Application.Commands.User.Session.AddScenePicture;
using Application.Interfaces.RpcClients;
using ImageMagick;
using static Tests.FeatureContractTests;

namespace Tests;

// Pictures laid on the table, its drawing and whether players may draw: what the browser sends reaches the session service as it
// was sent, and what the service says comes back whole.
public class TableDrawingContractTests
{
    private static readonly Guid Id = Guid.Parse("11111111-1111-4111-8111-111111111111");
    private static readonly Guid Picture = Guid.Parse("22222222-2222-4222-8222-222222222222");

    private const string Scene = """
        {"Scene":{"Name":"Cave","Pictures":[{"Id":"22222222-2222-4222-8222-222222222222","ImageUrl":"https://img/ship.webp","X":-3.5,"Y":0.25,"Width":4,"Height":2.75,"Hidden":true,"Rotation":37.5,"Locked":true}]}}
        """;

    private static MultipartFormDataContent Place() => new()
    {
        { new StringContent("-3.5"), "x" }, { new StringContent("0.25"), "y" }, { new StringContent("4"), "width" }, { new StringContent("2.75"), "height" },
    };

    private static async Task<(int Status, JsonElement Body)> Add(GatewayHost host, MultipartFormDataContent form)
    {
        using var answer = await host.Client.PostAsync($"/sessions/{Id}/scene/pictures", form);
        return ((int)answer.StatusCode, JsonDocument.Parse(await answer.Content.ReadAsStringAsync()).RootElement);
    }

    private static (double, double, double, double) PlaceOf(JsonObject given)
        => ((double)given["x"]!, (double)given["y"]!, (double)given["width"]!, (double)given["height"]!);

    [Fact]
    public async Task An_uploaded_picture_goes_with_its_place_and_comes_back_in_the_scene()
    {
        await using var host = await GatewayHost.Start();
        host.AnswerData("AddScenePicture", Scene);
        using var form = Place();
        using var image = new MagickImage(MagickColor.FromRgb(10, 20, 30), 32, 32);
        form.Add(new StringContent("true"), "hidden");
        form.Add(new ByteArrayContent(image.ToByteArray(MagickFormat.Png)) { Headers = { ContentType = new("image/png") } }, "file", "ship.png");

        var (status, body) = await Add(host, form);

        Assert.True(status == 200, body.ToString());
        var given = host.Given("AddScenePicture")!;
        Assert.Equal((-3.5, 0.25, 4, 2.75), PlaceOf(given));
        Assert.Equal((Id, true, "image/webp"), ((Guid)given["sessionId"]!, (bool)given["hidden"]!, (string?)given["imageContentType"]));
        Assert.NotEmpty(Convert.FromBase64String((string)given["image"]!));
        Assert.False(given.ContainsKey("libraryImageUrl"));
        var picture = Assert.Single(body.GetProperty("value").GetProperty("scene").GetProperty("pictures").EnumerateArray());
        Assert.Equal((Picture, "https://img/ship.webp", true), (picture.GetProperty("id").GetGuid(), picture.GetProperty("imageUrl").GetString(), picture.GetProperty("hidden").GetBoolean()));
        Assert.Equal((-3.5, 0.25, 4, 2.75), (picture.GetProperty("x").GetDouble(), picture.GetProperty("y").GetDouble(),
            picture.GetProperty("width").GetDouble(), picture.GetProperty("height").GetDouble()));
        Assert.Equal((37.5, true), (picture.GetProperty("rotation").GetDouble(), picture.GetProperty("locked").GetBoolean()));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task A_scene_without_a_map_goes_with_the_campaigns_card_it_is_made_from(bool ofCampaign)
    {
        await using var host = await GatewayHost.Start();
        host.AnswerData("SetScene", """{"Scene":{"Name":"Road","CardId":"22222222-2222-4222-8222-222222222222"}}""");
        using var form = new MultipartFormDataContent
        {
            { new StringContent("Road"), "name" }, { new StringContent("30"), "cols" }, { new StringContent("20"), "rows" }, { new StringContent("true"), "fog" },
        };
        if (ofCampaign)
        {
            form.Add(new StringContent(Picture.ToString()), "cardId");
            form.Add(new StringContent("true"), "fresh");
        }

        using var answer = await host.Client.PutAsync($"/sessions/{Id}/scene", form);

        var body = await answer.Content.ReadAsStringAsync();
        Assert.True((int)answer.StatusCode == 200, body);
        Assert.Equal(Picture, JsonDocument.Parse(body).RootElement.GetProperty("value").GetProperty("scene").GetProperty("cardId").GetGuid());
        var given = host.Given("SetScene")!;
        Assert.Equal(("Road", 30, ofCampaign ? Picture : null, ofCampaign), ((string?)given["name"], (int)given["cols"]!, (Guid?)given["cardId"], (bool)given["fresh"]!));
    }

    [Fact]
    public async Task A_scene_made_at_the_table_is_listed_by_its_name_and_returned_to()
    {
        await using var host = await GatewayHost.Start();
        host.AnswerData("ListLeftLevels", """{"Levels":[{"LevelId":"22222222-2222-4222-8222-222222222222","Name":"Ship","ImageUrl":"ship.webp"},{"LevelId":"11111111-1111-4111-8111-111111111111"}]}""");
        host.AnswerData("ReturnToScene", """{"Scene":{"Name":"Ship","OwnId":"22222222-2222-4222-8222-222222222222"}}""");

        var list = JsonDocument.Parse(await host.Client.GetStringAsync($"/sessions/{Id}/scene/left-levels")).RootElement.GetProperty("value").GetProperty("levels");
        Assert.Equal((Picture, "Ship", "ship.webp"), (list[0].GetProperty("levelId").GetGuid(), list[0].GetProperty("name").GetString(), list[0].GetProperty("imageUrl").GetString()));

        using var answer = await host.Client.PostAsJsonAsync($"/sessions/{Id}/scene/return", new { sceneId = Picture });

        var body = await answer.Content.ReadAsStringAsync();
        Assert.True((int)answer.StatusCode == 200, body);
        Assert.Equal(Picture, JsonDocument.Parse(body).RootElement.GetProperty("value").GetProperty("scene").GetProperty("ownId").GetGuid());
        var given = host.Given("ReturnToScene")!;
        Assert.Equal((Id, Picture), ((Guid)given["sessionId"]!, (Guid)given["sceneId"]!));
    }

    [Fact]
    public async Task A_scene_made_at_the_table_is_taken_off_the_list_by_its_id()
    {
        await using var host = await GatewayHost.Start();
        host.AnswerData("RemoveLeftScene", """{"Levels":[{"LevelId":"11111111-1111-4111-8111-111111111111"}]}""");

        var (status, text, body) = await host.Send(HttpMethod.Delete, $"/sessions/{Id}/scene/left-levels/{Picture}");

        Assert.True(status == 200, text);
        var given = host.Given("RemoveLeftScene")!;
        Assert.Equal((Id, Picture), ((Guid)given["sessionId"]!, (Guid)given["sceneId"]!));
        Assert.Equal(Id, Assert.Single(body.GetProperty("value").GetProperty("levels").EnumerateArray()).GetProperty("levelId").GetGuid());
    }

    [Fact]
    public async Task A_library_picture_goes_by_its_address()
    {
        await using var host = await GatewayHost.Start();
        host.AnswerData("AddScenePicture", Scene);
        host.AnswerData("ResolveImage", """{"Url":"https://img/library.webp"}""");
        using var form = Place();
        form.Add(new StringContent(Picture.ToString()), "imageId");

        var (status, body) = await Add(host, form);

        Assert.True(status == 200, body.ToString());
        var given = host.Given("AddScenePicture")!;
        Assert.Equal(("https://img/library.webp", false), ((string?)given["libraryImageUrl"], (bool)given["hidden"]!));
        Assert.False(given.ContainsKey("image"));
    }

    [Fact]
    public async Task Only_what_changed_of_a_picture_goes()
    {
        await using var host = await GatewayHost.Start();
        host.AnswerData("UpdateScenePicture", Scene);

        var (status, text, _) = await host.Send(HttpMethod.Put, $"/sessions/{Id}/scene/pictures/{Picture}", new { x = -0.5, hidden = false });

        Assert.True(status == 200, text);
        var given = host.Given("UpdateScenePicture")!;
        Assert.DoesNotContain(given, p => p.Key is "y" or "width" or "height" or "rotation" or "locked" or "front");
        Assert.Equal((Id, Picture, -0.5, false), ((Guid)given["sessionId"]!, (Guid)given["pictureId"]!, (double)given["x"]!, (bool)given["hidden"]!));

        await host.Send(HttpMethod.Put, $"/sessions/{Id}/scene/pictures/{Picture}", new { rotation = 45.5, locked = true, front = false });

        given = host.Given("UpdateScenePicture")!;
        Assert.Equal((45.5, true, false), ((double)given["rotation"]!, (bool)given["locked"]!, (bool)given["front"]!));
    }

    [Fact]
    public async Task A_picture_is_copied_by_its_id()
    {
        await using var host = await GatewayHost.Start();
        host.AnswerData("CopyScenePicture", Scene);

        var (status, text, body) = await host.Send(HttpMethod.Post, $"/sessions/{Id}/scene/pictures/{Picture}/copy");

        Assert.True(status == 200, text);
        var given = host.Given("CopyScenePicture")!;
        Assert.Equal((Id, Picture), ((Guid)given["sessionId"]!, (Guid)given["pictureId"]!));
        Assert.Equal(Picture, Assert.Single(body.GetProperty("value").GetProperty("scene").GetProperty("pictures").EnumerateArray()).GetProperty("id").GetGuid());
    }

    [Fact]
    public async Task A_picture_is_taken_off_by_its_id()
    {
        await using var host = await GatewayHost.Start();
        host.AnswerData("RemoveScenePicture", """{"Scene":{"Name":"Cave","Pictures":[]}}""");

        var (status, text, body) = await host.Send(HttpMethod.Delete, $"/sessions/{Id}/scene/pictures/{Picture}");

        Assert.True(status == 200, text);
        var given = host.Given("RemoveScenePicture")!;
        Assert.Equal((Id, Picture), ((Guid)given["sessionId"]!, (Guid)given["pictureId"]!));
        Assert.Empty(body.GetProperty("value").GetProperty("scene").GetProperty("pictures").EnumerateArray());
    }

    [Fact]
    public async Task Whether_players_may_draw_goes_to_the_service_and_back()
    {
        await using var host = await GatewayHost.Start();
        host.AnswerData("SetPlayersDraw", """{"PlayersDraw":true}""");

        var (status, text, body) = await host.Send(HttpMethod.Post, $"/sessions/{Id}/players-draw", new { on = true });

        Assert.True(status == 200, text);
        var given = host.Given("SetPlayersDraw")!;
        Assert.Equal((Id, true), ((Guid)given["sessionId"]!, (bool)given["on"]!));
        Assert.True(body.GetProperty("value").GetProperty("playersDraw").GetBoolean());
    }

    [Fact]
    public async Task The_drawing_comes_with_every_point()
    {
        await using var host = await GatewayHost.Start();
        host.AnswerData("GetDrawing", $$"""
            {"Strokes":[{"Id":"{{Picture}}","UserId":"{{Id}}","Color":"#ff0000","Width":0.15,"Points":[-1.25,0,3,204.5],"Hidden":true}]}
            """);

        var stroke = Assert.Single((await host.Get($"/sessions/{Id}/drawing")).GetProperty("strokes").EnumerateArray());

        Assert.Equal(Id, (Guid)host.Given("GetDrawing")!["sessionId"]!);
        Assert.Equal((Picture, Id, "#ff0000", 0.15, true), (stroke.GetProperty("id").GetGuid(), stroke.GetProperty("userId").GetGuid(),
            stroke.GetProperty("color").GetString(), stroke.GetProperty("width").GetDouble(), stroke.GetProperty("hidden").GetBoolean()));
        Assert.Equal([-1.25, 0, 3, 204.5], stroke.GetProperty("points").EnumerateArray().Select(p => p.GetDouble()));
    }

    [Fact]
    public void An_answer_of_a_service_without_them_is_read_as_before()
    {
        Assert.Equal(JsonValueKind.Null, Relayed<SceneData>("""{"name":"Cave"}""").GetProperty("pictures").ValueKind);
        Assert.False(Relayed<SessionData>("""{"status":"live"}""").GetProperty("playersDraw").GetBoolean());
    }

    [Theory]
    [InlineData("PUT", "/sessions/{0}/scene/pictures/{1}", "UpdateScenePicture", "picture.not-found", 404)]
    [InlineData("DELETE", "/sessions/{0}/scene/pictures/{1}", "RemoveScenePicture", "picture.not-found", 404)]
    [InlineData("POST", "/sessions/{0}/scene/pictures/{1}/copy", "CopyScenePicture", "picture.too-many", 400)]
    [InlineData("DELETE", "/sessions/{0}/scene/left-levels/{1}", "RemoveLeftScene", "scene.on-table", 409)]
    [InlineData("POST", "/sessions/{0}/players-draw", "SetPlayersDraw", "session.gm-changes-settings", 403)]
    [InlineData("GET", "/sessions/{0}/drawing", "GetDrawing", "session.not-at-table", 403)]
    public async Task A_refusal_keeps_its_code_and_status(string method, string path, string rpc, string code, int status)
    {
        await using var host = await GatewayHost.Start();
        host.Answer(rpc, Refusal(code, status));

        var (given, _, body) = await host.Send(new HttpMethod(method), string.Format(path, Id, Picture), method is "PUT" or "POST" ? new { } : null);

        Assert.Equal((status, code, "No"), (given, body.GetProperty("errorCode").GetString(), body.GetProperty("error").GetString()));
    }

    [Fact]
    public async Task A_picture_the_table_has_no_room_for_is_refused_as_the_service_says()
    {
        await using var host = await GatewayHost.Start();
        host.Answer("AddScenePicture", Refusal("picture.too-many", 400));
        using var form = Place();

        var (status, body) = await Add(host, form);

        Assert.Equal((400, "picture.too-many"), (status, body.GetProperty("errorCode").GetString()));
    }

    private static string Refusal(string code, int status) => $$"""{"IsSuccess":false,"Data":null,"Error":"No","StatusCode":{{status}},"ErrorCode":"{{code}}"}""";

    [Fact]
    public async Task The_key_of_a_repeat_goes_with_the_picture()
    {
        var (_, sent, headers, _) = await Sent(client => client.AddScenePicture(
            new AddScenePictureCommand { SessionId = Id, Width = 1, Height = 1, Token = "verified-token", IdempotencyKey = "the-key" }, "verified-token"),
            new { Scene = (object?)null });
        Assert.Contains("Idempotency-Key: the-key", headers);
        Assert.False(sent.TryGetProperty("token", out _) || sent.TryGetProperty("idempotencyKey", out _));
    }
}
