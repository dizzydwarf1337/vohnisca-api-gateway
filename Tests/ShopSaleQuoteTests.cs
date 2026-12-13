using System.Reflection;
using Application.Interfaces.RpcClients;
using Application.Queries.User.Campaign.Shop.GetShopSaleQuote;
using Newtonsoft.Json;

namespace Tests;

public class ShopSaleQuoteTests
{
    private static T Proxy<T>(Func<MethodInfo?, object?[]?, object?> call) where T : class
    {
        var proxy = DispatchProxy.Create<T, ShopReplayTests.RpcProxy>();
        ((ShopReplayTests.RpcProxy)(object)proxy).Call = call;
        return proxy;
    }

    [Theory]
    [InlineData("foreign-owner", 403)]
    [InlineData("foreign-campaign", 403)]
    [InlineData("legacy-only", 403)]
    [InlineData("asking", 403)]
    [InlineData("foreign-instance", 400)]
    [InlineData("wrong-catalog", 400)]
    [InlineData("equipped", 400)]
    [InlineData("unresolved", 400)]
    [InlineData("valid", 200)]
    public async Task Quote_checks_owned_campaign_inventory_before_asking_for_a_price(string scenario, int status)
    {
        var campaign = Guid.NewGuid(); var item = Guid.NewGuid(); var instance = Guid.NewGuid();
        var request = new GetShopSaleQuoteQuery { CardId = Guid.NewGuid(), CharacterId = Guid.NewGuid(), ItemRefId = item, InstanceId = instance, Token = "token" };
        var sheet = JsonConvert.DeserializeObject<CharacterSheetData>(JsonConvert.SerializeObject(new
        {
            access = scenario == "foreign-owner" ? "viewer" : "owner",
            campaign = new { campaignId = scenario == "legacy-only" ? campaign : Guid.NewGuid() },
            campaignMemberships = scenario == "legacy-only" ? [] : new[] {
                new { campaignId = scenario == "foreign-campaign" ? Guid.NewGuid() : campaign,
                    status = scenario == "asking" ? "asking" : "member" }
            },
            items = new[] { new {
                itemId = scenario == "wrong-catalog" ? Guid.NewGuid() : item,
                instanceId = scenario == "foreign-instance" ? Guid.NewGuid() : instance,
                isEquipped = scenario == "equipped", unresolved = scenario == "unresolved"
            } }
        }))!;
        var characters = Proxy<ICharacterRpcClient>((method, args) =>
        {
            Assert.Equal("GetCharacterById", method!.Name); Assert.Equal(request.CharacterId, args![0]);
            return Task.FromResult(RpcResult<CharacterSheetData>.Success(sheet));
        });
        var quoteRead = false;
        var campaigns = Proxy<ICampaignRpcClient>((method, args) =>
        {
            if (method!.Name == "GetCampaignCard")
                return Task.FromResult(RpcResult<CardResponse>.Success(new(JsonConvert.DeserializeObject<CampaignCardData>(JsonConvert.SerializeObject(new { campaignId = campaign.ToString(), kind = "shop" }))!)));
            Assert.Equal("GetShopSaleQuote", method.Name);
            Assert.Equal("valid", scenario); Assert.Equal(item, args![1]); quoteRead = true;
            return Task.FromResult(RpcResult<ShopSaleQuoteResponse>.Success(new(new(0, 0, 20, "workshop", null))));
        });
        var result = await new GetShopSaleQuoteQueryHandler(campaigns, characters).Handle(request, default);
        Assert.Equal(status, result.StatusCode);
        Assert.Equal(scenario == "valid", quoteRead);
        if (result.IsSuccess) { Assert.Equal(0, result.Value!.Price); Assert.Equal(20, result.Value.PackSize); }
    }
}
