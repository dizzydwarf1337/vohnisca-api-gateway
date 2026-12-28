using System.Reflection;
using System.Net;
using System.Net.Sockets;
using System.Text;
using Infrastructure.RpcClients;
using Microsoft.Extensions.Configuration;
using System.Text.Json;
using Application.Commands.User.Character.RestCharacter;
using Application.Interfaces.RpcClients;
using Newtonsoft.Json;
using JsonSerializer = System.Text.Json.JsonSerializer;

namespace Tests;

public class RestCharacterContractTests
{
    private static readonly JsonSerializerOptions Web = new(JsonSerializerDefaults.Web);

    [Fact]
    public void Body_cannot_authorize_rest_or_replace_the_route_and_operation()
    {
        var request = JsonSerializer.Deserialize<RestCharacterCommand>("""
            {"userId":"fef82243-8104-4ea6-942f-e582bb18cc83","characterId":"fef82243-8104-4ea6-942f-e582bb18cc83",
             "token":"untrusted","idempotencyKey":"fake","operationId":"fake","longRest":false,"expectedVersion":2}
            """, Web)!;
        Assert.Null(request.UserId);
        Assert.Null(request.Token);
        Assert.Null(request.IdempotencyKey);
        Assert.Equal(Guid.Empty, request.CharacterId);
        Assert.Throws<System.Text.Json.JsonException>(() => JsonSerializer.Deserialize<RestCharacterCommand>("{}", Web));
    }

    [Fact]
    public void Sheet_includes_the_version_needed_for_rest()
    {
        var sheet = JsonConvert.DeserializeObject<CharacterSheetData>("""{"version":12345678901}""")!;
        Assert.Equal(12345678901, JsonSerializer.SerializeToElement(sheet, Web).GetProperty("version").GetInt64());
    }

    public class CampaignProxy : DispatchProxy
    {
        public Guid Member { get; set; }
        public string Role { get; set; } = "player";

        protected override object Invoke(MethodInfo? method, object?[]? args)
        {
            Assert.Equal(nameof(ICampaignRpcClient.ListMembers), method!.Name);
            Assert.Equal("verified-token", args![1]);
            return Task.FromResult(RpcResult<MembersResponse>.Success(new([new(Member.ToString(), Role)])));
        }
    }

    [Theory]
    [InlineData("master", true, true)]
    [InlineData("player", true, false)]
    [InlineData("master", false, false)]
    public async Task Only_a_confirmed_master_can_rest_someone_elses_character(string role, bool sameUser, bool confirmed)
    {
        var campaign = Guid.NewGuid();
        var user = Guid.NewGuid();
        var client = DispatchProxy.Create<ICharacterRpcClient, CharacterProxy>();
        var campaigns = DispatchProxy.Create<ICampaignRpcClient, CampaignProxy>();
        var proxy = (CampaignProxy)campaigns;
        proxy.Role = role;
        proxy.Member = sameUser ? user : Guid.NewGuid();
        var request = new RestCharacterCommand
        {
            CharacterId = Guid.NewGuid(), IdempotencyKey = Guid.NewGuid().ToString(),
            Token = "verified-token", UserId = user, CampaignId = campaign, VerifiedMasterCampaignId = Guid.NewGuid(),
        };
        var handler = new RestCharacterCommandHandler(client, new RestCharacterCommandValidator(), campaigns);
        await handler.Handle(request, default);
        Assert.Equal(confirmed ? campaign : (Guid?)null, request.VerifiedMasterCampaignId);
    }

