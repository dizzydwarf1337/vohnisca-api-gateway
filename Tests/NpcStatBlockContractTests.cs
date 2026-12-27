using System.Net;
using System.Text;
using System.Text.Json.Nodes;

namespace Tests;

// The NPC as one document over HTTP: it reaches the workshop as it was sent, and its answer the page as it was given.
public class NpcStatBlockContractTests
{
    private const string Id = "70a2ccc2-1013-4d2c-8b69-2782f0ade337";
    private const string Document = """{"name":"Волк","armorClass":null,"skills":[{"skill":"stealth","proficiency":null,"bonus":4}],"specialSpeeds":{"fly":60},"actions":[{"ref":"a","basis":{"ability":"strength","proficient":true,"bonus":0}}]}""";

    private static void Same(string expected, JsonNode? actual) => Assert.True(JsonNode.DeepEquals(JsonNode.Parse(expected), actual), actual?.ToJsonString());

    private static async Task<HttpResponseMessage> Send(GatewayHost host, HttpMethod method, string path, string body)
        => await host.Client.SendAsync(new HttpRequestMessage(method, path) { Content = new StringContent(body, Encoding.UTF8, "application/json") });

    [Theory]
    [InlineData("PUT", $"/npcs/{Id}/stat-block?locale=ru", "SaveNpcStatBlock")]
    [InlineData("POST", "/npcs/stat-block?locale=ru", "SaveNpcStatBlock")]
    [InlineData("POST", "/npcs/stat-block/preview?locale=ru", "PreviewNpcStatBlock")]
    public async Task The_document_reaches_the_workshop_as_it_is(string verb, string path, string method)
    {
        await using var host = await GatewayHost.Start();
        host.AnswerData(method, """{"NpcId":null,"StatBlock":{"Name":"Волк","ArmorClass":null},"Computed":{"ProficiencyBonus":2},"Revision":7}""");
        // The route's Id stands over the body's: a new NPC is never an old one.
        using var answer = await Send(host, new HttpMethod(verb), path, $$"""{"npcId":"{{Guid.Empty}}","statBlock":{{Document}},"expectedRevision":7}""");
        Assert.True(answer.IsSuccessStatusCode, await answer.Content.ReadAsStringAsync());
        var given = host.Given(method)!;
        Same(Document, given["statBlock"]);
        Assert.Equal(("ru", 7), ((string?)given["locale"], (int)given["expectedRevision"]!));
        Assert.Equal(verb == "PUT" ? Id : path.Contains("preview") ? Guid.Empty.ToString() : null, (string?)given["npcId"]);
        var value = JsonNode.Parse(await answer.Content.ReadAsStringAsync())!["value"]!;
        Same("""{"name":"Волк","armorClass":null}""", value["statBlock"]);
        Assert.Equal(7, (int)value["revision"]!);
    }

    [Theory]
    [InlineData($"/npcs/{Id}/stat-block?locale=ru", "GetNpcStatBlock", "npcId", $"\"{Id}\"")]
    [InlineData($"/npcs/{Id}/similar", "SimilarNpc", "npcId", $"\"{Id}\"")]
    [InlineData("/npcs/cr-guide?cr=0.25", "CrGuide", "cr", "0.25")]
    public async Task What_is_asked_in_the_path_reaches_the_workshop(string path, string method, string field, string value)
    {
        await using var host = await GatewayHost.Start();
        host.AnswerData(method, """{"MaxHitPoints":13}""");
        var answer = await host.Get(path);
        Assert.Equal(13, answer.GetProperty("maxHitPoints").GetInt32());
        Same(value, host.Given(method)![field]);
    }

    [Theory]
    [InlineData("/npcs/drafts/class", "DraftNpcByClass", """{"classId":"70a2ccc2-1013-4d2c-8b69-2782f0ade337","level":5}""")]
    [InlineData("/npcs/drafts/random", "RollRandomNpc", """{"cr":5,"role":"guard","filled":{"name":"Волк"}}""")]
    [InlineData("/npcs/parts", "ListNpcParts", """{"kind":"attack","source":"weapons","forNpc":{"cr":5,"abilityScores":{"strength":18}}}""")]
    public async Task What_is_asked_in_the_body_reaches_the_workshop(string path, string method, string body)
    {
        await using var host = await GatewayHost.Start();
        host.AnswerData(method, """{"Items":[]}""");
        using var answer = await Send(host, HttpMethod.Post, path + "?locale=ru", body);
        Assert.Equal(HttpStatusCode.OK, answer.StatusCode);
        var given = host.Given(method)!;
        foreach (var (field, sent) in JsonNode.Parse(body)!.AsObject()) Assert.True(JsonNode.DeepEquals(sent, given[field]), field);
        Assert.Equal("ru", (string?)given["locale"]);
    }

    [Fact]
    public async Task An_npc_without_a_rating_is_in_the_list()
    {
        await using var host = await GatewayHost.Start();
        host.AnswerData("ListNpcs", $$"""{"Items":[{"Id":"{{Id}}","Name":"Мира","CreatureType":"humanoid","ChallengeRating":null,"Visibility":"private","Owner":null,"ImagePath":null}],"Page":1,"PageSize":20,"PagesCount":1,"HasNextPage":false}""");
        var row = (await host.Get("/npcs")).GetProperty("items")[0];
        Assert.Equal(System.Text.Json.JsonValueKind.Null, row.GetProperty("challengeRating").ValueKind);
    }
}
