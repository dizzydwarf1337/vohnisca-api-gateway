using System.Reflection;
using Application.Commands.User.Campaign.Stash.RequestItemTake;
using Application.Commands.User.Campaign.Stash.SubmitDeposit;
using Application.Interfaces.RpcClients;
using Application.Queries.User.Campaign.Stash.CheckDeposit;
using Newtonsoft.Json;

namespace Tests;

public class StashSharingTests
{
    private static T Proxy<T>(Func<MethodInfo?, object?[]?, object?> call) where T : class
    {
        var proxy = DispatchProxy.Create<T, StashDepositReplayTests.RpcProxy>();
        ((StashDepositReplayTests.RpcProxy)(object)proxy).Call = call;
        return proxy;
    }

    private static RequestItemTakeCommand Take() => new()
    {
        CardId = Guid.NewGuid(), CharacterId = Guid.NewGuid(), IdempotencyKey = Guid.NewGuid().ToString(), Token = "test-token",
    };

    [Theory]
    [InlineData("pending")]
    [InlineData("processing")]
    [InlineData("completed")]
    [InlineData("failed")]
    [InlineData("rejected")]
    public async Task Take_replay_precedes_current_source_and_character_checks(string status)
    {
        var saved = JsonConvert.DeserializeObject<ItemRequestData>($$"""{"id":"original","status":"{{status}}"}""")!;
        var campaigns = Proxy<ICampaignRpcClient>((method, _) =>
        {
            Assert.Equal("FindItemTake", method!.Name);
            return Task.FromResult(RpcResult<ItemRequestResponse>.Success(new(saved)));
        });
        var characters = Proxy<ICharacterRpcClient>((_, _) => throw new Exception("A replay must not require the character to still exist"));
        var result = await new RequestItemTakeCommandHandler(campaigns, characters).Handle(Take(), default);
        Assert.True(result.IsSuccess); Assert.Equal(saved, result.Value);
    }

    [Fact]
    public async Task The_players_words_and_the_catalogs_key_pass_through()
    {
        await using var host = await GatewayHost.Start();
        host.Answer("FindItemTake", """{"itemRequest":null}""");
        host.AnswerData("GetCharacterById", """{"Access":"Owner"}""");
        host.Answer("RequestItemTake", """{"itemRequest":{"id":"r","itemName":"Torch","itemCatalogKey":"item.torch","status":"pending"} }""");
        var said = await host.Send(HttpMethod.Post, $"/stashes/{Guid.NewGuid()}/requests", new { characterId = Guid.NewGuid(), quantity = 2, note = "For the cave" }, Guid.NewGuid().ToString());
        Assert.True(said.Status == 200, said.Text);
        Assert.Equal("item.torch", said.Body.GetProperty("value").GetProperty("itemCatalogKey").GetString());
        Assert.Equal(("For the cave", 2), ((string?)host.Given("RequestItemTake")!["note"], (int)host.Given("RequestItemTake")!["quantity"]!));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("not-a-uuid")]
    public async Task Missing_or_invalid_key_is_explained_before_any_service_call(string? key)
    {
        var campaigns = Proxy<ICampaignRpcClient>((_, _) => throw new Exception("Invalid key must stop at the gateway"));
        var characters = Proxy<ICharacterRpcClient>((_, _) => throw new Exception("Invalid key must stop at the gateway"));
        var take = Take(); take.IdempotencyKey = key;
        var result = await new RequestItemTakeCommandHandler(campaigns, characters).Handle(take, default);
        Assert.Equal(422, result.StatusCode); Assert.Contains("Idempotency-Key", result.Error);
        var deposit = new SubmitDepositCommand { IdempotencyKey = key };
        var put = await new SubmitDepositCommandHandler(campaigns, characters).Handle(deposit, default);
        Assert.Equal(422, put.StatusCode); Assert.Contains("Idempotency-Key", put.Error);
    }

    [Fact]
    public async Task Conflicting_take_key_never_starts_another_transfer()
    {
        var campaigns = Proxy<ICampaignRpcClient>((method, _) =>
        {
            Assert.Equal("FindItemTake", method!.Name);
            return Task.FromResult(RpcResult<ItemRequestResponse>.Failure("Another intent", 409));
        });
        var characters = Proxy<ICharacterRpcClient>((_, _) => throw new Exception("No source preflight on conflict"));
        var result = await new RequestItemTakeCommandHandler(campaigns, characters).Handle(Take(), default);
        Assert.Equal(409, result.StatusCode);
    }

    [Fact]
    public async Task Checking_an_unknown_receipt_returns_null_without_submitting_it()
    {
        var campaigns = Proxy<ICampaignRpcClient>((method, _) =>
        {
            Assert.Equal("FindStashDeposit", method!.Name);
            return Task.FromResult(RpcResult<StashDepositResponse>.Success(new(null)));
        });
        var request = new CheckDepositQuery { StashId = Guid.NewGuid(), CharacterId = Guid.NewGuid(), ItemRefId = Guid.NewGuid(), Quantity = 1, IdempotencyKey = Guid.NewGuid().ToString() };
        var result = await new CheckDepositQueryHandler(campaigns).Handle(request, default);
        Assert.True(result.IsSuccess); Assert.Null(result.Value);
    }

    [Fact]
    public async Task Return_replay_does_not_need_the_old_holder_or_card()
    {
        var saved = JsonConvert.DeserializeObject<StashDepositData>("""{"id":"original-return","status":"completed"}""")!;
        var campaigns = Proxy<ICampaignRpcClient>((method, _) =>
        {
            Assert.Equal("FindItemReturn", method!.Name);
            return Task.FromResult(RpcResult<StashDepositResponse>.Success(new(saved)));
        });
        var characters = Proxy<ICharacterRpcClient>((_, _) => throw new Exception("No character lookup on return replay"));
        var request = new Application.Commands.User.Campaign.Card.ReturnItemCardToStash.ReturnItemCardToStashCommand
        { CardId = Guid.NewGuid(), IdempotencyKey = Guid.NewGuid().ToString(), Token = "test-token" };
        var handler = new Application.Commands.User.Campaign.Card.ReturnItemCardToStash.ReturnItemCardToStashCommandHandler(campaigns, characters);
        var result = await handler.Handle(request, default);
        Assert.True(result.IsSuccess); Assert.Equal(saved, result.Value);
    }
}
