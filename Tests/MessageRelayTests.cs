using System.Collections;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Nodes;
using Application.Interfaces.RpcClients;

namespace Tests;

// A message beside a string, from a service's bytes to the browser's: what the client says in its own language is made of its args, so
// they come as they were sent — nested messages, lists, terms, names, a person's text whatever it looks like.
public class MessageRelayTests
{
    private static readonly Guid Id = Guid.Parse("11111111-1111-4111-8111-111111111111");

    // As the services write one: no code, args, catalogKey or nameNumber where there is none.
    private const string Attack = """
        {"code":"combat.attack","args":{
           "who":{"code":"log.someone-unseen","text":"Someone unseen"},
           "target":{"name":"Orc 2","catalogKey":"npc.orc","nameNumber":2},
           "attack":{"name":"2026-12-25T18:00:00.000+03:00"},
           "note":"2026-12-25T18:00:00Z",
           "conditions":[],"Kept_Case":-1,"half":2.5,
           "damage":[{"code":"combat.damage","args":{"amount":9,"type":{"term":"damageType.slashing"},"after":["Лира \"<b>\"",{"text":"no code"}]},"text":"9 Slashing"}]},
         "text":"Someone unseen attacks Orc 2"}
        """;

    private const string Plain = """{"text":"The GM's own words"}""";

    // Told in the client's shape: code and args are there and null where the service has none.
    private static void Same(string sent, JsonElement got)
    {
        var expected = JsonNode.Parse(sent)!.AsObject();
        foreach (var name in new[] { "code", "args" }) expected.TryAdd(name, null);
        Assert.True(JsonNode.DeepEquals(expected, JsonNode.Parse(got.GetRawText())), got.GetRawText());
    }

    [Fact]
    public async Task The_log_keeps_the_event_beside_each_line()
    {
        await using var host = await GatewayHost.Start();
        host.AnswerData("GetSession", $$"""
            {"Id":"{{Id}}","Players":[],"Log":[
              {"At":"2026-12-25T18:00:00.1230000Z","UserId":"{{Id}}","CharacterId":null,"Text":"Someone unseen attacks Orc 2","Kind":"combat","Event":{{Attack}}},
              {"At":"2026-12-25T18:00:01+00:00","UserId":"{{Id}}","CharacterId":null,"Text":"The GM's own words","Kind":null,"Event":{{Plain}}},
              {"At":"2026-12-25T18:00:02Z","UserId":"{{Id}}","CharacterId":null,"Text":"An old line","Kind":null}]}
            """);

        var log = (await host.Get($"/sessions/{Id}")).GetProperty("log");

        Same(Attack, log[0].GetProperty("event"));
        Same(Plain, log[1].GetProperty("event"));
        Assert.Equal(JsonValueKind.Null, log[2].GetProperty("event").ValueKind);
        Assert.Equal(["Someone unseen attacks Orc 2", "The GM's own words", "An old line"], log.EnumerateArray().Select(l => l.GetProperty("text").GetString()));
        // The dates themselves are read as dates still.
        Assert.Equal(new DateTime(2026, 12, 25, 18, 0, 0, 123, DateTimeKind.Utc), log[0].GetProperty("at").GetDateTime().ToUniversalTime());
        Assert.Equal(new DateTime(2026, 12, 25, 18, 0, 1, DateTimeKind.Utc), log[1].GetProperty("at").GetDateTime().ToUniversalTime());
    }

    // The services write an answer no deeper than 32 levels (their MaxDepth): that much goes through whole.
    [Fact]
    public async Task A_reason_as_deep_as_a_service_writes_goes_through()
    {
        // The envelope, its data, the log, the line and the message itself are 5; every message in a message is 2 more.
        var message = Plain;
        for (var levels = 5; levels + 2 <= 32; levels += 2) message = $$"""{"code":"common.with-reason","args":{"reason":{{message}}},"text":"why"}""";
        await using var host = await GatewayHost.Start();
        host.AnswerData("GetSession", $$"""{"Id":"{{Id}}","Players":[],"Log":[{"At":"2026-12-25T18:00:00Z","UserId":"{{Id}}","Text":"why","Event":{{message}}}]}""");

        Same(message, (await host.Get($"/sessions/{Id}")).GetProperty("log")[0].GetProperty("event"));
    }

