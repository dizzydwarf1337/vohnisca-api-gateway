using System.Text.Json;
using Application.Commands.User.Session.AddSceneDecor;
using Application.Interfaces.RpcClients;
using static Tests.FeatureContractTests;

namespace Tests;

// What decks out the map (columns, torches, trees): what the browser sends reaches the session service as it was sent, and what the
// service says comes back whole.
public class SceneDecorContractTests
{
    private static readonly Guid Id = Guid.Parse("11111111-1111-4111-8111-111111111111");
    private static readonly Guid Torch = Guid.Parse("22222222-2222-4222-8222-222222222222");

    private const string Scene = """
        {"Scene":{"Name":"Cave","Decor":[{"Id":"22222222-2222-4222-8222-222222222222","Look":"torch","Col":3,"Row":4,"Size":2,"Rotation":270,"Lit":true,"Hidden":true}]}}
        """;

    private static JsonElement DecorOf(JsonElement body) => body.GetProperty("value").GetProperty("scene").GetProperty("decor");

    [Fact]
    public async Task It_goes_with_all_that_was_said_of_it_and_comes_back_in_the_scene()
    {
        await using var host = await GatewayHost.Start();
        host.AnswerData("AddSceneDecor", Scene);

        var (status, text, body) = await host.Send(HttpMethod.Post, $"/sessions/{Id}/scene/decor", new { look = "torch", col = 3, row = 4, size = 2, rotation = 270, hidden = true });

        Assert.True(status == 200, text);
        var given = host.Given("AddSceneDecor")!;
        Assert.Equal((Id, "torch", 3, 4, 2, 270, true), ((Guid)given["sessionId"]!, (string?)given["look"], (int)given["col"]!, (int)given["row"]!, (int)given["size"]!,
            (int)given["rotation"]!, (bool)given["hidden"]!));
        Assert.Equal($$"""[{"id":"{{Torch}}","look":"torch","col":3,"row":4,"size":2,"rotation":270,"lit":true,"hidden":true}]""", DecorOf(body).GetRawText());
    }

    // The service then gives it the look's own size.
    [Fact]
    public async Task A_size_not_given_is_not_made_up()
    {
        await using var host = await GatewayHost.Start();
        host.AnswerData("AddSceneDecor", Scene);

        var (status, text, _) = await host.Send(HttpMethod.Post, $"/sessions/{Id}/scene/decor", new { look = "tree", col = 0, row = 0 });

        Assert.True(status == 200, text);
        var given = host.Given("AddSceneDecor")!;
        Assert.DoesNotContain(given, p => p.Key == "size" && p.Value is not null);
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
        Assert.DoesNotContain(given, p => p.Key is "row" or "size" or "rotation" or "hidden");
        Assert.Equal((Id, Torch, 0, false), ((Guid)given["sessionId"]!, (Guid)given["decorId"]!, (int)given["col"]!, (bool)given["lit"]!));
        Assert.Equal(Torch, Assert.Single(DecorOf(body).EnumerateArray()).GetProperty("id").GetGuid());

        await host.Send(HttpMethod.Put, $"/sessions/{Id}/scene/decor/{Torch}", new { row = 7, size = 6, rotation = 90, hidden = false });

        given = host.Given("UpdateSceneDecor")!;
        Assert.Equal((7, 6, 90, false), ((int)given["row"]!, (int)given["size"]!, (int)given["rotation"]!, (bool)given["hidden"]!));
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
    public async Task A_refusal_keeps_its_code_and_status(string method, string path, string rpc, string code, int status)
    {
        await using var host = await GatewayHost.Start();
        host.Answer(rpc, $$"""{"IsSuccess":false,"Data":null,"Error":"No","StatusCode":{{status}},"ErrorCode":"{{code}}"}""");

        var (given, _, body) = await host.Send(new HttpMethod(method), string.Format(path, Id, Torch), method == "DELETE" ? null : new { });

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
