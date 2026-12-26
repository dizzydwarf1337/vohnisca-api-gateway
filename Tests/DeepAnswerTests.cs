using System.Text.Json;

namespace Tests;

public class DeepAnswerTests
{
    private const string Campaign = "019b0000-0000-7000-8000-000000000001";

    // Wand of Wonder's own record is 30 levels deep, and a card holds it inside: over the 32 an answer may have by default.
    [Theory]
    [InlineData("GET", "cards", "ListCampaignCards")]
    [InlineData("POST", "item-cards", "CreateItemCard")]
    public async Task A_card_of_the_deepest_catalog_item_comes_through_whole(string http, string route, string method)
    {
        var record = """{"name":"the innermost"}""";
        for (var depth = 1; depth < 40; depth++) record = $$"""{"effects":{{record}}}""";
        var card = $$"""{"id":"{{Campaign}}","kind":"item","title":"Wand of Wonder","refData":{{record}}}""";
        await using var host = await GatewayHost.Start();
        host.Answer(method, http == "GET" ? $$"""{"items":[{{card}}]}""" : $$"""{"card":{{card}}}""");

        var (status, text, body) = await host.Send(new HttpMethod(http), $"/campaigns/{Campaign}/{route}", http == "GET" ? null : new { refId = Campaign, quantity = 1 });

        Assert.True(status == 200, $"{status} {text}");
        var value = body.GetProperty("value");
        var got = http == "GET" ? (value.ValueKind == JsonValueKind.Array ? value : value.GetProperty("items"))[0] : value;
        Assert.Equal(record, got.GetProperty("refData").GetRawText());
    }
}
