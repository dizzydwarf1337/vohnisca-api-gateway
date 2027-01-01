using System.Text.Json;
using System.Text.Json.Nodes;

namespace Tests;

// What people show to everyone: which service each route asks, with what, and that its answer comes whole. The campaigns' authors are named
// by the user service, and taking a campaign goes through two services.
public class CommunityTests
{
    private const string Id = "11111111-1111-4111-8111-111111111111", Author = "22222222-2222-4222-8222-222222222222", Gone = "33333333-3333-4333-8333-333333333333",
        Npc = "44444444-4444-4444-8444-444444444444", Copy = "55555555-5555-4555-8555-555555555555", Map = "66666666-6666-4666-8666-666666666666",
        MapCopy = "77777777-7777-4777-8777-777777777777", Level = "88888888-8888-4888-8888-888888888888", LevelCopy = "99999999-9999-4999-8999-999999999999",
        World = "aaaaaaaa-1111-4111-8111-111111111111", WorldCopy = "bbbbbbbb-2222-4222-8222-222222222222", Layer = "cccccccc-3333-4333-8333-333333333333",
        LayerCopy = "dddddddd-4444-4444-8444-444444444444", Place = "eeeeeeee-5555-4555-8555-555555555555", PlaceCopy = "ffffffff-6666-4666-8666-666666666666";
    private const string Rating = """{"up":3,"down":1,"score":2,"myVote":1}""";
    private const string Owner = $$"""{"id":"{{Author}}","userName":"Лира","profilePicturePath":"p.webp"}""";

    private static void Same(string expected, JsonElement actual)
        => Assert.True(JsonNode.DeepEquals(JsonNode.Parse(expected), JsonNode.Parse(actual.GetRawText())), actual.GetRawText());

    private static void Same(string expected, JsonNode? actual) => Assert.True(JsonNode.DeepEquals(JsonNode.Parse(expected), actual), actual?.ToJsonString());

    private static string Page(string item) => $$"""{"items":[{{item}}],"total":21,"page":2,"pageSize":20,"hasNextPage":false,"pagesCount":2}""";

    private static string? Code(JsonElement body) => body.GetProperty("errorCode").GetString();

    // ---- the workshop's and the heroes' ----

    private const string Content = $$$"""{"kind":"npc","id":"{{{Id}}}","name":"Глеб","description":"d","imagePath":null,"owner":{{{Owner}}},"isMine":false,"publishedAt":"2026-12-30T10:00:00Z","rating":{{{Rating}}},"library":{"isMine":false,"inLibrary":true,"enabled":true},"facts":{"creatureType":"humanoid","challengeRating":0.25}}""";
    private const string Drawn = $$$"""{"kind":"worldMap","id":"{{{World}}}","name":"Эрия","description":"d","imagePath":null,"owner":{{{Owner}}},"isMine":false,"publishedAt":"2026-12-30T10:00:00Z","rating":{{{Rating}}},"library":{"isMine":false,"inLibrary":false,"enabled":false},"facts":{"worldCols":1024,"worldRows":640,"milesPerCell":2.5,"units":"km","places":12}}""";
    private const string Hero = $$$"""{"id":"{{{Id}}}","name":"Лира","totalLevel":5,"race":{"name":"Elf","catalogKey":"race.elf"},"classes":[{"name":"Bard","catalogKey":"class.bard","level":5}],"avatarUrl":"a.webp","owner":{{{Owner}}},"isMine":false,"publishedAt":"2026-12-30T10:00:00Z","rating":{{{Rating}}}}""";

