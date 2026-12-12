using System.Reflection;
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
