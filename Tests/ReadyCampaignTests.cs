namespace Tests;

public class ReadyCampaignTests
{
    [Fact]
    public async Task The_ready_adventure_is_asked_for_in_the_readers_language_under_the_presss_key()
    {
        await using var host = await GatewayHost.Start();
        host.Answer("CreateReadyCampaign", """{"campaign":{"id":"c","title":"Колокол Ольховки"}}""");
        var (status, text, body) = await host.Send(HttpMethod.Post, "/campaigns/ready?locale=ru", null, "55555555-5555-4555-8555-555555555555");
        Assert.True(status == 200, text);
        Assert.Equal("c", body.GetProperty("value").GetProperty("id").GetString());
        var asked = host.Given("CreateReadyCampaign")!;
        Assert.Equal(("ru", "55555555-5555-4555-8555-555555555555"), ((string?)asked["locale"], (string?)asked["idempotencyKey"]));
    }
}