    public static TheoryData<string, string, string?, string, string, string> Passed => new()
    {
        { "GET", $"/community/content?kind=npc&search=глеб&sort=new&ownerId={Author}&page=2&pageSize=20", null, "ListCommunity",
            $$$"""{"kind":"npc","search":"глеб","sort":"new","ownerId":"{{{Author}}}","pagination":{"page":2,"pageSize":20}}""", Page(Content) },
        { "PUT", $"/community/content/npc/{Id}/vote", """{"value":-1}""", "VoteContent", $$"""{"kind":"npc","contentId":"{{Id}}","value":-1}""", $$"""{"rating":{{Rating}}}""" },
        { "GET", "/community/content?kind=worldMap", null, "ListCommunity", """{"kind":"worldMap","search":null,"sort":null,"ownerId":null,"pagination":{"page":1,"pageSize":20}}""", Page(Drawn) },
        { "PUT", $"/community/content/worldMap/{World}/vote", """{"value":1}""", "VoteContent", $$"""{"kind":"worldMap","contentId":"{{World}}","value":1}""", $$"""{"rating":{{Rating}}}""" },
        { "GET", $"/community/characters?search=лира&sort=name&ownerId={Author}&page=2&pageSize=20", null, "ListCommunityCharacters",
            $$$"""{"search":"лира","sort":"name","ownerId":"{{{Author}}}","pagination":{"page":2,"pageSize":20}}""", Page(Hero) },
        { "PUT", $"/community/characters/{Id}/vote", """{"value":0}""", "VoteCharacter", $$"""{"characterId":"{{Id}}","value":0}""", $$"""{"rating":{{Rating}}}""" },
        { "PUT", $"/characters/{Id}/published", """{"isPublished":true}""", "PublishCharacter", $$"""{"characterId":"{{Id}}","isPublished":true}""",
            """{"isPublished":true,"publishedAt":"2026-12-30T10:00:00Z","publishedLevel":5,"left":[{"kind":"spell","name":"Чужая искра"}]}""" },
        { "GET", $"/community/characters/{Id}/copy", null, "PreviewCharacterCopy", $$"""{"characterId":"{{Id}}"}""",
            """{"added":[{"kind":"subclass","name":"Круг пепла"},{"kind":"spell","name":"Искра"}],"left":[{"kind":"spell","name":"Чужая искра"}]}""" },
        { "GET", $"/community/campaigns/{Id}/copy", null, "PreviewCampaignCopy", $$"""{"campaignId":"{{Id}}"}""", """{"counts":{"npc":3,"map":1,"worldMap":1,"item":0,"spell":2,"class":1,"subclass":2,"feature":1}}""" },
    };

    [Theory, MemberData(nameof(Passed))]
    public async Task What_is_asked_and_what_is_said_pass_as_they_are(string verb, string path, string? body, string method, string sent, string said)
    {
        await using var host = await GatewayHost.Start();
        host.AnswerData(method, Pascal(JsonNode.Parse(said))!.ToJsonString());
        var answer = await host.Send(new HttpMethod(verb), path, body is null ? null : JsonNode.Parse(body));
        Assert.True(answer.Status == 200, answer.Text);
        Same(said, answer.Body.GetProperty("value"));
        Same(sent, host.Given(method));
    }

    // The names of a .NET service's fields as it writes them.
    private static JsonNode? Pascal(JsonNode? node) => node switch
    {
        JsonObject o => new JsonObject(o.Select(p => KeyValuePair.Create(char.ToUpperInvariant(p.Key[0]) + p.Key[1..], Pascal(p.Value)))),
        JsonArray a => new JsonArray(a.Select(Pascal).ToArray()),
        _ => node?.DeepClone(),
    };

    [Fact]
    public async Task What_the_reader_did_not_choose_is_not_sent_for()
    {
        await using var host = await GatewayHost.Start();
        host.AnswerData("ListCommunityCharacters", Page(Hero));
        host.Answer("ListCommunityCampaigns", Page(Campaign(Author)));
        await host.Get("/community/characters?search=&sort=");
        Same("""{"pagination":{"page":1,"pageSize":20}}""", host.Given("ListCommunityCharacters"));
        await host.Get("/community/campaigns");
        Same("""{"page":1,"perPage":20}""", host.Given("ListCommunityCampaigns"));
    }

    [Fact]
    public async Task A_hero_is_copied_once_for_a_press()
    {
        await using var host = await GatewayHost.Start();
        host.AnswerData("CopyCharacter", $$"""{"Id":"{{Copy}}"}""");
        var (status, text, body) = await host.Send(HttpMethod.Post, $"/community/characters/{Id}/copy", null, Npc);
        Assert.True(status == 200, text);
        Same($$"""{"id":"{{Copy}}"}""", body.GetProperty("value"));
        Same($$"""{"characterId":"{{Id}}","key":"{{Npc}}"}""", host.Given("CopyCharacter"));

        // A press of its own.
        await host.Send(HttpMethod.Post, $"/community/characters/{Id}/copy");
        Assert.True(Guid.TryParse((string?)host.Given("CopyCharacter")!["key"], out _));
        Assert.NotEqual(Npc, (string?)host.Given("CopyCharacter")!["key"]);
    }

