using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Tests;

// The user and auth services' answers to the browser, and the browser's commands to them.
public class UserServiceContractTests
{
    private const string Id = "11111111-1111-4111-8111-111111111111";
    private const string Other = "22222222-2222-4222-8222-222222222222";
    private const string Person = $$""" "id":"{{Other}}","userName":"Лира","profilePicturePath":"p.webp" """;

    public static TheoryData<string, string, string> Reads => new()
    {
        { "/user/settings", "GetSettings", """{"isPrivate":true,"hideOnline":true,"hideCampaigns":false,"hideStats":true,"friendRequests":"friendsOfFriends","notifyFriendRequests":true,"notifyFriendAccepted":false}""" },
        { "/user/search?search=li", "SearchUsers", $$"""[{ {{Person}},"relation":"requestReceived","canRequest":false,"requestId":"{{Id}}"}]""" },
        { $"/user/{Id}/stats", "GetUserStats", $$"""{"sessions":3,"sessionsAsGm":1,"sessionsAsPlayer":2,"minutes":540,"campaignsPlayed":2,"charactersPlayed":1,"diceRolled":90,"twenties":5,"ones":4,"fights":6,"friends":7,"firstPlayedAt":"2026-01-02T03:04:05Z","lastPlayedAt":"2026-05-02T03:04:05Z","months":[{"year":2026,"number":5,"sessions":1,"minutes":180}],"campaigns":[{"id":"{{Id}}","title":"Паром","sessions":2,"minutes":360,"lastPlayedAt":"2026-05-02T03:04:05Z"}]}""" },
        { $"/user/{Id}", "GetUser", $$"""{ {{Person}},"bio":"b","createdAt":"2026-01-02T03:04:05Z","isFriends":false,"isClosed":true,"relation":"requestSent","requestId":"{{Id}}","canRequest":true,"statsVisible":true,"isOnline":true,"lastSeen":"2026-05-02T03:04:05Z"}""" },
        { "/user/get-me", "GetMe", $$"""{ {{Person}},"email":"a@b.c","bio":"b","isPrivate":true,"createdAt":"2026-01-02T03:04:05Z","hasUnreadNotifications":true,"hasUnreadMessages":true,"friendsOnline":1,"friends":2,"pendingRequests":3,"unreadNotifications":4,"unreadMessages":5}""" },
        { "/user/blocked", "GetBlockedUsers", $$"""[{ {{Person}},"blockedAt":"2026-01-02T03:04:05Z"}]""" },
        { "/notifications?page=2&pageSize=5", "GetNotifications", $$"""{"page":2,"pageSize":5,"hasNextPage":true,"pagesCount":3,"items":[{"id":"{{Id}}","kind":"friendRequest","title":"t","content":"c","isRead":true,"createdAt":"2026-01-02T03:04:05Z","actor":{ {{Person}} } }]}""" },
        { "/chats", "GetChats", $$"""[{"id":"{{Id}}","with":{ {{Person}},"isOnline":true,"lastSeen":"2026-05-02T03:04:05Z"},"lastMessage":{{Message}},"unread":2,"canWrite":true}]""" },
        { $"/chats/{Id}/messages?before={Other}", "GetMessages", $$"""{"messages":[{{Message}}],"hasMore":true}""" },
    };

    private const string Message = $$"""{"id":"{{Id}}","chatId":"{{Id}}","senderId":"{{Other}}","content":"привет","sentAt":"2026-05-02T03:04:05Z","isDeleted":true,"isRead":true}""";

    [Theory, MemberData(nameof(Reads))]
    public async Task An_answer_reaches_the_browser_whole(string path, string method, string data)
    {
        await using var host = await GatewayHost.Start();
        host.AnswerData(method, data);
        var value = await host.Get(path);
        Assert.True(JsonNode.DeepEquals(JsonNode.Parse(data), JsonNode.Parse(value.GetRawText())), value.GetRawText());
    }

    [Theory]
    [InlineData("GET", "/user/settings", "GetSettings")]
    [InlineData("GET", "/user/get-me", "GetMe")]
    [InlineData("GET", "/user/blocked", "GetBlockedUsers")]
    [InlineData("GET", "/chats", "GetChats")]
    [InlineData("PUT", "/notifications/read-all", "MarkAllNotificationsAsRead")]
    public async Task A_method_without_parameters_is_asked_with_none(string verb, string path, string method)
    {
        await using var host = await GatewayHost.Start();
        await host.Send(new HttpMethod(verb), path);
        Assert.Contains(method, host.AskedBare);
    }

