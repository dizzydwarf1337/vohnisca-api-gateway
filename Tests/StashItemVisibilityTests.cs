using System.Text.Json;

namespace Tests;

public class StashItemVisibilityTests
{
    private const string Stash = "019b0000-0000-7000-8000-000000000001";
    private const string Item = "019b0000-0000-7000-8000-000000000002";

    [Fact]
    public async Task What_the_players_see_goes_to_the_campaigns_and_the_mark_comes_back()
    {
        await using var host = await GatewayHost.Start();
        host.Answer("SetStashItemsVisibility", $$$"""{"stash":{"id":"{{{Stash}}}","items":[{"id":"{{{Item}}}","kind":"item","openInStash":true},{"id":"{{{Stash}}}","kind":"item"}]}}""");

        var (status, text, body) = await host.Send(HttpMethod.Put, $"/stashes/{Stash}/items/visibility", new { itemIds = new[] { Item }, isOpen = true });

        Assert.True(status == 200, $"{status} {text}");
        var (method, given) = Assert.Single(host.Asked);
        Assert.Equal(("SetStashItemsVisibility", Stash, Item, true), (method, (string?)given["cardId"], (string?)given["itemIds"]![0], (bool)given["isOpen"]!));
        var items = body.GetProperty("value").GetProperty("items");
        Assert.True(items[0].GetProperty("openInStash").GetBoolean());
        Assert.Equal(JsonValueKind.Null, items[1].GetProperty("openInStash").ValueKind);
    }

    [Theory]
    [InlineData("""{"itemIds":["019b0000-0000-7000-8000-000000000002"]}""")]
    [InlineData("""{"itemIds":[],"isOpen":false}""")]
    [InlineData("""{"isOpen":false}""")]
    public async Task What_is_left_out_is_refused_and_hides_nothing(string given)
    {
        await using var host = await GatewayHost.Start();

        var (status, _, _) = await host.Send(HttpMethod.Put, $"/stashes/{Stash}/items/visibility", JsonSerializer.Deserialize<JsonElement>(given));

        Assert.Equal(400, status);
        Assert.Empty(host.Asked);
    }
}
