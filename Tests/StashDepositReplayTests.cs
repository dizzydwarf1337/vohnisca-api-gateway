using System.Reflection;
using System.Text.Json;
using Application.Commands.User.Campaign.Stash.SubmitDeposit;
using Application.Interfaces.RpcClients;
using Newtonsoft.Json;

namespace Tests;

public class StashDepositReplayTests
{
    public class RpcProxy : DispatchProxy
    {
        public Func<MethodInfo?, object?[]?, object?> Call = null!;
        protected override object? Invoke(MethodInfo? method, object?[]? args) => Call(method, args);
    }
    private static T Proxy<T>(Func<MethodInfo?, object?[]?, object?> call) where T : class
    {
        var proxy = DispatchProxy.Create<T, RpcProxy>(); ((RpcProxy)(object)proxy).Call = call; return proxy;
    }
    private static SubmitDepositCommand Request() => new()
    {
        StashId = Guid.NewGuid(), CharacterId = Guid.NewGuid(), ItemRefId = Guid.NewGuid(), Quantity = 2,
        IdempotencyKey = Guid.NewGuid().ToString(), Token = "test-token",
    };

    [Theory]
    [InlineData("rejected")]
    [InlineData("completed")]
    [InlineData("failed")]
    public async Task Terminal_replay_does_not_require_the_original_item_to_still_exist(string status)
    {
        var old = JsonConvert.DeserializeObject<StashDepositData>($$"""{"id":"saved","status":"{{status}}","quantity":2}""")!;
        var campaigns = Proxy<ICampaignRpcClient>((method, _) =>
        {
            Assert.Equal("FindStashDeposit", method!.Name);
            return Task.FromResult(RpcResult<StashDepositResponse>.Success(new(old)));
        });
        var characters = Proxy<ICharacterRpcClient>((_, _) => throw new InvalidOperationException("Replay must not preflight the changed inventory"));
        var result = await new SubmitDepositCommandHandler(campaigns, characters).Handle(Request(), default);
        Assert.True(result.IsSuccess); Assert.Equal(old, result.Value);
    }

    [Fact]
    public async Task Conflicting_replay_does_not_fall_back_to_a_new_deposit()
    {
        var campaigns = Proxy<ICampaignRpcClient>((method, _) =>
        {
            Assert.Equal("FindStashDeposit", method!.Name);
            return Task.FromResult(RpcResult<StashDepositResponse>.Failure("Different payload", 409));
        });
        var characters = Proxy<ICharacterRpcClient>((_, _) => throw new InvalidOperationException("Must not retry a conflicting intent"));
        var result = await new SubmitDepositCommandHandler(campaigns, characters).Handle(Request(), default);
        Assert.False(result.IsSuccess); Assert.Equal(409, result.StatusCode);
    }

    [Fact]
    public void Json_body_cannot_spoof_user_route_or_idempotency_key()
    {
        var request = System.Text.Json.JsonSerializer.Deserialize<SubmitDepositCommand>("""
            {"userId":"aaaaaaaa-1111-4111-8111-111111111111","stashId":"aaaaaaaa-1111-4111-8111-111111111111","idempotencyKey":"body-key"}
            """, new JsonSerializerOptions(JsonSerializerDefaults.Web))!;
        Assert.Null(request.UserId); Assert.Null(request.IdempotencyKey); Assert.Equal(Guid.Empty, request.StashId);
    }
}
