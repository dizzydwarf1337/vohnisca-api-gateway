using System.Diagnostics;
using System.IO.Compression;
using System.Net;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Tests;

// ?locale= on its way to the services: the catalog's names, its search and its copies.
public class CatalogLanguageTests
{
    private const string Id = "70a2ccc2-1013-4d2c-8b69-2782f0ade337";

    public static readonly TheoryData<string, string, string> Searches = new()
    {
        { "GET", "/items?search=меч", "ListItems" }, { "GET", "/workshop/items?search=меч", "ListItems" }, { "GET", "/spells?search=шар", "ListSpells" },
        { "GET", "/npcs?search=волк", "ListNpcs" }, { "GET", "/workshop/npcs?search=волк", "ListNpcs" },
        { "GET", "/workshop/classes?search=маг", "ListClasses" }, { "GET", "/workshop/subclasses?search=маг", "ListSubclasses" },
        { "GET", $"/sessions/{Id}/characters/{Id}/templates?sourceId={Id}&key={Id}&search=волк", "ListTemplates" },
        { "GET", $"/sessions/{Id}/tokens/{Id}/actions/{Id}/templates?key={Id}&search=волк", "ListActionTemplates" },
        { "POST", $"/npcs/{Id}/copy?", "CopyNpc" }, { "GET", "/workshop/catalog/names?", "GetCatalogNames" },
    };

    [Theory]
    [MemberData(nameof(Searches))]
    public async Task The_language_reaches_the_service_and_an_unknown_one_is_none(string verb, string path, string method)
    {
        await using var host = await GatewayHost.Start();
        host.AnswerData(method, method switch
        {
            "GetCatalogNames" => """{"Locale":"en","Names":{}}""", "CopyNpc" => $$"""{"Id":"{{Id}}"}""", "ListTemplates" or "ListActionTemplates" => "[]",
            _ => """{"Items":[],"Page":1,"PageSize":20,"PagesCount":0,"HasNextPage":false}""",
        });
        foreach (var (query, sent) in new[]
                 {
                     ("&locale=ru", "ru"), ("&locale=en", "en"), ("", null), ("&locale=", null), ("&locale=de", null), ("&locale=RU", null),
                     ("&locale=ru&locale=ru", (string?)null),
                 })
        {
            using var answer = await host.Client.SendAsync(new HttpRequestMessage(new HttpMethod(verb), path + query));
            Assert.Equal((query, HttpStatusCode.OK), (query, answer.StatusCode));
            Assert.Equal((query, sent), (query, (string?)host.Given(method)!["locale"]));
        }
        if (path.Contains("search=")) Assert.Contains((string?)host.Given(method)!["search"], new[] { "меч", "шар", "волк", "маг" });
    }