    // 503 is no final word: the client keeps the key of its press and repeats the same copy.
    [Theory]
    [InlineData("GET", "/community/characters", "PreviewCharacterCopy", 503, "common.service-unavailable")]
    [InlineData("POST", "/community/characters", "CopyCharacter", 503, "common.service-unavailable")]
    [InlineData("GET", "/community/characters", "PreviewCharacterCopy", 404, "community.not-published")]
    [InlineData("GET", "/community/campaigns", "PreviewCampaignCopy", 503, "common.service-unavailable")]
    [InlineData("GET", "/community/campaigns", "PreviewCampaignCopy", 403, "campaign.members-cannot-take")]
    public async Task What_a_copy_brings_and_the_copy_are_refused_as_the_service_refuses(string verb, string path, string method, int status, string code)
    {
        await using var host = await GatewayHost.Start();
        host.Answer(method, $$"""{"IsSuccess":false,"Data":null,"Error":"No","StatusCode":{{status}},"ErrorCode":"{{code}}"}""");
        var refused = await host.Send(new HttpMethod(verb), $"{path}/{Id}/copy", null, Npc);
        Assert.Equal((status, code), (refused.Status, Code(refused.Body)));
    }

    [Fact]
    public async Task A_heros_sheet_says_whether_it_is_published_and_how_it_is_rated()
    {
        await using var host = await GatewayHost.Start();
        host.AnswerData("GetCharacterById", $$"""{"Id":"{{Id}}","Name":"Лира","Access":"reader","IsPublished":true,"Rating":{{Pascal(JsonNode.Parse(Rating))!.ToJsonString()}} }""");
        var sheet = await host.Get($"/characters/{Id}");
        Assert.True(sheet.GetProperty("isPublished").GetBoolean());
        Same(Rating, sheet.GetProperty("rating"));
        host.AnswerData("GetCharacterById", $$"""{"Id":"{{Id}}","Name":"Лира","Access":"owner","IsPublished":false,"Rating":null}""");
        Assert.Equal(JsonValueKind.Null, (await host.Get($"/characters/{Id}")).GetProperty("rating").ValueKind);
    }

    [Fact]
    public async Task A_heros_published_version_is_asked_for_by_name_and_its_owner_is_told_of_it()
    {
        await using var host = await GatewayHost.Start();
        host.AnswerData("GetCharacterById", $$"""{"Id":"{{Id}}","Name":"Лира","TotalLevel":7,"IsPublished":true,"IsTaken":false,"PublishedAt":"2026-12-30T10:00:00Z","PublishedLevel":5}""");
        var sheet = await host.Get($"/characters/{Id}");
        Same($$"""{"id":"{{Id}}"}""", host.Given("GetCharacterById"));
        Assert.Equal((new DateTimeOffset(2026, 12, 30, 10, 0, 0, TimeSpan.Zero), 5), (sheet.GetProperty("publishedAt").GetDateTimeOffset(), sheet.GetProperty("publishedLevel").GetInt32()));

        host.AnswerData("GetCharacterById", $$"""{"Id":"{{Id}}","Name":"Лира","IsTaken":true,"PublishedAt":null,"PublishedLevel":null}""");
        var taken = await host.Get($"/characters/{Id}?published=true");
        Same($$"""{"id":"{{Id}}","published":true}""", host.Given("GetCharacterById"));
        Assert.True(taken.GetProperty("isTaken").GetBoolean());
        Assert.Equal((JsonValueKind.Null, JsonValueKind.Null), (taken.GetProperty("publishedAt").ValueKind, taken.GetProperty("publishedLevel").ValueKind));
    }

    // The button that publishes a thing is not offered for these.
    [Theory]
    [InlineData("ListMaps", "/workshop/maps", true)]
    [InlineData("GetMapById", $"/workshop/maps/{Id}", false)]
    [InlineData("ListWorldMaps", "/workshop/world-maps", true)]
    [InlineData("ListNpcs", "/workshop/npcs", true)]
    [InlineData("GetNpcById", $"/npcs/{Id}", false)]
    [InlineData("ListItems", "/workshop/items", true)]
    [InlineData("GetItemById", $"/workshop/items/{Id}", false)]
    [InlineData("ListSpells", "/spells", true)]
    [InlineData("GetSpellById", $"/spells/{Id}", false)]
    [InlineData("ListClasses", "/workshop/classes", true)]
    [InlineData("ListSubclasses", "/workshop/subclasses", true)]
    [InlineData("ListFeats", "/workshop/feats", true)]
    public async Task What_was_taken_from_another_author_says_so(string method, string path, bool isList)
    {
        await using var host = await GatewayHost.Start();
        foreach (var isTaken in new[] { true, false })
        {
            var thing = $$"""{"Id":"{{Id}}","Name":"Глеб","IsTaken":{{(isTaken ? "true" : "false")}}}""";
            host.AnswerData(method, isList ? $$"""{"Items":[{{thing}}],"Total":1,"Page":1,"PageSize":20,"HasNextPage":false,"PagesCount":1}""" : thing);
            var said = await host.Get(path);
            Assert.Equal(isTaken, (isList ? said.GetProperty("items")[0] : said).GetProperty("isTaken").GetBoolean());
        }
    }

