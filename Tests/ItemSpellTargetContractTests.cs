using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using Application.Commands.User.Session.CastSpell;
using Application.Commands.User.Session.UseItemCapability;
using Application.Interfaces.RpcClients;
using Infrastructure.RpcClients;
using Microsoft.Extensions.Configuration;

namespace Tests;

// The points a spell is aimed at, as the session service receives them (stage 9: an item's by UseItemCapability, by
// the inventory row, aimed as a cast is): a wall cast from an item sends its second point (CompanionCol/Row) beside the
// first; Misty Step, cast or from an item, sends only where it lands (AimCol/Row).
public class ItemSpellTargetContractTests
{
    [Fact]
    public async Task An_items_wall_sends_both_of_its_points()
    {
        var command = new UseItemCapabilityCommand
        {
            SessionId = Guid.NewGuid(), CharacterId = Guid.NewGuid(), InstanceId = Guid.NewGuid(), CapabilityId = Guid.NewGuid(),
            AimCol = 4.5, AimRow = 7.5, CompanionCol = 9.5, CompanionRow = 7.5, DamageType = "fire", Token = "verified-token",
        };

        var (method, request, _) = await Sent(client => client.UseItemCapability(command, "verified-token"));

        Assert.Equal("UseItemCapability", method);
        Assert.Equal(command.CapabilityId, request.GetProperty("capabilityId").GetGuid());
        Assert.Equal((4.5, 7.5), (request.GetProperty("aimCol").GetDouble(), request.GetProperty("aimRow").GetDouble()));
        Assert.Equal((9.5, 7.5), (request.GetProperty("companionCol").GetDouble(), request.GetProperty("companionRow").GetDouble()));
        Assert.Equal("fire", request.GetProperty("damageType").GetString());
    }

    [Fact]
    public async Task Misty_step_cast_sends_only_where_it_lands()
    {
        var command = new CastSpellCommand
        {
            SessionId = Guid.NewGuid(), CharacterId = Guid.NewGuid(), SpellId = Guid.NewGuid(), SlotLevel = 2,
            AimCol = 10.5, AimRow = 2.5, Token = "verified-token",
        };

        var (method, request, _) = await Sent(client => client.CastSpell(command, "verified-token"));

        Assert.Equal("CastSpell", method);
        Assert.Equal((10.5, 2.5), (request.GetProperty("aimCol").GetDouble(), request.GetProperty("aimRow").GetDouble()));
        Assert.False(request.TryGetProperty("companionCol", out _));
        Assert.False(request.TryGetProperty("companionRow", out _));
    }

    [Fact]
    public async Task Misty_step_from_an_item_sends_only_where_it_lands()
    {
        var command = new UseItemCapabilityCommand
        {
            SessionId = Guid.NewGuid(), CharacterId = Guid.NewGuid(), InstanceId = Guid.NewGuid(), CapabilityId = Guid.NewGuid(),
            AimCol = 10.5, AimRow = 2.5, Token = "verified-token",
        };

        var (method, request, headers) = await Sent(client => client.UseItemCapability(command, "verified-token"));

        Assert.Equal("UseItemCapability", method);
        Assert.Contains("Authorization: Bearer verified-token", headers);
        Assert.Equal(command.InstanceId, request.GetProperty("instanceId").GetGuid());
        Assert.False(request.TryGetProperty("token", out _));
        Assert.Equal((10.5, 2.5), (request.GetProperty("aimCol").GetDouble(), request.GetProperty("aimRow").GetDouble()));
        Assert.False(request.TryGetProperty("companionCol", out _));
        Assert.False(request.TryGetProperty("companionRow", out _));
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
