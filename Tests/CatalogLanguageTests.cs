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
        { "GET", "/workshop/feats?search=маг", "ListFeats" },
        { "GET", $"/sessions/{Id}/characters/{Id}/templates?sourceId={Id}&key={Id}&search=волк", "ListTemplates" },
        { "GET", $"/sessions/{Id}/tokens/{Id}/actions/{Id}/templates?key={Id}&search=волк", "ListActionTemplates" },
        { "POST", $"/npcs/{Id}/copy?", "CopyNpc" }, { "GET", "/workshop/catalog/names?", "GetCatalogNames" },
        { "GET", "/workshop/catalog/texts?keys=spell.fireball", "GetCatalogTexts" }, { "GET", "/workshop/images?search=меч", "ListImages" },
        { "GET", "/workshop/maps?search=меч", "ListMaps" }, { "GET", "/maps?search=меч", "ListMaps" }, { "GET", "/workshop/world-maps?search=меч", "ListWorldMaps" },
    };

    [Theory]
    [MemberData(nameof(Searches))]
    public async Task The_language_reaches_the_service_and_an_unknown_one_is_none(string verb, string path, string method)
    {
        await using var host = await GatewayHost.Start();
        host.AnswerData(method, method switch
        {
            "GetCatalogNames" => """{"Locale":"en","Names":{}}""", "GetCatalogTexts" => """{"Locale":"en","Texts":{}}""", "CopyNpc" => $$"""{"Id":"{{Id}}"}""", "ListTemplates" or "ListActionTemplates" => "[]",
            "ListImages" => """{"Items":[],"Total":0,"Page":1,"Tags":[],"Races":[],"Classes":[],"Labels":{}}""",
            _ => """{"Items":[],"Page":1,"PageSize":20,"PagesCount":0,"HasNextPage":false}""",
        });
        foreach (var (query, sent) in new[]
                 {
                     ("&locale=ru", "ru"), ("&locale=en", "en"), ("&locale=es", "es"), ("&locale=fr", "fr"), ("&locale=de", "de"), ("&locale=pl", "pl"),
                     ("", null), ("&locale=", null), ("&locale=it", null), ("&locale=RU", null),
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

    // An English paragraph is the name of a field here, and the client finds the translation by it letter for letter.
    [Fact]
    public async Task The_texts_come_letter_for_letter_by_their_english_paragraphs()
    {
        string[] paragraphs =
        [
            "A bright streak flashes from you.", "URL And ID", "iPhone", "snake_case Kebab-Case", "Éclair", "the wand crumbles", "\"Quoted\" and ‘curly’ “quotes”, isn’t isn't",
            "Range 5–6 — a dash, a minus − and a hyphen-", "• 1d6 × 2 ½", "first\nsecond\ttabbed", "a\\b/c <b>&amp;</b> + '", "$type", "$id", "2026-12-26T00:00:00Z", "null",
            "error", " no-break\u00a0space ", "\ud83d\udc09 dragon", string.Concat(Enumerable.Repeat("Long paragraph. ", 400)),
        ];
        var sent = paragraphs.ToDictionary(p => p, p => $"Перевод: {p}");
        await using var host = await GatewayHost.Start();
        host.AnswerData("GetCatalogTexts", JsonSerializer.Serialize(new { Locale = "ru", Texts = new Dictionary<string, object> { ["spell.fireball"] = sent, ["npc.Odd_Key"] = sent } }));

        var value = await host.Get("/workshop/catalog/texts?locale=ru&keys=spell.fireball&keys=npc.ape");
        Assert.Equal(["spell.fireball", "npc.ape"], host.Given("GetCatalogTexts")!["keys"]!.AsArray().Select(k => (string?)k));
        Assert.Equal("ru", value.GetProperty("locale").GetString());
        var texts = value.GetProperty("texts").Deserialize<Dictionary<string, Dictionary<string, string>>>()!;
        Assert.Equal(["npc.Odd_Key", "spell.fireball"], texts.Keys.Order(StringComparer.Ordinal));
        Assert.All(texts.Values, t => Assert.Equal(sent.OrderBy(p => p.Key, StringComparer.Ordinal), t.OrderBy(p => p.Key, StringComparer.Ordinal)));
    }

    [Fact]
    public async Task Too_many_keys_are_refused_by_the_workshop_with_its_code()
    {
        await using var host = await GatewayHost.Start();
        host.Answer("GetCatalogTexts", """{"IsSuccess":false,"Data":null,"Error":"Up to 50 keys at a time","StatusCode":400,"ErrorCode":"validation.out-of-range","Args":{"max":50},"FieldErrors":[{"field":"keys","code":"validation.out-of-range","args":{"max":50},"text":"Up to 50 keys at a time"}]}""");
        // The longest keys the catalog has are 61 characters: the request's line takes 51 of them.
        var keys = Enumerable.Range(10, 51).Select(i => $"item.{new string('x', 54)}{i}").ToList();
        var (status, _, body) = await host.Send(HttpMethod.Get, "/workshop/catalog/texts?locale=ru&" + string.Join("&", keys.Select(k => $"keys={k}")));
        Assert.Equal(keys, host.Given("GetCatalogTexts")!["keys"]!.AsArray().Select(k => (string?)k));
        Assert.Equal((400, "validation.out-of-range", 50), (status, body.GetProperty("errorCode").GetString(), body.GetProperty("args").GetProperty("max").GetInt32()));
        Assert.Equal("keys", body.GetProperty("fieldErrors")[0].GetProperty("field").GetString());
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
    [InlineData(Cards + "&search=schwert&locale=de", false, "de")]
    [InlineData(Studio + "&q=miecz&locale=pl", true, "pl")]
    [InlineData(Cards + "&search=epee&locale=fr", false, "fr")]
    public async Task A_card_is_looked_for_by_its_name_in_any_language_but_english(string path, bool studio, string locale)
    {
        await using var host = await Campaign($"""["{Id}"]""");
        await host.Get(path);
        Assert.Equal(locale, (string?)host.Given("MatchCatalogNames")!["locale"]);
        Assert.Equal([Id], Sent(host, studio)!.AsArray().Select(i => (string?)i));
    }

    [Theory]
    [InlineData(Cards + "&search=меч", false)]
    [InlineData(Cards + "&search=меч&locale=en", false)]
    [InlineData(Cards + "&search=меч&locale=it", false)]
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