    // Left out, a vote would be a vote taken back, and "published" a thing taken away.
    [Theory]
    [InlineData($"/community/content/npc/{Id}/vote")]
    [InlineData($"/community/characters/{Id}/vote")]
    [InlineData($"/community/campaigns/{Id}/vote")]
    [InlineData($"/user/{Id}/rating")]
    [InlineData($"/characters/{Id}/published")]
    [InlineData($"/campaigns/{Id}/published")]
    public async Task Nothing_is_changed_by_a_body_that_says_nothing(string path)
    {
        await using var host = await GatewayHost.Start();
        host.AnyAnswer = "{}";
        Assert.Equal(400, (await host.Send(HttpMethod.Put, path, new { })).Status);
        Assert.Empty(host.Asked);
    }

    [Theory]
    [InlineData($"/community/content/npc/{Id}/vote", "VoteContent")]
    [InlineData($"/community/characters/{Id}/vote", "VoteCharacter")]
    public async Task A_refused_vote_keeps_its_code(string path, string method)
    {
        await using var host = await GatewayHost.Start();
        host.Answer(method, """{"IsSuccess":false,"Data":null,"Error":"No","StatusCode":409,"ErrorCode":"community.own-not-rated"}""");
        var refused = await host.Send(HttpMethod.Put, path, new { value = 1 });
        Assert.Equal((409, "community.own-not-rated"), (refused.Status, Code(refused.Body)));
    }

    // ---- people ----

    [Fact]
    public async Task A_person_is_rated_in_the_role_they_had()
    {
        await using var host = await GatewayHost.Start();
        host.AnswerData("RateUser", """{"Rating":{"Up":0,"Down":1,"Score":-1,"MyVote":-1,"CanVote":true}}""");
        var (status, text, body) = await host.Send(HttpMethod.Put, $"/user/{Id}/rating", new { role = "gm", value = -1 });
        Assert.True(status == 200, text);
        Same("""{"rating":{"up":0,"down":1,"score":-1,"myVote":-1,"canVote":true}}""", body.GetProperty("value"));
        Same($$"""{"userId":"{{Id}}","role":"gm","value":-1}""", host.Given("RateUser"));

        host.Answer("RateUser", """{"IsSuccess":false,"Data":null,"Error":"No","StatusCode":403,"ErrorCode":"community.not-played-together"}""");
        var refused = await host.Send(HttpMethod.Put, $"/user/{Id}/rating", new { role = "player", value = 1 });
        Assert.Equal((403, "community.not-played-together"), (refused.Status, Code(refused.Body)));
    }

    // ---- campaigns ----

    private const string Counts = """{"chapters":3,"npcs":2,"items":1,"scenes":2,"shops":0,"stashes":1,"quests":1,"dialogues":1,"plans":1}""";

    private static string Campaign(string owner, string more = "") => $$$"""
        {"id":"{{{Id}}}","title":"Паром","description":"d","owner":{"id":"{{{owner}}}"},"isMine":false,"isMember":false,"publishedAt":"2026-12-30T10:00:00.000000Z",
         "rating":{{{Rating}}},"counts":{{{Counts}}}{{{more}}}}
        """;

    private static string Named(string owner, string name, string picture, string more = "") => Campaign(owner, more)
        .Replace($$"""{"id":"{{owner}}"}""", $$"""{"id":"{{owner}}","userName":"{{name}}","profilePicturePath":"{{picture}}"}""");

    [Fact]
    public async Task The_authors_of_a_page_are_named_at_one_go_and_a_deleted_one_has_no_name()
    {
        await using var host = await GatewayHost.Start();
        host.Answer("ListCommunityCampaigns", Page($"{Campaign(Author)},{Campaign(Gone)},{Campaign(Author)}"));
        host.AnswerData("GetPeople", $$"""[{"Id":"{{Author}}","UserName":"Лира","ProfilePicturePath":"p.webp"}]""");

        var value = await host.Get($"/community/campaigns?search=паром&sort=top&ownerId={Author}&page=2&pageSize=20");

        Same(Page($"{Named(Author, "Лира", "p.webp")},{Named(Gone, "", "")},{Named(Author, "Лира", "p.webp")}"), value);
        Same($$"""{"search":"паром","sort":"top","ownerId":"{{Author}}","page":2,"perPage":20}""", host.Given("ListCommunityCampaigns"));
        var asked = Assert.Single(host.Asked, a => a.Method == "GetPeople");
        Assert.Equal([Author, Gone], asked.Params["ids"]!.AsArray().Select(id => (string?)id));
    }

