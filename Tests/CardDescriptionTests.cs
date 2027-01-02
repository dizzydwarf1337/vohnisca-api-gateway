using System.Text.Json;
using System.Text.Json.Nodes;
using Application.Core.Requests;
using Application.Interfaces.RpcClients;
using Application.Queries.User.Campaign.Campaign.ListMyCampaigns;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Tests;

// A card with a name of the campaign's own hides its catalog entry, and refData.descriptionKey names that entry: the key is for the
// gateway, which translates the description by it. Reaching the browser, it tells a player what the item is.
public class CardDescriptionTests
{
    private const string Id = "70a2ccc2-1013-4d2c-8b69-2782f0ade337";
    private const string Humming = "It hums at night.";
    private const string Russian = "Гудит по ночам.";
    private const string Texts = $$$"""{"Locale":"ru","Texts":{"item.zqblade":{"{{{Humming}}}":"{{{Russian}}}","It is cold.":"Он холодный."} } }""";

    private static string Card(string more = "", string description = Humming, string key = "item.zqblade")
        => $$"""{"id":"{{Id}}","campaignId":"{{Id}}","kind":"item","title":"Old sword","refId":null,"refData":{"rarity":"rare","description":"{{description}}","descriptionKey":"{{key}}"} {{more}} }""";

    private static readonly string Holder = Card($$""","children":[{{Card($$""","children":[{{Card()}}]""")}}]""");
    private static readonly string Stash = $$"""{"id":"{{Id}}","campaignId":"{{Id}}","title":"Stash","coins":{"gp":1},"refData":{"description":"{{Humming}}","descriptionKey":"item.zqblade"},"items":[{{Holder}}]}""";

    // A card wherever the campaign service has ever put one, under a method's name the test need not know.
    private static readonly string Anything = $$"""
        {"isSuccess":true,"statusCode":200,"page":1,"pageSize":50,"total":1,"card":{{Holder}},"cards":[{{Holder}}],"items":[{{Holder}}],"stash":{{Stash}},"stashes":[{{Stash}}],
         "result":{{Holder}},"plan":{"id":"{{Id}}","steps":[{"materials":[{"card":{{Holder}} }]}]} }
        """;

    public static readonly TheoryData<string?, string> Readers = new()
    {
        { null, "answers" }, { "en", "answers" }, { "it", "answers" }, { "ru", "answers" }, { "pl", "answers" }, { "ru", "refuses" }, { "ru", "is down" },
    };

    // Every method there is, so that one added later is looked at too.
    [Theory]
    [MemberData(nameof(Readers))]
    public async Task No_answer_of_the_campaign_service_carries_the_key_of_a_hidden_entry(string? locale, string workshop)
    {
        await using var host = await GatewayHost.Start(down: workshop == "is down" ? "Workshop" : null);
        host.AnyAnswer = Anything;
        if (workshop == "refuses") host.Refused["GetCatalogTexts"] = """{"code":-32000,"message":"No"}""";
        else host.AnswerData("GetCatalogTexts", Texts);
        using var scope = host.Services.CreateScope();
        var http = scope.ServiceProvider.GetRequiredService<IHttpContextAccessor>();
        http.HttpContext = new DefaultHttpContext { Request = { QueryString = new QueryString(locale is null ? "" : $"?locale={locale}") } };
        var campaign = scope.ServiceProvider.GetRequiredService<ICampaignRpcClient>();

        var withCards = 0;
        foreach (var method in typeof(ICampaignRpcClient).GetMethods())
        {
            var call = (Task)method.Invoke(campaign, method.GetParameters().Select(p => Some(p.ParameterType)).ToArray())!;
            await call;
            var result = call.GetType().GetProperty("Result")!.GetValue(call)!;
            var type = result.GetType();
            Assert.True((bool)type.GetProperty("IsSuccess")!.GetValue(result)!, $"{method.Name}: {type.GetProperty("Error")!.GetValue(result)}");

            var text = JsonSerializer.Serialize(type.GetProperty("Data")!.GetValue(result), Web);
            Assert.False(text.Contains("descriptionKey", StringComparison.OrdinalIgnoreCase) || text.Contains("zqblade"), $"{method.Name} tells the entry: {text}");
            if (!text.Contains("\"rarity\"")) continue;
            withCards++;
            Assert.Contains(locale is "ru" or "pl" && workshop == "answers" ? Russian : Humming, text);
        }
        // Otherwise the cards were lost on the way to the types, and nothing above was checked.
        Assert.True(withCards > 70, $"only {withCards} answers had a card");
    }