    // Each answer that has messages, by its own route, every place in it filled: none is lost, moved or changed on the way. A list has a
    // gap: the client reads a line's message by the line's index.
    [Theory]
    [InlineData(typeof(SessionData), "GetSession", "/sessions/{0}")]
    [InlineData(typeof(CampaignSessionData), "GetCampaignSession", "/campaigns/{0}/session")]
    [InlineData(typeof(CampaignHistoryData), "GetCampaignHistory", "/campaigns/{0}/sessions")]
    [InlineData(typeof(SessionDashboardData), "GetSessionDashboard", "/sessions/dashboard")]
    [InlineData(typeof(SessionSceneData), "GetScene", "/sessions/{0}/scene")]
    [InlineData(typeof(SessionEncounterData), "GetEncounter", "/sessions/{0}/combat")]
    [InlineData(typeof(DiceRollsData), "GetDiceRolls", "/sessions/{0}/dice")]
    [InlineData(typeof(CombatResultData), "StopMove", "/sessions/{0}/combat/{0}/stop-move", true)]
    [InlineData(typeof(List<TargetOddsData>), "AttackOdds", "/sessions/{0}/tokens/{0}/odds", true)]
    [InlineData(typeof(SpellInfoData), "GetSpellInfo", "/sessions/{0}/spells/{0}")]
    [InlineData(typeof(ItemInfoData), "GetItemInfo", "/sessions/{0}/items/{0}")]
    [InlineData(typeof(CharacterSheetData), "GetCharacterById", "/characters/{0}")]
    [InlineData(typeof(CharacterProgressionData), "GetCharacterProgression", "/characters/{0}/progression")]
    [InlineData(typeof(List<CreationChoiceRow>), "GetCreationOptions", "/characters/creation-options", true)]
    [InlineData(typeof(List<CreationChoiceRow>), "GetLevelUpOptions", "/characters/{0}/level-up-options", true)]
    [InlineData(typeof(CatalogSpellInfo), "GetSpellInfo", "/spells/{0}/info")]
    [InlineData(typeof(CatalogItemInfo), "GetItemInfo", "/items/{0}/info")]
    [InlineData(typeof(InstanceChargesData), "GetInstanceCharges", "/item-instances/{0}/charges?itemId={0}")]
    public async Task Every_message_of_an_answer_comes_through(Type type, string method, string route, bool post = false)
    {
        var count = 0;
        var sent = Filled(type, [])!;
        await using var host = await GatewayHost.Start();
        host.AnswerData(method, sent.ToJsonString());

        var (status, text, body) = await host.Send(post ? HttpMethod.Post : HttpMethod.Get, string.Format(route, Id), post ? new { } : null);

        Assert.True(status == 200, text);
        Assert.True(count > 0);
        Compare(sent, body.GetProperty("value"), "");

        // A service's answer by the shape of the record here: its names in PascalCase, a message of its own in every place for one.
        JsonNode? Filled(Type of, HashSet<Type> above)
        {
            of = Nullable.GetUnderlyingType(of) ?? of;
            if (of == typeof(MessageData)) return JsonNode.Parse(Attack.Replace("Kept_Case\":-1", $"Kept_Case\":{++count}"));
            if (of == typeof(string)) return "";
            if (of == typeof(Guid)) return Id.ToString();
            if (of == typeof(DateTime) || of == typeof(DateTimeOffset)) return "2026-12-25T18:00:00Z";
            if (of == typeof(bool)) return true;
            if (of.IsPrimitive) return 1;
            if (typeof(IDictionary).IsAssignableFrom(of)) return null;
            if (typeof(IEnumerable).IsAssignableFrom(of))
                return above.Contains(Item(of)) ? null : Item(of) == typeof(MessageData) ? new JsonArray(Filled(Item(of), above), null, Filled(Item(of), above)) : new JsonArray(Filled(Item(of), above));
            if (of.Assembly != typeof(MessageData).Assembly || above.Contains(of)) return null;
            HashSet<Type> under = [.. above, of];
            return new JsonObject(of.GetProperties(BindingFlags.Public | BindingFlags.Instance).Select(p => KeyValuePair.Create(p.Name, Filled(p.PropertyType, under))));
        }

        static Type Item(Type list) => list.IsArray ? list.GetElementType()! : list.GetGenericArguments()[0];

        static void Compare(JsonNode? sent, JsonElement got, string at)
        {
            switch (sent)
            {
                case JsonObject message when message.ContainsKey("text"):
                    Same(message.ToJsonString(), got);
                    break;
                case JsonObject record:
                    foreach (var (name, value) in record) Compare(value, got.GetProperty(JsonNamingPolicy.CamelCase.ConvertName(name)), $"{at}.{name}");
                    break;
                case JsonArray list:
                    Assert.Equal((at, list.Count), (at, got.GetArrayLength()));
                    for (var i = 0; i < list.Count; i++) Compare(list[i], got[i], $"{at}[{i}]");
                    break;
                case null:
                    Assert.Equal((at, JsonValueKind.Null), (at, got.ValueKind));
                    break;
            }
        }
    }
}
