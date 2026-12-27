using System.Text.Json;

namespace Tests;

public class ShopGoodPatchTests
{
    private const string Good = "019b0000-0000-7000-8000-000000000001";

    // Absent: leave as it is. Null: no limit. A number: that many are left (TRD-02).
    [Theory]
    [InlineData("""{"priceCoins":120}""", """{"priceCoins":120}""")]
    [InlineData("""{"stock":null}""", """{"stock":null}""")]
    [InlineData("""{"stock":3}""", """{"stock":3}""")]
    [InlineData("""{"sellPriceCoins":null}""", """{"sellPriceCoins":null}""")]
    [InlineData("""{"stock":0,"sellPriceCoins":5}""", """{"sellPriceCoins":5,"stock":0}""")]
    public async Task Only_what_the_client_sent_goes_to_the_campaigns(string sent, string expected)
    {
        await using var host = await GatewayHost.Start();
        host.Answer("UpdateShopGood", $$$"""{"shopGood":{"id":"{{{Good}}}"}}""");

        var (status, text, _) = await host.Send(HttpMethod.Put, $"/shop-goods/{Good}", JsonSerializer.Deserialize<JsonElement>(sent));

        Assert.True(status == 200, $"{status} {text}");
        var given = Assert.Single(host.Asked).Params;
        given.Remove("goodId");
        Assert.Equal(expected, given.ToJsonString());
    }
}
