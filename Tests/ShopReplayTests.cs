using System.Reflection;
using Application.Commands.User.Campaign.Shop.BuyFromShop;
using Application.Commands.User.Campaign.Shop.SellPersonalItem;
using Application.Commands.User.Campaign.Shop.SellToShop;
using Application.Interfaces.RpcClients;
using Newtonsoft.Json;

namespace Tests;

public class ShopReplayTests
{
    private static readonly ShopPurchaseData Original = JsonConvert.DeserializeObject<ShopPurchaseData>("""
        {"id":"original","status":"completed","phase":"terminal","price":200,"quantity":1,"characterId":null,"stashId":"chest"}
        """)!;

    private static T Proxy<T>(Func<MethodInfo?, object?[]?, object?> call) where T : class
    {
        var proxy = DispatchProxy.Create<T, RpcProxy>();
        ((RpcProxy)(object)proxy).Call = call;
        return proxy;
    }

    private static ICharacterRpcClient UnavailableCharacter() => Proxy<ICharacterRpcClient>((_, _) => throw new InvalidOperationException("A replay must not read the current sheet"));
    private static ICampaignRpcClient SavedRequest() => Proxy<ICampaignRpcClient>((method, args) =>
    {
        Assert.Equal("FindShopRequest", method!.Name);
        Assert.Equal("QA102-key", args![3]);
        return Task.FromResult(RpcResult<FindShopPurchaseResponse>.Success(new(Original)));
    });

    [Fact]
    public async Task Completed_personal_sale_replays_before_its_exact_instance_is_looked_up()
    {
        var result = await new SellPersonalItemCommandHandler(SavedRequest(), UnavailableCharacter()).Handle(new()
        { CardId = Guid.NewGuid(), CharacterId = Guid.NewGuid(), ItemRefId = Guid.NewGuid(), InstanceId = Guid.NewGuid(), Token = "token", IdempotencyKey = "QA102-key" }, default);
        Assert.True(result.IsSuccess);
        Assert.Equal(Original, result.Value);
    }

    [Fact]
    public async Task Completed_card_sale_replays_before_the_deleted_card_is_read()
    {
        var result = await new SellToShopCommandHandler(SavedRequest(), UnavailableCharacter()).Handle(new()
        { CardId = Guid.NewGuid(), ItemCardId = Guid.NewGuid(), Token = "token", IdempotencyKey = "QA102-key" }, default);
        Assert.True(result.IsSuccess); Assert.Equal(Original, result.Value);
    }

    [Fact]
    public async Task Purchase_replays_without_requiring_current_character_access()
    {
        var result = await new BuyFromShopCommandHandler(SavedRequest(), UnavailableCharacter()).Handle(new()
        { CardId = Guid.NewGuid(), GoodId = Guid.NewGuid(), CharacterId = Guid.NewGuid(), Token = "token", IdempotencyKey = "QA102-key" }, default);
        Assert.True(result.IsSuccess); Assert.Equal(Original, result.Value);
    }

    [Fact]
    public async Task Changed_payload_conflict_is_returned_without_creating_another_sale()
    {
        var campaigns = Proxy<ICampaignRpcClient>((method, _) =>
        {
            Assert.Equal("FindShopRequest", method!.Name);
            return Task.FromResult(RpcResult<FindShopPurchaseResponse>.Failure("Different payload", 409));
        });
        var result = await new SellPersonalItemCommandHandler(campaigns, UnavailableCharacter()).Handle(new()
        { CardId = Guid.NewGuid(), CharacterId = Guid.NewGuid(), ItemRefId = Guid.NewGuid(), Token = "token", IdempotencyKey = "QA102-key" }, default);
        Assert.False(result.IsSuccess); Assert.Equal(409, result.StatusCode);
    }

    [Fact]
    public async Task New_personal_sale_still_checks_the_character_owner()
    {
        var campaigns = Proxy<ICampaignRpcClient>((method, _) =>
        {
            Assert.Equal("FindShopRequest", method!.Name);
            return Task.FromResult(RpcResult<FindShopPurchaseResponse>.Success(new(null)));
        });
        var characters = Proxy<ICharacterRpcClient>((method, _) =>
        {
            Assert.Equal("GetCharacterById", method!.Name);
            return Task.FromResult(RpcResult<CharacterSheetData>.Failure("Forbidden", 403));
        });
        var result = await new SellPersonalItemCommandHandler(campaigns, characters).Handle(new()
        { CardId = Guid.NewGuid(), CharacterId = Guid.NewGuid(), ItemRefId = Guid.NewGuid(), Token = "token", IdempotencyKey = "QA102-key" }, default);
        Assert.False(result.IsSuccess); Assert.Equal(403, result.StatusCode);
    }

    [Fact]
    public void Good_contract_preserves_pack_size_nullable_fallback_and_explicit_zero()
    {
        var good = JsonConvert.DeserializeObject<ShopGoodData>("""{"price":400,"sellPrice":null,"sellPriceOverride":0,"packSize":20}""")!;
        Assert.Null(good.SellPrice); Assert.Equal(0, good.SellPriceOverride); Assert.Equal(20, good.PackSize);
    }

    public class RpcProxy : DispatchProxy
    {
        public Func<MethodInfo?, object?[]?, object?> Call = null!;
        protected override object? Invoke(MethodInfo? method, object?[]? args) => Call(method, args);
    }
}
