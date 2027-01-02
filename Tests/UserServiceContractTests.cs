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
        { "/user/settings", "GetSettings", """{"isPrivate":true,"hideOnline":true,"hideCampaigns":false,"hideStats":true,"friendRequests":"friendsOfFriends","notifyFriendRequests":true,"notifyFriendAccepted":false,"locale":"ru","timeZone":"Europe/Warsaw","notifySessions":true,"mailSessions":false,"mailReminders":true,"reminderLeads":[60,1440]}""" },
        { "/user/search?search=li", "SearchUsers", $$"""[{ {{Person}},"relation":"requestReceived","canRequest":false,"requestId":"{{Id}}"}]""" },
        { $"/user/{Id}/stats", "GetUserStats", $$"""{"sessions":3,"sessionsAsGm":1,"sessionsAsPlayer":2,"minutes":540,"campaignsPlayed":2,"charactersPlayed":1,"diceRolled":90,"twenties":5,"ones":4,"fights":6,"friends":7,"firstPlayedAt":"2026-01-02T03:04:05Z","lastPlayedAt":"2026-05-02T03:04:05Z","months":[{"year":2026,"number":5,"sessions":1,"minutes":180}],"campaigns":[{"id":"{{Id}}","title":"Паром","sessions":2,"minutes":360,"lastPlayedAt":"2026-05-02T03:04:05Z"}]}""" },
        { $"/user/{Id}", "GetUser", $$"""{ {{Person}},"bio":"b","createdAt":"2026-01-02T03:04:05Z","isFriends":false,"isClosed":true,"relation":"requestSent","requestId":"{{Id}}","canRequest":true,"statsVisible":true,"isOnline":true,"lastSeen":"2026-05-02T03:04:05Z","ratings":{"gm":{"up":3,"down":1,"score":2,"myVote":-1,"canVote":true},"player":null} }""" },
        { "/user/get-me", "GetMe", $$"""{ {{Person}},"email":"a@b.c","bio":"b","isPrivate":true,"createdAt":"2026-01-02T03:04:05Z","hasUnreadNotifications":true,"hasUnreadMessages":true,"friendsOnline":1,"friends":2,"pendingRequests":3,"unreadNotifications":4,"unreadMessages":5,"ratings":{"gm":{"up":3,"down":1,"score":2,"myVote":0,"canVote":false},"player":{"up":0,"down":0,"score":0,"myVote":0,"canVote":false} } }""" },
        { "/user/blocked", "GetBlockedUsers", $$"""[{ {{Person}},"blockedAt":"2026-01-02T03:04:05Z"}]""" },
        { "/notifications?page=2&pageSize=5", "GetNotifications", $$"""{"page":2,"pageSize":5,"hasNextPage":true,"pagesCount":3,"items":[{"id":"{{Id}}","kind":"friendRequest","title":"t","content":"c","isRead":true,"createdAt":"2026-01-02T03:04:05Z","actor":{ {{Person}} },"subjectId":"{{Id}}","args":{"campaign":"Паром","startsAt":"2026-01-02T03:04:05Z"},"code":null,"eventArgs":null,"link":null,"campaignId":null,"count":1 }]}""" },
        { "/schedule?from=2026-05-01T00:00:00Z&to=2026-06-01T00:00:00Z", "GetSchedule", $$"""{"campaigns":[{"id":"{{Id}}","title":"Паром","canPlan":true,"people":[{{Player}}]}],"sessions":[{{Session}}],"polls":[{{Poll}}],"busy":[{"id":"{{Id}}","from":"2026-05-02T18:00:00Z","to":"2026-05-03T18:00:00Z","note":"n"}]}""" },
        { $"/schedule/upcoming?campaignId={Id}&take=2", "GetUpcomingSessions", $"[{Session}]" },
        { $"/schedule/sessions/{Id}", "GetPlannedSession", Session },
        { $"/schedule/polls/{Id}", "GetSessionPoll", Poll },
        { $"/schedule/campaigns/{Id}/availability?from=2026-05-01T00:00:00Z&to=2026-06-01T00:00:00Z", "GetPartyAvailability", $$"""[{"userId":"{{Id}}","role":"master","busy":[{"from":"2026-05-02T18:00:00Z","to":"2026-05-03T18:00:00Z"}]}]""" },
        { "/schedule/calendar-key", "GetCalendarKey", "\"abc\"" },
        { "/chats", "GetChats", $$"""[{"id":"{{Id}}","with":{ {{Person}},"isOnline":true,"lastSeen":"2026-05-02T03:04:05Z"},"lastMessage":{{Message}},"unread":2,"canWrite":true}]""" },
        { $"/chats/{Id}/messages?before={Other}", "GetMessages", $$"""{"messages":[{{Message}}],"hasMore":true}""" },
    };

    private const string Player = $$"""{ {{Person}},"role":"player","plays":true}""";
    private const string Session = $$"""{"id":"{{Id}}","campaignId":"{{Other}}","campaign":"Паром","title":"t","notes":"n","place":"p","startsAt":"2026-05-02T18:00:00Z","minutes":240,"timeZone":"Europe/Warsaw","minPlayers":3,"answerHours":48,"answerBy":"2026-04-30T18:00:00Z","state":"cancelled","cancelReason":"r","series":{"id":"{{Id}}","repeat":"weekly","every":2,"days":["friday"],"until":"2026-06-01","count":5,"stopped":true},"plannedBy":"{{Other}}","canPlan":true,"canCancel":true,"canRemind":true,"myAnswer":"maybe","myComment":"c","answers":[{"person":{{Player}},"answer":"going","comment":"c","answeredAt":"2026-04-02T03:04:05Z"}],"nudgedAt":"2026-04-02T03:04:05Z","planId":"{{Other}}"}""";
    private const string Poll = $$"""{"id":"{{Id}}","campaignId":"{{Other}}","campaign":"Паром","title":"t","notes":"n","minutes":240,"timeZone":"UTC","createdAt":"2026-04-02T03:04:05Z","closesAt":"2026-04-03T03:04:05Z","takesVotes":true,"state":"open","sessionId":"{{Id}}","startedBy":"{{Other}}","canSettle":true,"canDrop":true,"people":[{{Player}}],"options":[{"id":"{{Id}}","startsAt":"2026-05-02T18:00:00Z","votes":[{"userId":"{{Other}}","vote":"ifNeeded"}]}]}""";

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
    [InlineData("GET", "/schedule/calendar-key", "GetCalendarKey")]
    [InlineData("PUT", "/schedule/calendar-key", "RenewCalendarKey")]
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
    public async Task The_schedule_is_changed_by_what_the_browser_sent()
    {
        await using var host = await GatewayHost.Start();
        foreach (var method in new[] { "ChangeSession", "SetSessionPlan", "CancelSession", "RestoreSession", "AnswerSession", "VotePoll", "DropPoll", "DeleteBusyTime" }) host.AnswerData(method, "{}");
        foreach (var method in new[] { "PlanSession", "StartPoll", "SettlePoll", "AddBusyTime" }) host.AnswerData(method, $"\"{Other}\"");
        host.AnswerData("NudgeSession", "2");

        const string at = "2026-05-02T18:00:00+02:00";
        var plan = new { campaignId = Id, title = "t", startsAt = at, timeZone = "Europe/Warsaw", minutes = 240, minPlayers = 3, answerHours = 48, repeat = new { kind = "weekly", every = 2, days = new[] { "friday" }, until = "2026-06-01" }, planId = Other };
        foreach (var (verb, path, body, method, sent) in new (HttpMethod, string, object?, string, string)[]
                 {
                     (HttpMethod.Post, "/schedule/sessions", plan, "PlanSession", $$$"""{"campaignId":"{{{Id}}}","title":"t","minutes":240,"minPlayers":3,"answerHours":48,"timeZone":"Europe/Warsaw","planId":"{{{Other}}}"}"""),
                     (HttpMethod.Put, $"/schedule/sessions/{Id}", new { title = "t", startsAt = at, timeZone = "UTC", minutes = 60, following = true }, "ChangeSession", $$"""{"id":"{{Id}}","title":"t","minutes":60,"following":true}"""),
                     (HttpMethod.Put, $"/schedule/sessions/{Id}/plan", new { planId = Other }, "SetSessionPlan", $$"""{"id":"{{Id}}","planId":"{{Other}}"}"""),
                     (HttpMethod.Put, $"/schedule/sessions/{Id}/cancel", new { reason = "r", following = true }, "CancelSession", $$"""{"id":"{{Id}}","reason":"r","following":true}"""),
                     (HttpMethod.Put, $"/schedule/sessions/{Id}/restore", null, "RestoreSession", $$"""{"id":"{{Id}}"}"""),
                     (HttpMethod.Put, $"/schedule/sessions/{Id}/answer", new { answer = "notGoing", comment = "c" }, "AnswerSession", $$"""{"id":"{{Id}}","answer":"notGoing","comment":"c","following":false}"""),
                     (HttpMethod.Post, $"/schedule/sessions/{Id}/nudge", null, "NudgeSession", $$"""{"id":"{{Id}}"}"""),
                     (HttpMethod.Post, "/schedule/polls", new { campaignId = Id, minutes = 60, timeZone = "UTC", times = new[] { at } }, "StartPoll", $$"""{"campaignId":"{{Id}}","minutes":60}"""),
                     (HttpMethod.Put, $"/schedule/polls/{Id}/votes", new { votes = new[] { new { optionId = Other, kind = "yes" } } }, "VotePoll", $$"""{"id":"{{Id}}"}"""),
                     (HttpMethod.Put, $"/schedule/polls/{Id}/settle", new { optionId = Other, place = "p" }, "SettlePoll", $$"""{"id":"{{Id}}","optionId":"{{Other}}","place":"p"}"""),
                     (HttpMethod.Delete, $"/schedule/polls/{Id}", null, "DropPoll", $$"""{"id":"{{Id}}"}"""),
                     (HttpMethod.Post, "/schedule/busy", new { from = at, to = at, note = "n" }, "AddBusyTime", """{"note":"n"}"""),
                     (HttpMethod.Delete, $"/schedule/busy/{Id}", null, "DeleteBusyTime", $$"""{"id":"{{Id}}"}"""),
                 })
        {
            var answer = await host.Send(verb, path, body);
            Assert.True(answer.Status == 200, $"{path}: {answer.Text}");
            var given = host.Given(method)!;
            foreach (var (name, value) in JsonNode.Parse(sent)!.AsObject())
                Assert.True(JsonNode.DeepEquals(value, given[name]), $"{method}.{name}: {given.ToJsonString()}");
        }
        var planned = host.Given("PlanSession")!;
        Assert.Equal(DateTimeOffset.Parse(at), (DateTimeOffset)planned["startsAt"]!);
        // What a record holds goes by its own names: the service reads them in any case.
        var repeat = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(planned["repeat"]!.ToJsonString())!.ToDictionary(p => p.Key.ToLowerInvariant(), p => p.Value.ToString());
        Assert.Equal(("weekly", "2", "2026-06-01"), (repeat["kind"], repeat["every"], repeat["until"]));
    }

    [Fact]
    public async Task A_plan_taken_off_a_session_is_sent_as_none()
    {
        await using var host = await GatewayHost.Start();
        host.AnswerData("SetSessionPlan", "{}");
        var answer = await host.Send(HttpMethod.Put, $"/schedule/sessions/{Id}/plan", new { planId = (string?)null });
        Assert.True(answer.Status == 200, answer.Text);
        var given = host.Given("SetSessionPlan")!;
        Assert.Equal(Id, (string?)given["id"]);
        Assert.False(given.ContainsKey("planId"));
    }

    [Fact]
    public async Task A_calendar_is_a_file_by_its_key_without_a_token()
    {
        await using var host = await GatewayHost.Start();
        host.AnswerData("GetCalendar", "\"BEGIN:VCALENDAR\\r\\n\"");
        using var anonymous = host.Anonymous();
        using var file = await anonymous.GetAsync("/public/calendar/abc.ics");
        Assert.Equal(("text/calendar", "BEGIN:VCALENDAR\r\n"), (file.Content.Headers.ContentType!.MediaType, await file.Content.ReadAsStringAsync()));
        Assert.Equal("abc", (string?)host.Given("GetCalendar")!["key"]);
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

    [Fact]
    public async Task The_sites_language_goes_with_what_a_letter_is_sent_for()
    {
        await using var host = await GatewayHost.Start();
        host.Answer("SignUp", "{}");
        host.Answer("ChangeEmail", """{"sent":true}""");
        // The query says it, as everywhere: a language in the body is none.
        var person = new { email = "a@b.c", password = "secret-2", passwordConfirmation = "secret-2", name = "Лира", newEmail = "a@b.c", locale = "en" };

        foreach (var (query, sent) in new[] { ("?locale=ru", "ru"), ("?locale=en", "en"), ("?locale=pl", "pl"), ("", null), ("?locale=it", (string?)null) })
            foreach (var (verb, path, method) in new[] { (HttpMethod.Post, "/public/auth/sign-up", "SignUp"), (HttpMethod.Put, "/user/email", "ChangeEmail") })
            {
                var (status, text, _) = await host.Send(verb, path + query, person);
                Assert.True(status == 200, text);
                Assert.Equal((path, query, sent), (path, query, (string?)host.Given(method)!["locale"]));
            }
    }

    // A client is signed out by a refused renewal alone: a 5xx is a service that didn't answer, not a refusal.
    [Theory]
    [InlineData(-32004, "auth.invalid-refresh-token", 400)]
    [InlineData(-32005, "auth.refresh-token-expired", 400)]
    [InlineData(-32000, "common.unexpected", 502)]
    [InlineData(-32601, "common.invalid-request", 502)]
    public async Task A_refused_renewal_differs_from_a_failed_one(int code, string error, int status)
    {
        await using var host = await GatewayHost.Start();
        host.Refused["Refresh"] = $$$"""{"code":{{{code}}},"message":"No","data":{"errorCode":"{{{error}}}"}}""";
        var refused = await host.Send(HttpMethod.Post, "/public/auth/refresh", new { refreshToken = "r" });
        Assert.Equal((status, error), (refused.Status, refused.Body.GetProperty("errorCode").GetString()));
    }

    [Theory]
    [InlineData(-32001, "auth.invalid-credentials", 400)]
    [InlineData(-32002, "auth.email-not-verified", 403)]
    [InlineData(-32009, "auth.too-many-attempts", 429)]
    public async Task A_refused_sign_in_is_no_fault_of_the_server(int code, string error, int status)
    {
        await using var host = await GatewayHost.Start();
        host.Refused["Login"] = $$$"""{"code":{{{code}}},"message":"No","data":{"errorCode":"{{{error}}}"}}""";
        var refused = await host.Send(HttpMethod.Post, "/public/auth/login", new { email = "a@b.c", password = "secret-22" });
        Assert.Equal((status, error), (refused.Status, refused.Body.GetProperty("errorCode").GetString()));
    }

    // The test itself stands where our proxy does, on this machine.
    [Theory]
    [InlineData(null, null)]
    [InlineData("203.0.113.7", "203.0.113.7")]
    [InlineData("203.0.113.7, 10.0.3.4, 172.18.0.1", "203.0.113.7")]
    [InlineData("::ffff:203.0.113.7", "203.0.113.7")]
    [InlineData("2001:db8::1", "2001:db8::1")]
    // What the client wrote itself comes before what the proxy added.
    [InlineData("8.8.8.8, 203.0.113.7", "203.0.113.7")]
    [InlineData("10.0.0.1, 203.0.113.7, 10.0.3.4", "203.0.113.7")]
    // A proxy that hides the visitor: nobody is told apart by its own address.
    [InlineData("10.0.3.4", null)]
    [InlineData("nonsense", null)]
    public async Task The_auth_service_is_told_whose_request_it_is(string? forwarded, string? address)
    {
        await using var host = await GatewayHost.Start();
        host.Answer("Login", """{"accessToken":"a","refreshToken":"r","tokenType":"Bearer","expiresIn":3600}""");
        host.Answer("SignUp", "{}");
        if (forwarded is not null) host.Client.DefaultRequestHeaders.Add("X-Forwarded-For", forwarded);
        await host.Send(HttpMethod.Post, "/public/auth/login", new { email = "a@b.c", password = "secret-22" });
        await host.Send(HttpMethod.Post, "/public/auth/sign-up", new { email = "a@b.c", password = "Secret-22", passwordConfirmation = "Secret-22", name = "Hero" });
        Assert.Equal((address, address), ((string?)host.Given("Login")!["clientIp"], (string?)host.Given("SignUp")!["clientIp"]));
    }
}
