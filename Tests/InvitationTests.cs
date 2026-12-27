namespace Tests;

// Invitations: what goes out before a login, and that a person is shown by name and picture alone.
public class InvitationTests
{
    private const string Campaign = "70a2ccc2-1013-4d2c-8b69-2782f0ade337", Person = "11111111-1111-4111-8111-111111111111";

    [Fact]
    public async Task A_link_is_looked_at_without_a_login_and_joined_only_with_one()
    {
        await using var host = await GatewayHost.Start();
        host.Answer("PreviewInvitation", """{"invitation":{"campaignTitle":"Vale","gmName":"Gm","campaignId":"secret"}}""");
        host.Client.DefaultRequestHeaders.Clear();

        var (status, text, body) = await host.Send(HttpMethod.Post, "/public/invitations/preview", new { key = "the-key" });
        Assert.True(status == 200, text);
        Assert.Equal("""{"campaignTitle":"Vale","gmName":"Gm"}""", body.GetProperty("value").GetRawText());
        Assert.Equal(401, (await host.Send(HttpMethod.Post, "/invitations/join", new { key = "the-key" })).Status);
        Assert.DoesNotContain(host.Asked, a => a.Method == "JoinByInvitation");
        Assert.DoesNotContain(host.Log, line => line.Text.Contains("the-key"));
    }

    [Fact]
    public async Task A_person_found_is_a_name_and_a_picture()
    {
        await using var host = await GatewayHost.Start();
        host.Answer("FindPeople", $$"""{"people":[{"id":"{{Person}}","name":"Boris","email":"boris@example.com"}]}""");
        host.AnswerData("GetUser", $$"""{"id":"{{Person}}","userName":"Boris","bio":"b","profilePicturePath":"/p.webp","createdAt":"2026-01-01T00:00:00Z","isFriends":false}""");
        var (_, text, _) = await host.Send(HttpMethod.Get, "/people?name=bor");
        Assert.Contains($$"""[{"id":"{{Person}}","name":"Boris","pictureUrl":"/p.webp"}]""", text);
        Assert.DoesNotContain("example.com", text);

        host.Refused["GetUser"] = """{"code":404,"message":"User not found"}""";
        Assert.Contains("\"pictureUrl\":null", (await host.Send(HttpMethod.Get, "/people?name=bor")).Text);
        host.Refused["FindPeople"] = """{"code":-32008,"message":"Too many","data":{"errorCode":"user.too-many-searches"}}""";
        Assert.Equal(429, (await host.Send(HttpMethod.Get, "/people?name=bor")).Status);
        host.Refused["FindPeople"] = """{"code":-32007,"message":"Unauthorized","data":{"errorCode":"common.unauthorized"}}""";
        Assert.Equal(401, (await host.Send(HttpMethod.Get, "/people?name=bor")).Status);
    }

    [Fact]
    public async Task The_template_goes_with_the_role()
    {
        await using var host = await GatewayHost.Start();
        host.Answer("UpdateMemberRole", """{"isSuccess":true}""");
        await host.Send(HttpMethod.Put, $"/campaigns/{Campaign}/members/{Person}/role", new { role = "co_master", template = "observer" });
        Assert.Equal("observer", (string?)host.Given("UpdateMemberRole")!["template"]);
        await host.Send(HttpMethod.Put, $"/campaigns/{Campaign}/members/{Person}/role", new { role = "co_master" });
        Assert.False(host.Given("UpdateMemberRole")!.ContainsKey("template"));
    }
}