    [Fact]
    public async Task Lists_of_friends_and_requests_come_whole_and_carry_their_filters()
    {
        await using var host = await GatewayHost.Start();
        var friends = $$"""{"page":1,"pageSize":20,"hasNextPage":false,"pagesCount":1,"items":[{ {{Person}},"lastSeen":"2026-05-02T03:04:05Z","isOnline":true,"isAtTable":true,"table":"Паром"}]}""";
        var requests = $$"""{"page":1,"pageSize":20,"hasNextPage":false,"pagesCount":1,"items":[{"id":"{{Id}}","userId":"{{Other}}","userName":"Лира","profilePicturePath":"p","status":"Pending","sentAt":"2026-01-02T03:04:05Z","statusChangedAt":"2026-01-03T03:04:05Z"}]}""";
        host.AnswerData("GetFriends", friends);
        host.AnswerData("ReceivedFriendRequests", requests);
        host.AnswerData("SentFriendRequests", requests);

        var page = new { page = 1, pageSize = 20 };
        foreach (var (path, body, expected) in new (string, object, string)[]
                 { ("/friends", new { pagination = page, search = "li", onlyOnline = true }, friends), ("/friend-requests", new { pagination = page, onlyPending = true }, requests), ("/friend-requests/sent", new { pagination = page, onlyPending = true }, requests) })
        {
            var value = (await host.Send(HttpMethod.Post, path, body)).Body.GetProperty("value").GetRawText();
            Assert.True(JsonNode.DeepEquals(JsonNode.Parse(expected), JsonNode.Parse(value)), value);
        }
        Assert.Equal(("li", true), ((string?)host.Given("GetFriends")!["search"], (bool)host.Given("GetFriends")!["onlyOnline"]!));
        Assert.True((bool)host.Given("ReceivedFriendRequests")!["OnlyPending"]!);
        Assert.True((bool)host.Given("SentFriendRequests")!["OnlyPending"]!);
    }

    [Fact]
    public async Task Commands_go_to_their_methods_with_the_ids_of_the_route()
    {
        await using var host = await GatewayHost.Start();
        foreach (var method in new[] { "UpdateSettings", "BlockUser", "UnblockUser", "MarkNotificationAsRead", "MarkAllNotificationsAsRead", "ReadChat", "DeleteMessage" }) host.AnswerData(method, "{}");
        host.AnswerData("OpenChat", $$"""{"id":"{{Id}}","with":{ {{Person}},"isOnline":false},"unread":0,"canWrite":true}""");
        host.AnswerData("SendMessage", Message);

        foreach (var (verb, path, body, method, field, value) in new (HttpMethod, string, object?, string, string?, string?)[]
                 {
                     (HttpMethod.Put, "/user/settings", new { friendRequests = "nobody" }, "UpdateSettings", "friendRequests", "nobody"),
                     (HttpMethod.Put, $"/user/{Id}/block", null, "BlockUser", "id", Id),
                     (HttpMethod.Delete, $"/user/{Id}/block", null, "UnblockUser", "id", Id),
                     (HttpMethod.Put, $"/notifications/{Id}/read", null, "MarkNotificationAsRead", "notificationId", Id),
                     (HttpMethod.Put, "/notifications/read-all", null, "MarkAllNotificationsAsRead", null, null),
                     (HttpMethod.Put, $"/chats/with/{Other}", null, "OpenChat", "userId", Other),
                     (HttpMethod.Post, $"/chats/{Id}/messages", new { id = Other, content = "привет" }, "SendMessage", "chatId", Id),
                     (HttpMethod.Put, $"/chats/{Id}/read", null, "ReadChat", "chatId", Id),
                     (HttpMethod.Delete, $"/chats/messages/{Id}", null, "DeleteMessage", "id", Id),
                 })
        {
            var answer = await host.Send(verb, path, body);
            Assert.True(answer.Status == 200, $"{path}: {answer.Text}");
            var given = host.Given(method);
            Assert.NotNull(given);
            if (field is not null) Assert.Equal(value, (string?)given[field]);
        }
        Assert.False(host.Given("UpdateSettings")!.ContainsKey("isPrivate"));
        Assert.Equal((Other, "привет"), ((string?)host.Given("SendMessage")!["id"], (string?)host.Given("SendMessage")!["content"]));
    }

    [Fact]
    public async Task The_account_is_changed_in_the_auth_service_and_its_refusals_keep_their_codes()
    {
        await using var host = await GatewayHost.Start();
        host.Answer("ChangePassword", """{"accessToken":"a","refreshToken":"r","tokenType":"Bearer","expiresIn":60}""");
        host.Answer("ChangeEmail", """{"sent":true}""");
        host.Answer("DeleteAccount", """{"deleted":true}""");

        var password = await host.Send(HttpMethod.Put, "/user/password", new { currentPassword = "old", newPassword = "secret-2" });
        Assert.Equal(("a", "r"), (password.Body.GetProperty("value").GetProperty("accessToken").GetString(), password.Body.GetProperty("value").GetProperty("refreshToken").GetString()));
        Assert.Equal(200, (await host.Send(HttpMethod.Put, "/user/email", new { password = "p", newEmail = "a@b.c" })).Status);
        Assert.Equal("a@b.c", (string?)host.Given("ChangeEmail")!["newEmail"]);
        Assert.Equal(200, (await host.Send(HttpMethod.Post, "/user/delete", new { password = "p" })).Status);
        Assert.Equal("p", (string?)host.Given("DeleteAccount")!["password"]);

        foreach (var (code, status) in new[] { (-32006, 403), (-32007, 401), (-32000, 400), (-32602, 422), (-32601, 502) })
        {
            host.Refused["DeleteAccount"] = $$"""{"code":{{code}},"message":"No","data":{"errorCode":"auth.some"} }""";
            var refused = await host.Send(HttpMethod.Post, "/user/delete", new { password = "p" });
            Assert.Equal((status, "auth.some"), (refused.Status, refused.Body.GetProperty("errorCode").GetString()));
        }
    }
}
