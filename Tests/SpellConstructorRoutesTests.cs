using System.Net;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Tests;

// The spell editor's data through the gateway: it carries the rules, the teleport, the class lists and the schema, and reads none of them.
public class SpellConstructorRoutesTests
{
    private const string Id = "8a1f3c52-6d0e-4b7a-9c21-5e4f7a8b9c0d";
    private const string Rules = """{"version":2,"activations":[{"cost":"Action","requires":[]}],"choices":[]}""";
    private const string Teleport = """{"kind":"door","rangeFeet":500,"collisionDamage":"4d6"}""";

    [Fact]
    public async Task The_schema_reaches_the_client_as_the_workshop_wrote_it()
    {
        const string schema = """{"version":2,"roots":{"automation":"EffectDefinition"},"types":{"A":{"fields":[{"name":"key","declares":"choice","default":null}]}},"enums":{"ActionCost":["Action"]}}""";
        await using var host = await GatewayHost.Start();
        host.AnswerData("GetSpellAutomationSchema", schema);
        Assert.True(JsonElement.DeepEquals(JsonDocument.Parse(schema).RootElement, await host.Get("/spells/automation-schema")));
    }

    [Fact]
    public async Task A_schema_that_was_refused_keeps_the_refusals_status()
    {
        await using var host = await GatewayHost.Start();
        host.Answer("GetSpellAutomationSchema", """{"IsSuccess":false,"Data":null,"Error":"Forbidden","StatusCode":403}""");
        var refused = await host.Send(HttpMethod.Get, "/spells/automation-schema");
        Assert.Equal((403, "Forbidden", JsonValueKind.Null),
            (refused.Status, refused.Body.GetProperty("error").GetString(), refused.Body.GetProperty("value").ValueKind));

        host.Client.DefaultRequestHeaders.Clear();
        var stranger = await host.Send(HttpMethod.Get, "/spells/automation-schema");
        Assert.Equal((401, "common.unauthorized"), (stranger.Status, stranger.Body.GetProperty("errorCode").GetString()));
    }

    [Fact]
    public async Task A_spells_teleport_classes_and_identity_reach_the_client()
    {
        await using var host = await GatewayHost.Start();
        host.AnswerData("GetSpellById", $$"""
            {"Id":"{{Id}}","Name":"Mine","Automation":{{Rules}},"Teleport":{{Teleport}},"Identity":"{{Id}}",
             "Classes":[{"Id":"{{Id}}","Name":"Wizard","CatalogKey":"class.wizard","IsEditable":true}]}
            """);
        var spell = await host.Get($"/spells/{Id}");
        Assert.True(JsonElement.DeepEquals(JsonDocument.Parse(Rules).RootElement, spell.GetProperty("automation")));
        Assert.True(JsonElement.DeepEquals(JsonDocument.Parse(Teleport).RootElement, spell.GetProperty("teleport")));
        Assert.Equal(Id, spell.GetProperty("identity").GetString());
        var @class = spell.GetProperty("classes")[0];
        Assert.Equal((Id, "Wizard", "class.wizard"),
            (@class.GetProperty("id").GetString(), @class.GetProperty("name").GetString(), @class.GetProperty("catalogKey").GetString()));
        Assert.True(@class.GetProperty("isEditable").GetBoolean());
    }

    [Theory]
    [InlineData("/spells", "ListSpells")]
    [InlineData("/npcs", "ListNpcs")]
    public async Task A_rows_identity_reaches_the_client(string path, string method)
    {
        await using var host = await GatewayHost.Start();
        host.AnswerData(method, $$"""{"Page":1,"PageSize":50,"HasNextPage":false,"PagesCount":1,"Items":[{"Id":"{{Id}}","Name":"x","Identity":"{{Id}}"}]}""");
        Assert.Equal(Id, (await host.Get(path)).GetProperty("items")[0].GetProperty("identity").GetString());
    }

    [Theory]
    [InlineData("POST", "/spells", "CreateSpell")]
    [InlineData("PUT", $"/spells/{Id}", "UpdateSpell")]
    public async Task What_the_editor_saves_reaches_the_workshop(string verb, string path, string method)
    {
        await using var host = await GatewayHost.Start();
        await Send(host, verb, path, $$"""{"name":"Mine","automation":{{Rules}},"teleport":{{Teleport}},"classIds":["{{Id}}"]}""");
        var given = host.Given(method)!;
        Assert.True(JsonNode.DeepEquals(JsonNode.Parse(Rules), given["automation"]));
        Assert.True(JsonNode.DeepEquals(JsonNode.Parse(Teleport), given["teleport"]));
        Assert.Equal([Id], given["classIds"]!.AsArray().Select(c => (string)c!));

        await Send(host, verb, path, """{"name":"Mine","clearAutomation":true,"clearTeleport":true,"classIds":[]}""");
        given = host.Given(method)!;
        Assert.True((bool)given["clearAutomation"]! && (bool)given["clearTeleport"]!);
        Assert.Empty(given["classIds"]!.AsArray());

        await Send(host, verb, path, """{"name":"Mine"}""");
        given = host.Given(method)!;
        Assert.False(given.ContainsKey("automation") || given.ContainsKey("teleport") || given.ContainsKey("classIds"));
    }

    [Fact]
    public async Task A_payload_deeper_than_the_services_read_is_a_bad_request()
    {
        var deep = string.Concat(Enumerable.Repeat("[", 70)) + string.Concat(Enumerable.Repeat("]", 70));
        await using var host = await GatewayHost.Start();
        Assert.Equal(HttpStatusCode.BadRequest, await Send(host, "POST", "/spells", $$"""{"automation":{{deep}}}"""));
        Assert.Null(host.Given("CreateSpell"));
    }

    private static async Task<HttpStatusCode> Send(GatewayHost host, string verb, string path, string payload)
    {
        using var form = new MultipartFormDataContent { { new StringContent(payload), "payload" } };
        using var request = new HttpRequestMessage(new HttpMethod(verb), path) { Content = form };
        using var answer = await host.Client.SendAsync(request);
        return answer.StatusCode;
    }
}