    [Fact]
    public async Task A_page_is_shown_without_the_names_when_the_user_service_is_away()
    {
        await using var host = await GatewayHost.Start(down: "User");
        host.Answer("ListCommunityCampaigns", Page(Campaign(Author)));
        Same(Page(Named(Author, "", "")), await host.Get("/community/campaigns?page=2"));
        host.Answer("ListCommunityCampaigns", """{"items":[],"total":0,"page":1,"pageSize":20,"hasNextPage":false,"pagesCount":1}""");
        Assert.Equal(0, (await host.Get("/community/campaigns")).GetProperty("items").GetArrayLength());
    }

    [Fact]
    public async Task A_campaigns_page_is_the_services_with_its_author_named()
    {
        await using var host = await GatewayHost.Start();
        const string more = $$$""","contents":{"chapters":["Деревня"]},"canTake":true,"leftOut":[{"kind":"Npc","id":"{{{Npc}}}","name":"Глеб","isMine":true},{"kind":"Map","id":"{{{Map}}}","name":"Чужая карта","isMine":false}]""";
        host.Answer("GetCommunityCampaign", Campaign(Author, more));
        host.AnswerData("ListUnpublishedOfCampaign", """{"items":[]}""");
        host.AnswerData("GetPeople", $"[{Owner}]");
        Same(Named(Author, "Лира", "p.webp", more), await host.Get($"/community/campaigns/{Id}"));
        Assert.Equal(Id, (string?)host.Given("GetCommunityCampaign")!["campaignId"]);

        // Not its creator: what stays behind is not told.
        const string closed = ""","contents":null,"canTake":false,"leftOut":null""";
        host.Answer("GetCommunityCampaign", Campaign(Author, closed));
        Same(Named(Author, "Лира", "p.webp", closed), await host.Get($"/community/campaigns/{Id}"));

        host.Refused["GetCommunityCampaign"] = """{"code":-32003,"message":"No","data":{"errorCode":"campaign.not-found"} }""";
        var refused = await host.Send(HttpMethod.Get, $"/community/campaigns/{Id}");
        Assert.Equal((404, "campaign.not-found"), (refused.Status, Code(refused.Body)));
    }

    // What the campaign service can't know of is the workshop's to tell: a class's spell list, the map of a world's region.
    [Fact]
    public async Task What_stays_out_of_a_copy_is_told_by_both_services()
    {
        await using var host = await GatewayHost.Start();
        const string region = "0199aaaa-0000-7000-8000-000000000001";
        string Left(params string[] rows) => $$$""","contents":{"chapters":[]},"canTake":false,"leftOut":[{{{string.Join(",", rows)}}}]""";
        var guard = $$"""{"kind":"Npc","id":"{{Npc}}","name":"Глеб","isMine":true,"isTaken":false}""";
        var elses = $$"""{"kind":"Map","id":"{{Map}}","name":"Чужая карта","isMine":false,"isTaken":false}""";
        host.Answer("GetCommunityCampaign", Campaign(Author, Left(guard, elses)));
        host.AnswerData("GetPeople", $"[{Owner}]");
        host.AnswerData("ListUnpublishedOfCampaign", $$"""{"items":[{"kind":"Npc","id":"{{Npc}}","name":"Глеб","isTaken":false},{"kind":"WorldMap","id":"{{region}}","name":"Долина","isTaken":true}]}""");

        Same(Named(Author, "Лира", "p.webp", Left(guard, elses, $$"""{"kind":"WorldMap","id":"{{region}}","name":"Долина","isMine":true,"isTaken":true}""")),
            await host.Get($"/community/campaigns/{Id}"));
        Same($$"""{"campaignId":"{{Id}}","named":["{{Npc}}"]}""", host.Given("ListUnpublishedOfCampaign"));

        // A taken campaign is not published: the workshop has nothing to say.
        host.Answer("ListUnpublishedOfCampaign", """{"IsSuccess":false,"Data":null,"Error":"No","StatusCode":409,"ErrorCode":"community.taken-not-published"}""");
        Same(Named(Author, "Лира", "p.webp", Left(guard, elses)), await host.Get($"/community/campaigns/{Id}"));

        // Never half of the list for the whole of it.
        host.Answer("ListUnpublishedOfCampaign", """{"IsSuccess":false,"Data":null,"Error":"No","StatusCode":503,"ErrorCode":"common.service-unavailable"}""");
        var refused = await host.Send(HttpMethod.Get, $"/community/campaigns/{Id}");
        Assert.Equal((503, "common.service-unavailable"), (refused.Status, Code(refused.Body)));
    }

