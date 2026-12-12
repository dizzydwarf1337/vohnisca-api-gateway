using System.Reflection;
using System.Text.Json;
using Application.Interfaces.RpcClients;
using Application.Queries.User.Campaign.Shop.ListShopGoods;
using Newtonsoft.Json;

namespace Tests;

public class ShopImageProjectionTests
{
    [Theory]
    [InlineData("https://media.example.test/items/sword.webp")]
    [InlineData(null)]
    public async Task Shop_image_survives_rpc_to_http_projection(string? imagePath)
    {
        var cardId = Guid.NewGuid();
        var rpcJson = JsonConvert.SerializeObject(new
        {
            goods = new[] { new { id = "good", refName = "Sword", imagePath, itemType = "gear", price = 100, effectivePrice = 100 } }
        });
        var payload = JsonConvert.DeserializeObject<ShopGoodsResponse>(rpcJson)!;
        var client = DispatchProxy.Create<ICampaignRpcClient, ShopReplayTests.RpcProxy>();
        ((ShopReplayTests.RpcProxy)(object)client).Call = (method, args) =>
        {
            Assert.Equal("ListShopGoods", method!.Name);
            Assert.Equal(cardId, args![0]);
            Assert.Equal("reader-token", args[1]);
            return Task.FromResult(RpcResult<ShopGoodsResponse>.Success(payload));
        };

        var response = await new ListShopGoodsQueryHandler(client).Handle(
            new ListShopGoodsQuery { CardId = cardId, Token = "reader-token" }, default);

        Assert.True(response.IsSuccess);
        var http = System.Text.Json.JsonSerializer.SerializeToElement(
            response.Value, new JsonSerializerOptions(JsonSerializerDefaults.Web));
        Assert.Equal(imagePath, http[0].GetProperty("imagePath").GetString());
        Assert.Equal("gear", http[0].GetProperty("itemType").GetString());
        Assert.Equal(100, http[0].GetProperty("effectivePrice").GetInt32());
    }

    [Fact]
    public void Older_rpc_responses_without_image_remain_compatible()
    {
        var good = JsonConvert.DeserializeObject<ShopGoodData>("""{"id":"good","price":100}""")!;
        Assert.Null(good.ImagePath);
        Assert.Equal(100, good.Price);
    }
}
