namespace Tests;

// Notifications come through as the user service said them, and a letter's link works without a login.
public class NotificationTests
{
    private const string Row = """{"id":"11111111-1111-4111-8111-111111111111","kind":"campaign","title":"t","content":"c","isRead":false,"createdAt":"2026-12-26T23:54:11.795935Z","actor":null,"subjectId":null,"args":null,"code":"session.moved","eventArgs":{"startsAt":"2027-01-05T18:00:00+02:00","Mixed_Name":1,"names":["a",null]},"link":"/campaigns/x/view","campaignId":"22222222-2222-4222-8222-222222222222","count":5}""";

    [Fact]
    public async Task The_args_and_the_moments_are_handed_on_untouched()
    {
        await using var host = await GatewayHost.Start();
        host.AnswerData("GetNotifications", $$"""{"page":1,"pageSize":20,"hasNextPage":false,"pagesCount":1,"items":[{{Row}}]}""");
        var (status, text, body) = await host.Send(HttpMethod.Get, "/notifications");
        Assert.True(status == 200, text);
        Assert.Equal(Row, body.GetProperty("value").GetProperty("items")[0].GetRawText());
    }

    [Fact]
    public async Task The_settings_by_kind_are_read_and_changed()
    {
        const string settings = """{"mailEnabled":true,"kinds":[{"code":"session.moved","site":true,"mail":null}]}""";
        await using var host = await GatewayHost.Start();
        host.AnswerData("GetNotificationSettings", settings);
        host.AnswerData("SetNotificationSettings", settings);
        Assert.Equal(settings, (await host.Get("/notifications/settings")).GetRawText());
        Assert.Contains("GetNotificationSettings", host.AskedBare);

        var (status, text, body) = await host.Send(HttpMethod.Put, "/notifications/settings", new { mailEnabled = false });
        Assert.True(status == 200, text);
        Assert.Equal(settings, body.GetProperty("value").GetRawText());
        Assert.Equal("""{"mailEnabled":false}""", host.Given("SetNotificationSettings")!.ToJsonString());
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