    [Fact]
    public async Task A_campaign_is_published_and_voted_for_in_its_service()
    {
        await using var host = await GatewayHost.Start();
        host.Answer("PublishCampaign", """{"isPublished":false,"publishedAt":null}""");
        host.Answer("VoteCampaign", $$"""{"rating":{{Rating}}}""");
        var published = await host.Send(HttpMethod.Put, $"/campaigns/{Id}/published", new { isPublished = false });
        Same("""{"isPublished":false,"publishedAt":null}""", published.Body.GetProperty("value"));
        Same($$"""{"campaignId":"{{Id}}","isPublished":false}""", host.Given("PublishCampaign"));
        var voted = await host.Send(HttpMethod.Put, $"/community/campaigns/{Id}/vote", new { value = 0 });
        Same($$"""{"rating":{{Rating}}}""", voted.Body.GetProperty("value"));
        Same($$"""{"campaignId":"{{Id}}","value":0}""", host.Given("VoteCampaign"));
    }

    // ---- a campaign published ----

    private const string Frozen = """{"isPublished":true,"publishedAt":"2026-12-30T10:00:00.000000Z"}""";

    private static async Task<GatewayHost> Publishing(string refs)
    {
        var host = await Taken(refs);
        host.AnswerData("FreezeCampaign", $$"""
            {"Copies":[{"Kind":"Npc","From":"{{Npc}}","To":"{{Copy}}"}],"Levels":[{"From":"{{Level}}","To":"{{LevelCopy}}"}],"Worlds":[{{Worlds}}],"Shelf":"{{Gone}}"}
            """);
        host.Answer("PublishCampaign", Frozen);
        return host;
    }

    private static Task<(int Status, string Text, JsonElement Body)> Publish(GatewayHost host) => host.Send(HttpMethod.Put, $"/campaigns/{Id}/published", new { isPublished = true });

    [Fact]
    public async Task What_a_campaign_stands_on_is_frozen_first_and_then_the_campaign_under_the_same_version()
    {
        await using var host = await Publishing(Refs);
        var (status, text, body) = await Publish(host);
        Assert.True(status == 200, text);
        Same(Frozen, body.GetProperty("value"));
        Assert.Equal(["GetCampaignSources", "FreezeCampaign", "PublishCampaign"], host.Asked.Select(a => a.Method));
        // The first to hear of the version is who has it cleared away if the rest never comes.
        var version = (string?)host.Given("GetCampaignSources")!["version"];
        Assert.True(Guid.TryParse(version, out _));
        Same($$"""{"campaignId":"{{Id}}","toPublish":true,"version":"{{version}}"}""", host.Given("GetCampaignSources"));
        Same($$"""{"campaignId":"{{Id}}","version":"{{version}}","refs":[{{Refs}}]}""", host.Given("FreezeCampaign"));
        Same($$"""
            {"campaignId":"{{Id}}","isPublished":true,"version":"{{version}}","shelf":"{{Gone}}","copies":[{"kind":"Npc","from":"{{Npc}}","to":"{{Copy}}"}],
             "levels":[{"from":"{{Level}}","to":"{{LevelCopy}}"}],"worlds":[{{Worlds}}]}
            """, host.Given("PublishCampaign"));

        await Publish(host);
        Assert.NotEqual(version, (string?)host.Given("PublishCampaign")!["version"]);
    }

    [Fact]
    public async Task A_campaign_of_the_catalogs_things_alone_is_published_without_the_workshop()
    {
        await using var host = await Publishing("");
        Assert.Equal(200, (await Publish(host)).Status);
        Assert.DoesNotContain(host.Asked, a => a.Method == "FreezeCampaign");
        var given = host.Given("PublishCampaign")!;
        Same($$"""{"campaignId":"{{Id}}","isPublished":true,"version":"{{given["version"]}}","copies":[],"levels":[],"worlds":[]}""", given);
    }

    [Fact]
    public async Task A_refused_step_of_publishing_is_the_answer_and_nothing_is_done_after_it()
    {
        await using var host = await Publishing(Refs);
        host.Refused["PublishCampaign"] = """{"code":-32009,"message":"No","data":{"errorCode":"campaign.copy-incomplete"} }""";
        var campaign = await Publish(host);
        Assert.Equal((503, "campaign.copy-incomplete"), (campaign.Status, Code(campaign.Body)));

        host.Asked.Clear();
        host.Answer("FreezeCampaign", """{"IsSuccess":false,"Data":null,"Error":"Too many","StatusCode":409,"ErrorCode":"library.full"}""");
        var workshop = await Publish(host);
        Assert.Equal((409, "library.full"), (workshop.Status, Code(workshop.Body)));
        Assert.Equal(["GetCampaignSources", "FreezeCampaign"], host.Asked.Select(a => a.Method));

        host.Asked.Clear();
        host.Refused["GetCampaignSources"] = """{"code":-32009,"message":"No","data":{"errorCode":"community.taken-not-published"} }""";
        var taken = await Publish(host);
        Assert.Equal((409, "community.taken-not-published"), (taken.Status, Code(taken.Body)));
        Assert.Equal(["GetCampaignSources"], host.Asked.Select(a => a.Method));
    }

