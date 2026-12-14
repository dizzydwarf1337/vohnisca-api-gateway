using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using Application.Commands.User.Session.TakeCombatAction;
using Application.Interfaces.RpcClients;
using Infrastructure.RpcClients;
using Microsoft.Extensions.Configuration;

namespace Tests;

// Pact of the Blade: the weapon picked for the pact weapon goes to the session service as TakeCombatAction's Choice; an
// action without a pick sends none.
public class SummonContractTests
{
    [Fact]
    public async Task A_pact_weapon_sends_the_chosen_weapon()
    {
        var command = new TakeCombatActionCommand
        {
            SessionId = Guid.NewGuid(), TokenId = Guid.NewGuid(), Action = "pactBlade", Choice = "Longsword", Token = "verified-token",
        };

        var (method, request, headers) = await Sent(client => client.TakeCombatAction(command, "verified-token"));

        Assert.Equal("TakeCombatAction", method);
        Assert.Contains("Authorization: Bearer verified-token", headers);
        Assert.Equal(command.TokenId, request.GetProperty("tokenId").GetGuid());
        Assert.Equal("pactBlade", request.GetProperty("action").GetString());
        Assert.Equal("Longsword", request.GetProperty("choice").GetString());
        Assert.False(request.TryGetProperty("token", out _));
    }

    [Fact]
    public async Task An_action_without_a_pick_sends_no_choice()
    {
        var command = new TakeCombatActionCommand { SessionId = Guid.NewGuid(), TokenId = Guid.NewGuid(), Action = "dodge", Token = "verified-token" };

        var (_, request, _) = await Sent(client => client.TakeCombatAction(command, "verified-token"));

        Assert.Equal("dodge", request.GetProperty("action").GetString());
        Assert.False(request.TryGetProperty("choice", out _));
    }

    [Fact]
    public void Painted_darkness_keeps_its_effect_independently_of_the_name()
    {
        var effect = Relayed<ZoneEffectData>("""{"magicalDarkness":true}""");
        Assert.True(effect.GetProperty("magicalDarkness").GetBoolean());
    }

    [Fact]
    public void The_summon_and_pact_fields_reach_the_frontend()
    {
        var summoner = Guid.NewGuid();

        var character = Relayed<SessionCharacterData>($$"""{"id":"{{Guid.NewGuid()}}","pactBladeChoices":["Longsword","Shortbow"]}""");
        var effect = Relayed<SpellEffectData>("""{"summon":true}""");
        var token = Relayed<SceneTokenData>($$"""{"id":"{{Guid.NewGuid()}}","summonerCharacterId":"{{summoner}}"}""");
        var combatant = Relayed<CombatantData>($$"""{"tokenId":"{{Guid.NewGuid()}}","pactAttacksLeft":2}""");

        Assert.Equal(new string?[] { "Longsword", "Shortbow" }, character.GetProperty("pactBladeChoices").EnumerateArray().Select(x => x.GetString()));
        Assert.True(effect.GetProperty("summon").GetBoolean());
        Assert.Equal(summoner, token.GetProperty("summonerCharacterId").GetGuid());
        Assert.Equal(2, combatant.GetProperty("pactAttacksLeft").GetInt32());
    }

    [Fact]
    public void Without_them_the_service_reply_keeps_their_defaults()
    {
        Assert.Equal(JsonValueKind.Null, Relayed<SessionCharacterData>("{}").GetProperty("pactBladeChoices").ValueKind);
        Assert.False(Relayed<SpellEffectData>("{}").GetProperty("summon").GetBoolean());
        Assert.Equal(JsonValueKind.Null, Relayed<SceneTokenData>("{}").GetProperty("summonerCharacterId").ValueKind);
        Assert.Equal(0, Relayed<CombatantData>("{}").GetProperty("pactAttacksLeft").GetInt32());
    }

    // A service reply read as BaseRpcClient reads it (Newtonsoft), then written as the controllers write it (camelCase).
    private static JsonElement Relayed<T>(string serviceJson)
    {
        var data = Newtonsoft.Json.JsonConvert.DeserializeObject<T>(serviceJson)!;
        var web = JsonSerializer.Serialize(data, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
        return JsonDocument.Parse(web).RootElement.Clone();
    }

    // What the real client puts on the wire: the method, params.request and the headers; answered as the service does.
    private static async Task<(string Method, JsonElement Request, List<string> Headers)> Sent(
        Func<SessionRpcClient, Task<RpcResult<CombatResultData>>> call)
    {
        using var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["RpcServices:SessionService"] = $"http://{listener.LocalEndpoint}/"
        }).Build();
        var pending = call(new SessionRpcClient(config));
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));
        using var socket = await listener.AcceptTcpClientAsync(timeout.Token);
        var stream = socket.GetStream();
        using var reader = new StreamReader(stream, Encoding.UTF8, leaveOpen: true);
        var headers = new List<string>();
        while (await reader.ReadLineAsync(timeout.Token) is { Length: > 0 } line) headers.Add(line);
        var length = int.Parse(headers.Single(h => h.StartsWith("Content-Length:", StringComparison.OrdinalIgnoreCase)).Split(':')[1]);
        var body = new char[length];
        Assert.Equal(length, await reader.ReadBlockAsync(body, timeout.Token));
        using var json = JsonDocument.Parse(new string(body));
        var response = JsonSerializer.Serialize(new
        {
            jsonrpc = "2.0", id = json.RootElement.GetProperty("id"),
            result = new { IsSuccess = true, Data = new { Log = new[] { "done" } }, Error = (string?)null, StatusCode = 200 }
        });
        await stream.WriteAsync(Encoding.UTF8.GetBytes($"HTTP/1.1 200 OK\r\nContent-Type: application/json\r\nContent-Length: {Encoding.UTF8.GetByteCount(response)}\r\nConnection: close\r\n\r\n{response}"), timeout.Token);
        var result = await pending.WaitAsync(timeout.Token);
        Assert.True(result.IsSuccess);
        Assert.Equal("done", Assert.Single(result.Data!.Log));
        return (json.RootElement.GetProperty("method").GetString()!,
            json.RootElement.GetProperty("params").GetProperty("request").Clone(), headers);
    }
}