    [Theory]
    [InlineData(true, 200)]
    [InlineData(false, 423)]
    public async Task Rest_reads_unit_results_and_forwards_the_retry_key(bool success, int status)
    {
        using var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["RpcServices:CharacterService"] = $"http://{listener.LocalEndpoint}/"
        }).Build();
        var key = Guid.NewGuid().ToString();
        var request = new RestCharacterCommand { CharacterId = Guid.NewGuid(), IdempotencyKey = key };
        var pending = new CharacterRpcClient(config).RestCharacter(request, Guid.Parse(key), "test");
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
            result = new { IsSuccess = success, Data = new { }, Error = success ? null : "Rest at the table", StatusCode = status }
        });
        await stream.WriteAsync(Encoding.UTF8.GetBytes($"HTTP/1.1 200 OK\r\nContent-Type: application/json\r\nContent-Length: {Encoding.UTF8.GetByteCount(response)}\r\nConnection: close\r\n\r\n{response}"), timeout.Token);
        var result = await pending.WaitAsync(timeout.Token);
        Assert.Contains($"Idempotency-Key: {key}", headers);
        Assert.Equal(success, result.IsSuccess);
        Assert.Equal(status, result.StatusCode);
        if (!success) Assert.Equal("Rest at the table", result.Error);
    }

    public class CharacterProxy : DispatchProxy
    {
        public List<Guid> Calls { get; } = [];
        public int Status { get; set; } = 200;

        protected override object Invoke(MethodInfo? method, object?[]? args)
        {
            Assert.Equal(nameof(ICharacterRpcClient.RestCharacter), method!.Name);
            Assert.Equal("verified-token", args![2]);
            Calls.Add(Assert.IsType<Guid>(args[1]));
            return Task.FromResult(Status == 200 ? RpcResult<bool>.Success(true) : RpcResult<bool>.Failure("Unavailable", Status));
        }
    }

    [Theory]
    [InlineData(true, 200)]
    [InlineData(false, 200)]
    [InlineData(false, 403)]
    [InlineData(true, 409)]
    public async Task Repeats_send_the_same_operation_and_return_the_character_service_result(bool longRest, int status)
    {
        var client = DispatchProxy.Create<ICharacterRpcClient, CharacterProxy>();
        var proxy = (CharacterProxy)client;
        proxy.Status = status;
        var key = Guid.NewGuid();
        var request = new RestCharacterCommand
        {
            CharacterId = Guid.NewGuid(), IdempotencyKey = key.ToString(), Token = "verified-token",
            LongRest = longRest, HitDice = longRest ? null : [8, 8, 10], ExpectedVersion = 2,
        };
        var handler = new RestCharacterCommandHandler(client, new RestCharacterCommandValidator());
        for (var i = 0; i < 2; i++)
        {
            var response = await handler.Handle(request, default);
            Assert.Equal(status, response.StatusCode);
            Assert.Equal(status == 200, response.IsSuccess);
        }
        Assert.Equal(new[] { key, key }, proxy.Calls);
    }

    [Fact]
    public void Body_carries_what_the_rest_changes()
    {
        var (source, key, old, @new) = (Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
        var request = JsonSerializer.Deserialize<RestCharacterCommand>(
            $$"""{"longRest":true,"expectedVersion":2,"swaps":[{"sourceId":"{{source}}","key":"{{key}}","entityId":"{{@new}}","replaces":"{{old}}"}]}""", Web)!;
        Assert.Equal([new RestCharacterCommand.Swap(source, key, @new, old)], request.Swaps!);
    }

    [Fact]
    public async Task Invalid_key_version_and_dice_do_not_reach_the_character_service()
    {
        var client = DispatchProxy.Create<ICharacterRpcClient, CharacterProxy>();
        var handler = new RestCharacterCommandHandler(client, new RestCharacterCommandValidator());
        var request = new RestCharacterCommand { CharacterId = Guid.NewGuid() };
        Assert.Equal(422, (await handler.Handle(request, default)).StatusCode);
        request.IdempotencyKey = Guid.NewGuid().ToString();
        request.ExpectedVersion = -1;
        Assert.Equal(400, (await handler.Handle(request, default)).StatusCode);
        request.ExpectedVersion = 2;
        request.HitDice = [20];
        Assert.Equal(400, (await handler.Handle(request, default)).StatusCode);
        request.HitDice = [8];
        request.LongRest = true;
        Assert.Equal(400, (await handler.Handle(request, default)).StatusCode);
        Assert.Empty(((CharacterProxy)client).Calls);
    }
}