    [Fact]
    public async Task A_campaigns_creator_is_told_when_it_was_published_and_whether_it_was_taken()
    {
        await using var host = await GatewayHost.Start();
        host.Answer("GetCampaign", Mine.Replace("\"isPublished\":false", "\"isPublished\":true,\"publishedAt\":\"2026-12-30T10:00:00Z\",\"isTaken\":true"));
        var own = await host.Get($"/campaigns/{Copy}");
        Assert.Equal(("2026-12-30T10:00:00Z", true), (own.GetProperty("publishedAt").GetString(), own.GetProperty("isTaken").GetBoolean()));
    }

    // ---- a campaign taken ----

    private const string Mine = $$"""{"campaign":{"id":"{{Copy}}","title":"Паром","description":null,"createdBy":"{{Author}}","status":"active","createdAt":"2026-12-31T10:00:00Z","updatedAt":"2026-12-31T10:00:00Z","isPublished":false} }""";

    private const string Incomplete = """{"code":-32009,"message":"No","data":{"errorCode":"campaign.copy-incomplete"} }""";

    // Nobody has taken it yet: the campaign service makes the campaign only once the workshop has made the copies.
    private static async Task<GatewayHost> Taken(string refs)
    {
        var host = await GatewayHost.Start();
        host.Answer("GetCampaignSources", $$"""{"refs":[{{refs}}]}""");
        host.AnswerData("CopyForCampaign", $$"""
            {"Copies":[{"Kind":"Npc","From":"{{Npc}}","To":"{{Copy}}"},{"Kind":"Map","From":"{{Map}}","To":"{{MapCopy}}"},{"Kind":"WorldMap","From":"{{World}}","To":"{{WorldCopy}}"}],
             "Levels":[{"From":"{{Level}}","To":"{{LevelCopy}}"}],"Worlds":[{{Worlds}}]}
            """);
        host.Answer("CopyCampaign", Mine);
        if (refs == "") return host;
        host.Refused["CopyCampaign"] = Incomplete;
        var copies = host.Answers["CopyForCampaign"];
        host.Answers["CopyForCampaign"] = ct =>
        {
            host.Refused.TryRemove("CopyCampaign", out _);
            return copies(ct);
        };
        return host;
    }

    private const string Refs = $$"""{"kind":"Npc","id":"{{Npc}}"},{"kind":"Map","id":"{{Map}}"},{"kind":"WorldMap","id":"{{World}}"}""";

    // One with a place on it, and one nothing stands on. Each id of the old is a name here, and stays as it was.
    private const string Worlds = $$$"""{"from":"{{{World}}}","to":"{{{WorldCopy}}}","layers":{"{{{Layer}}}":"{{{LayerCopy}}}"},"objects":{"{{{Place}}}":"{{{PlaceCopy}}}"}},{"from":"{{{Map}}}","to":"{{{MapCopy}}}","layers":{},"objects":{}}""";

    private static Task<(int Status, string Text, JsonElement Body)> Take(GatewayHost host, string? key = Gone)
        => host.Send(HttpMethod.Post, $"/community/campaigns/{Id}/copy", null, key);

    [Fact]
    public async Task What_a_campaign_stands_on_is_copied_first_and_then_the_campaign_with_the_new_ids()
    {
        await using var host = await Taken(Refs);
        var (status, text, body) = await Take(host);
        Assert.True(status == 200, text);
        Assert.Equal((Copy, false), (body.GetProperty("value").GetProperty("id").GetString(), body.GetProperty("value").GetProperty("isPublished").GetBoolean()));
        Assert.Equal(["CopyCampaign", "GetCampaignSources", "CopyForCampaign", "CopyCampaign"], host.Asked.Select(a => a.Method));
        Same($$"""{"campaignId":"{{Id}}","key":"{{Gone}}","refs":[{{Refs}}]}""", host.Given("CopyForCampaign"));
        Same($$"""
            {"campaignId":"{{Id}}","key":"{{Gone}}","copies":[{"kind":"Npc","from":"{{Npc}}","to":"{{Copy}}"},{"kind":"Map","from":"{{Map}}","to":"{{MapCopy}}"},{"kind":"WorldMap","from":"{{World}}","to":"{{WorldCopy}}"}],
             "levels":[{"from":"{{Level}}","to":"{{LevelCopy}}"}],"worlds":[{{Worlds}}]}
            """, host.Given("CopyCampaign"));
    }

