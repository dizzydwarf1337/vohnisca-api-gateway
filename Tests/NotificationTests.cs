namespace Tests;

// Notifications come through as the user service said them, and a letter's link works without a login.
public class NotificationTests
{
    private const string Row = """{"Id":"11111111-1111-4111-8111-111111111111","Code":"session.moved","Args":{"startsAt":"2027-01-05T18:00:00Z","Mixed_Name":1},"Link":"/campaigns/x/view","CampaignId":null,"ActorId":null,"Count":5,"CreatedAt":"2026-12-26T23:54:11.795935Z","ReadAt":null}""";

    [Fact]
    public async Task The_args_and_the_moments_are_handed_on_untouched()
    {
        await using var host = await GatewayHost.Start();
        host.AnswerData("ListMyNotifications", $$"""{"Page":1,"PageSize":20,"HasNextPage":false,"PagesCount":1,"Items":[{{Row}}]}""");
        var (status, text, _) = await host.Send(HttpMethod.Get, "/notifications?unreadOnly=true");
        Assert.True(status == 200, text);
        Assert.Contains("""args":{"startsAt":"2027-01-05T18:00:00Z","Mixed_Name":1}""", text);
        Assert.Contains("2026-12-26T23:54:11.795935Z", text);

        host.AnswerData("MarkRead", "{}");
        Assert.Equal(200, (await host.Send(HttpMethod.Post, "/notifications/read", new { all = true, seenAt = "2026-12-26T23:54:11.795935Z" })).Status);
        Assert.Contains("2026-12-26T23:54:11.795935Z", host.Asked.Last(a => a.Method == "MarkRead").ToString());
    }

    [Fact]
    public async Task Letters_are_refused_without_a_login_and_by_the_key_alone()
    {
        await using var host = await GatewayHost.Start();
        host.AnswerData("UnsubscribeFromMail", "{}");
        host.Client.DefaultRequestHeaders.Clear();
        var (status, text, _) = await host.Send(HttpMethod.Post, "/notifications/unsubscribe", new { key = "the-key" });
        Assert.True(status == 200, text);
        Assert.Equal(401, (await host.Send(HttpMethod.Get, "/notifications")).Status);
        Assert.DoesNotContain(host.Log, line => line.Text.Contains("the-key"));
    }
}