    [Fact]
    public async Task The_names_come_as_they_are_compressed_and_only_once()
    {
        await using var host = await GatewayHost.Start();
        host.AnswerData("GetCatalogNames", """{"Locale":"ru","Names":{"spell.fireball":"Огненный шар","npc.Odd_Key":"Ёж"}}""");
        const string path = "/workshop/catalog/names?locale=ru";

        var value = await host.Get(path);
        Assert.Equal("ru", value.GetProperty("locale").GetString());
        Assert.Equal(new() { ["spell.fireball"] = "Огненный шар", ["npc.Odd_Key"] = "Ёж" }, value.GetProperty("names").Deserialize<Dictionary<string, string>>());

        using var zipped = await host.Client.SendAsync(new HttpRequestMessage(HttpMethod.Get, path) { Headers = { { "Accept-Encoding", "gzip" } } });
        Assert.Contains("gzip", zipped.Content.Headers.ContentEncoding);
        using var text = new StreamReader(new GZipStream(await zipped.Content.ReadAsStreamAsync(), CompressionMode.Decompress));
        Assert.Contains("spell.fireball", await text.ReadToEndAsync());

        var tag = zipped.Headers.ETag!;
        Assert.True(zipped.Headers.CacheControl is { Private: true, NoCache: true });
        Assert.Equal(HttpStatusCode.NotModified, await Again());
        // The workshop is asked every time: it checks the token, and a release of it changes the names.
        Assert.Equal(3, host.Asked.Count);
        host.AnswerData("GetCatalogNames", """{"Locale":"ru","Names":{"spell.fireball":"Огненный Шар","npc.Odd_Key":"Ёж"}}""");
        Assert.Equal(HttpStatusCode.OK, await Again());

        async Task<HttpStatusCode> Again()
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, path) { Headers = { IfNoneMatch = { tag } } };
            using var answer = await host.Client.SendAsync(request);
            return answer.StatusCode;
        }
    }

    [Fact]
    public async Task A_refusal_of_the_names_is_not_kept()
    {
        await using var host = await GatewayHost.Start();
        host.Answer("GetCatalogNames", """{"IsSuccess":false,"Data":null,"Error":"Unauthorized","StatusCode":401}""");
        using var answer = await host.Client.GetAsync("/workshop/catalog/names?locale=ru");
        Assert.Equal(HttpStatusCode.Unauthorized, answer.StatusCode);
        Assert.Null(answer.Headers.ETag);
        Assert.Null(answer.Headers.CacheControl);
    }

    private const string Cards = $"/campaigns/{Id}/cards?paged=true", Studio = $"/campaigns/{Id}/search?limit=5";

    private static async Task<GatewayHost> Campaign(string? entryIds)
    {
        var host = await GatewayHost.Start();
        host.Answer("ListCampaignCards", """{"items":[{"id":"card","title":"Longsword"}],"page":1,"pageSize":50,"total":1,"pagesCount":1,"hasNextPage":false}""");
        host.Answer("SearchCampaign", """{"cards":[{"id":"card","title":"Longsword"}],"chapters":[{"id":"chapter"}]}""");
        if (entryIds is not null) host.AnswerData("MatchCatalogNames", $$"""{"EntryIds":{{entryIds}}}""");
        return host;
    }

    // The ids sent to the campaign: a parameter of its search, a filter of its list.
    private static JsonNode? Sent(GatewayHost host, bool studio)
        => (studio ? host.Given("SearchCampaign") : host.Given("ListCampaignCards")!["filters"]?.AsObject())?["entryIds"];

    [Theory]
    [InlineData(Cards + "&search=меч", false)]
    [InlineData(Studio + "&q=меч", true)]
    public async Task A_card_is_looked_for_by_the_catalogs_russian_name(string path, bool studio)
    {
        await using var host = await Campaign($"""["{Id}"]""");
        var answer = (await host.Get(path + "&locale=ru")).GetRawText();
        var asked = host.Given("MatchCatalogNames")!;
        Assert.Equal(("ru", "меч"), ((string?)asked["locale"], (string?)asked["search"]));
        Assert.Equal([Id], Sent(host, studio)!.AsArray().Select(i => (string?)i));
        Assert.DoesNotContain("entryIds", answer, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain(Id, answer);
    }

    [Theory]
    [InlineData(Cards + "&search=меч", false)]
    [InlineData(Cards + "&search=меч&locale=en", false)]
    [InlineData(Cards + "&search=меч&locale=de", false)]
    [InlineData(Cards + "&locale=ru", false)]
    [InlineData(Cards + "&locale=ru&search=%20", false)]
    [InlineData(Cards + "&search=меч&entryIds=" + Id + "&filters.entryIds=" + Id, false)]
    [InlineData(Studio + "&q=меч", true)]
    [InlineData(Studio + "&q=меч&locale=en", true)]
    [InlineData(Studio + "&q=меч&entryIds=" + Id, true)]
    public async Task Otherwise_the_workshop_is_not_asked_and_no_ids_are_sent(string path, bool studio)
    {
        await using var host = await Campaign($"""["{Id}"]""");
        await host.Get(path);
        Assert.Null(host.Given("MatchCatalogNames"));
        Assert.Null(Sent(host, studio));
    }

    [Theory]
    [InlineData(Cards + "&search=меч&locale=ru", false)]
    [InlineData(Studio + "&q=меч&locale=ru", true)]
    public async Task Without_an_answer_of_the_workshop_the_search_goes_on_by_the_titles(string path, bool studio)
    {
        await using var host = await Campaign(null);
        Assert.Contains("Longsword", (await host.Get(path)).GetRawText());
        Assert.NotNull(host.Given("MatchCatalogNames"));
        Assert.Null(Sent(host, studio));

        host.Answers["MatchCatalogNames"] = async dropped => { await Task.Delay(TimeSpan.FromSeconds(20), dropped); return "{}"; };
        var time = Stopwatch.StartNew();
        Assert.Contains("Longsword", (await host.Get(path)).GetRawText());
        Assert.InRange(time.Elapsed.TotalSeconds, 1.5, 8);
        Assert.Null(Sent(host, studio));

        host.AnswerData("MatchCatalogNames", """{"EntryIds":[]}""");
        await host.Get(path);
        Assert.Null(Sent(host, studio));
    }

    [Fact]
    public async Task No_more_ids_are_sent_than_the_campaign_takes()
    {
        await using var host = await Campaign(JsonSerializer.Serialize(Enumerable.Range(0, 2001).Select(_ => Guid.NewGuid())));
        await host.Get(Cards + "&search=меч&locale=ru");
        Assert.Equal(2000, Sent(host, false)!.AsArray().Count);
    }
}