    [Fact]
    public async Task A_campaign_of_the_catalogs_things_alone_asks_nothing_of_the_workshop()
    {
        await using var host = await Taken("");
        Assert.Equal(200, (await Take(host, null)).Status);
        Assert.Equal(["GetCampaignSources", "CopyCampaign"], host.Asked.Select(a => a.Method));
        Assert.Equal(200, (await Take(host)).Status);
        Assert.DoesNotContain(host.Asked, a => a.Method == "CopyForCampaign");
        Same($$"""{"campaignId":"{{Id}}","key":"{{Gone}}","copies":[],"levels":[],"worlds":[]}""", host.Given("CopyCampaign"));
    }

    [Fact]
    public async Task Without_a_key_the_press_is_its_own_and_one_for_both_services()
    {
        await using var host = await Taken(Refs);
        Assert.Equal(200, (await Take(host, null)).Status);
        var key = (string?)host.Given("CopyForCampaign")!["key"];
        Assert.True(Guid.TryParse(key, out _));
        Assert.Equal(key, (string?)host.Given("CopyCampaign")!["key"]);
        await Take(host, null);
        Assert.NotEqual(key, (string?)host.Given("CopyCampaign")!["key"]);
    }

    [Fact]
    public async Task A_step_that_is_refused_is_the_answer_and_the_same_press_finishes_the_copy()
    {
        await using var host = await Taken(Refs);
        host.Answer("CopyForCampaign", """{"IsSuccess":false,"Data":null,"Error":"Too many","StatusCode":409,"ErrorCode":"library.full"}""");
        var workshop = await Take(host);
        Assert.Equal((409, "library.full"), (workshop.Status, Code(workshop.Body)));
        Assert.Equal("CopyForCampaign", host.Asked.Last().Method);

        await using var again = await Taken(Refs);
        var heard = again.Answers["CopyForCampaign"];
        again.AnswerData("CopyForCampaign", """{"Copies":[],"Levels":[],"Worlds":[]}""");
        var campaign = await Take(again);
        // Not a final word: a client drops its key on one, and the next press would make the workshop's copies anew.
        Assert.Equal((503, "campaign.copy-incomplete"), (campaign.Status, Code(campaign.Body)));
        again.Answers["CopyForCampaign"] = heard;
        Assert.Equal(200, (await Take(again)).Status);
        Assert.Equal([Gone, Gone], again.Asked.Where(a => a.Method == "CopyForCampaign").Select(a => (string?)a.Params["key"]));
    }

    [Fact]
    public async Task A_press_sent_again_has_its_campaign_whatever_became_of_the_source()
    {
        await using var host = await Taken(Refs);
        host.Refused.Clear();
        var (status, text, body) = await Take(host);
        Assert.True(status == 200, text);
        Assert.Equal(Copy, body.GetProperty("value").GetProperty("id").GetString());
        // Neither is it asked whether the source is there still, nor are copies made of a version published since.
        Assert.Equal(["CopyCampaign"], host.Asked.Select(a => a.Method));
        Same($$"""{"campaignId":"{{Id}}","key":"{{Gone}}","copies":[],"levels":[],"worlds":[]}""", host.Given("CopyCampaign"));
    }

    // Asked with nothing copied, the campaign service refuses in its own way; the taker is told why the campaign isn't theirs to take.
    [Theory]
    [InlineData(Gone, new[] { "CopyCampaign", "GetCampaignSources" })]
    [InlineData(null, new[] { "GetCampaignSources" })]
    public async Task A_campaign_not_to_be_taken_and_not_taken_yet_is_refused_as_it_was(string? key, string[] asked)
    {
        await using var host = await Taken(Refs);
        host.Refused["GetCampaignSources"] = """{"code":-32002,"message":"No","data":{"errorCode":"campaign.members-cannot-take"} }""";
        var members = await Take(host, key);
        Assert.Equal((403, "campaign.members-cannot-take"), (members.Status, Code(members.Body)));
        Assert.Equal(asked, host.Asked.Select(a => a.Method));
    }

    // Not a refusal: the client keeps its key and repeats the whole of it.
    [Theory]
    [InlineData("CopyCampaign", new[] { "CopyCampaign" })]
    [InlineData("GetCampaignSources", new[] { "CopyCampaign", "GetCampaignSources" })]
    public async Task Nothing_is_done_after_a_step_that_failed(string step, string[] asked)
    {
        await using var host = await Taken(Refs);
        host.Refused[step] = """{"code":-32603,"message":"Internal error"}""";
        Assert.Equal(500, (await Take(host)).Status);
        Assert.Equal(asked, host.Asked.Select(a => a.Method));
    }
}