    private static readonly JsonSerializerOptions Web = new(JsonSerializerDefaults.Web) { Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

    private static object? Some(Type type)
        => type == typeof(string) ? "x"
            : type == typeof(JsonElement) ? JsonSerializer.SerializeToElement(new { })
            : type == typeof(IFilterSpecification) ? new ListMyCampaignsFilterSpecification()
            : Nullable.GetUnderlyingType(type) is not null ? null
            : type.IsArray ? Array.CreateInstance(type.GetElementType()!, 0)
            : type.IsValueType || type.GetConstructor(Type.EmptyTypes) is not null ? Activator.CreateInstance(type)
            : type.GetConstructors().First().Invoke([.. type.GetConstructors().First().GetParameters().Select(p => Some(p.ParameterType))]);

    // The browser's own way to a card: what it reads, and what it does with one.
    [Theory]
    [InlineData("GET", $"/campaign-cards/{Id}", "GetCampaignCard", null)]
    [InlineData("GET", $"/campaigns/{Id}/cards", "ListCampaignCards", null)]
    [InlineData("GET", $"/campaigns/{Id}/cards?paged=true", "ListCampaignCards", null)]
    [InlineData("GET", $"/campaigns/{Id}/item-cards", "ListItemCards", null)]
    [InlineData("GET", $"/campaigns/{Id}/item-cards?containerId={Id}", "ListItemCards", null)]
    [InlineData("GET", $"/campaigns/{Id}/stashes", "ListStashes", null)]
    [InlineData("GET", $"/stashes/{Id}", "GetStash", null)]
    [InlineData("GET", $"/campaign-cards/{Id}/hidden-contents", "ListHiddenContents", null)]
    [InlineData("POST", $"/campaign-item-cards/{Id}/pick", "PickItemCard", $$"""{"characterId":"{{Id}}"}""")]
    [InlineData("POST", $"/campaign-item-cards/{Id}/give", "GiveItem", $$"""{"targets":[{"characterId":"{{Id}}","quantity":1}]}""")]
    [InlineData("POST", $"/campaign-item-cards/{Id}/give", "GiveItemCardToCharacter", $$"""{"characterId":"{{Id}}"}""")]
    [InlineData("POST", $"/campaign-item-cards/{Id}/move", "MoveItemCard", "{}")]
    [InlineData("POST", $"/campaign-item-cards/{Id}/take-back", "TakeBackItem", "{}")]
    [InlineData("POST", $"/campaign-cards/{Id}/open", "OpenContainer", """{"itemIds":[]}""")]
    [InlineData("POST", $"/campaigns/{Id}/loot", "PlaceLoot", "{}")]
    [InlineData("PUT", $"/campaign-cards/{Id}", "UpdateCampaignCard", """{"title":"Old sword"}""")]
    [InlineData("PUT", $"/campaign-cards/{Id}/visibility", "SetCampaignCardVisibility", """{"isPublic":true}""")]
    public async Task The_browser_gets_the_description_and_never_its_key(string verb, string path, string method, string? body)
    {
        await using var host = await GatewayHost.Start();
        host.AnyAnswer = Anything;
        host.AnswerData("GetCharacterById", $$"""{"Id":"{{Id}}","Access":"Owner"}""");
        host.AnswerData("GetCatalogTexts", Texts);

        foreach (var (query, description) in new[] { ("", Humming), ("locale=en", Humming), ("locale=ru", Russian) })
        {
            var (status, _, answer) = await host.Send(new HttpMethod(verb), path + (path.Contains('?') ? "&" : "?") + query, body is null ? null : JsonNode.Parse(body));
            var text = JsonSerializer.Serialize(answer, Web);
            Assert.True(status == 200, text);
            Assert.NotNull(host.Given(method));
            Assert.Contains(description, text);
            Assert.DoesNotContain("descriptionKey", text);
            Assert.DoesNotContain("zqblade", text);
        }
    }

    private static async Task<(GatewayHost Host, string?[] Told)> InRussian(string[] cards, Action<GatewayHost> workshop)
    {
        var host = await GatewayHost.Start();
        host.Answer("ListItemCards", $$"""{"items":[{{string.Join(',', cards)}}]}""");
        workshop(host);
        var list = await host.Get($"/campaigns/{Id}/item-cards?locale=ru");
        return (host, list.EnumerateArray().Select(c => c.GetProperty("refData").GetProperty("description").GetString()).ToArray());
    }

    [Fact]
    public async Task A_description_is_translated_whole_or_left_in_english()
    {
        var (host, told) = await InRussian(
        [
            Card(description: @"It hums at night.\n\nIt is cold."), Card(description: @"It hums at night.\nThe master wrote this."), Card(description: "It holds things.", key: "item.chest"),
        ], h => h.AnswerData("GetCatalogTexts", Texts));
        await using var _ = host;

        Assert.Equal(["Гудит по ночам.\n\nОн холодный.", "It hums at night.\nThe master wrote this.", "It holds things."], told);
    }

    // The workshop is asked in the reader's language, whichever it is but English; a language it doesn't know is English.
    [Theory]
    [InlineData("pl", "pl")]
    [InlineData("de", "de")]
    [InlineData("it", null)]
    [InlineData("en", null)]
    public async Task A_description_is_asked_for_in_the_readers_language(string locale, string? asked)
    {
        await using var host = await GatewayHost.Start();
        host.Answer("ListItemCards", $$"""{"items":[{{Card()}}]}""");
        host.AnswerData("GetCatalogTexts", Texts);

        await host.Get($"/campaigns/{Id}/item-cards?locale={locale}");

        Assert.Equal(asked, (string?)host.Given("GetCatalogTexts")?["locale"]);
    }

    // The workshop takes fifty keys at a time.
    [Theory]
    [InlineData(50, 1)]
    [InlineData(51, 2)]
    public async Task The_whole_answer_is_asked_for_at_once(int cards, int requests)
    {
        // Two cards of each entry: a key is asked for once.
        var (host, told) = await InRussian([.. Enumerable.Range(0, cards * 2).Select(i => Card(key: $"item.k{i % cards}"))], h => h.Answers["GetCatalogTexts"] = _ =>
        {
            var texts = h.Given("GetCatalogTexts")!["keys"]!.AsArray().ToDictionary(k => (string)k!, k => new Dictionary<string, string> { [Humming] = $"По-русски {k}" });
            return Task.FromResult($$"""{"IsSuccess":true,"Data":{{JsonSerializer.Serialize(new { Locale = "ru", Texts = texts })}} }""");
        });
        await using var _ = host;

        Assert.Equal(Enumerable.Range(0, cards * 2).Select(i => $"По-русски item.k{i % cards}"), told);
        Assert.Equal(requests, host.Asked.Count(a => a.Method == "GetCatalogTexts"));
        Assert.All(host.Asked.Where(a => a.Method == "GetCatalogTexts"), a => Assert.True(a.Params["keys"]!.AsArray().Count <= 50 && (string?)a.Params["locale"] == "ru"));
    }

    [Fact]
    public async Task A_silent_workshop_does_not_keep_the_cards_waiting()
    {
        var clock = System.Diagnostics.Stopwatch.StartNew();
        var (host, told) = await InRussian([Card()], h => h.Answers["GetCatalogTexts"] = async ct => { await Task.Delay(TimeSpan.FromSeconds(30), ct); return "{}"; });
        await using var _ = host;

        Assert.Equal([Humming], told);
        Assert.True(clock.Elapsed < TimeSpan.FromSeconds(15), $"{clock.Elapsed}");
        Assert.Contains(host.Log, l => l.Level == LogLevel.Warning && l.Text.Contains("stay in English"));
    }

    // Nothing hidden, nothing to translate by: the site does it itself, by the card's own catalogKey.
    [Fact]
    public async Task The_workshop_is_not_asked_about_a_card_whose_entry_is_known()
    {
        await using var host = await GatewayHost.Start();
        host.Answer("GetCampaignCard", $$$"""{"card":{"id":"{{{Id}}}","refData":{"name":"Zqblade","catalogKey":"item.zqblade","description":"{{{Humming}}}"} } }""");

        var card = await host.Get($"/campaign-cards/{Id}?locale=ru");

        Assert.Equal((Humming, "item.zqblade"), (card.GetProperty("refData").GetProperty("description").GetString(), card.GetProperty("refData").GetProperty("catalogKey").GetString()));
        Assert.Equal(["GetCampaignCard"], host.Asked.Select(a => a.Method));
    }
}
