using System.Text.Json;
using Application.Commands.User.Session.AnswerReaction;
using Application.Commands.User.Session.CastSpell;
using Application.Commands.User.Session.ReadySpell;
using Application.Commands.User.Session.UseOngoingAction;
using Application.Interfaces.RpcClients;
using Newtonsoft.Json;
using JsonSerializer = System.Text.Json.JsonSerializer;

namespace Tests;

public class SpellSessionContractTests
{
    private static readonly JsonSerializerOptions Web = new(JsonSerializerDefaults.Web);

    [Fact]
    public void Readying_has_the_source_and_cost_but_no_release_targets()
    {
        const string payload = """
            {"source":"Wizard","targetCount":3,"castModifiers":["6f1d3c2a-0b7e-4d1a-9a55-5e1c7d2b9f00"],"metamagic":["subtle"],"targetTokenIds":[],"trigger":"when the gate opens"}
            """;
        var command = JsonSerializer.Deserialize<ReadySpellCommand>(payload, Web)!;
        using var rpc = JsonDocument.Parse(RpcPayload.Serialize(command));
        Assert.Equal("Wizard", rpc.RootElement.GetProperty("source").GetString());
        Assert.Equal(3, rpc.RootElement.GetProperty("targetCount").GetInt32());
        Assert.Equal("6f1d3c2a-0b7e-4d1a-9a55-5e1c7d2b9f00", rpc.RootElement.GetProperty("castModifiers")[0].GetString());
        // Contract 15: the Metamagic keys are gone; an old client's are not relayed.
        Assert.False(rpc.RootElement.TryGetProperty("metamagic", out _));
        Assert.False(rpc.RootElement.TryGetProperty("targetTokenIds", out _));
    }

    [Fact]
    public void Release_preserves_target_order_and_aim_like_cast_but_cannot_replace_the_paid_spell()
    {
        var first = Guid.NewGuid();
        var second = Guid.NewGuid();
        var payload = JsonSerializer.Serialize(new
        {
            targetTokenIds = new[] { first, second, first }, aimCol = 2.5, aimRow = 4,
            companionCol = 3, companionRow = 4, sparedTokenIds = new[] { second },
            mode = "normal", damageType = "cold", choice = "arcana",
        });
        using var expected = JsonDocument.Parse(payload);
        var release = JsonSerializer.Deserialize<AnswerReactionCommand>(payload, Web)!;
        release.OptionId = "release";
        using var rpc = JsonDocument.Parse(RpcPayload.Serialize(release));
        var cast = JsonSerializer.Deserialize<CastSpellCommand>(payload, Web)!;
        using var immediate = JsonDocument.Parse(RpcPayload.Serialize(cast));
        foreach (var field in expected.RootElement.EnumerateObject())
        {
            Assert.True(JsonElement.DeepEquals(field.Value, rpc.RootElement.GetProperty(field.Name)), field.Name);
            Assert.True(JsonElement.DeepEquals(field.Value, immediate.RootElement.GetProperty(field.Name)), field.Name);
        }
        foreach (var key in new[] { "spellId", "slotLevel", "source", "metamagic" })
            Assert.False(rpc.RootElement.TryGetProperty(key, out _));
    }

    [Fact]
    public void Older_answers_do_not_acquire_new_rpc_parameters()
    {
        var request = new AnswerReactionCommand { SessionId = Guid.NewGuid(), OfferId = Guid.NewGuid(), OptionId = "slot:3" };
        using var rpc = JsonDocument.Parse(RpcPayload.Serialize(request));
        Assert.Equal(new[] { "isSysRequest", "offerId", "optionId", "sessionId" },
            rpc.RootElement.EnumerateObject().Select(x => x.Name).Order());
    }

    [Fact]
    public void An_ongoing_action_names_its_cast_and_action_and_the_character_shows_it()
    {
        var request = new UseOngoingActionCommand
        {
            SessionId = Guid.NewGuid(), CharacterId = Guid.NewGuid(), CastId = Guid.NewGuid(), ActionId = Guid.NewGuid(),
            TargetTokenIds = [Guid.NewGuid()],
        };
        using var rpc = JsonDocument.Parse(RpcPayload.Serialize(request));
        Assert.Equal(new[] { "actionId", "castId", "characterId", "isSysRequest", "sessionId", "targetTokenIds" },
            rpc.RootElement.EnumerateObject().Select(x => x.Name).Order());

        var cast = Guid.NewGuid();
        var row = AsHttp<OngoingActionData>($$"""
            {"castId":"{{cast}}","actionId":"{{Guid.NewGuid()}}","effect":"Hunter's Mark","label":"Move the mark",
             "cost":"bonusAction","rangeFeet":90}
            """);
        Assert.Equal(cast, row.GetProperty("castId").GetGuid());
        Assert.Equal(("bonusAction", 90), (row.GetProperty("cost").GetString(), row.GetProperty("rangeFeet").GetInt32()));

        // Step 12 (Q4): an action with an area says what it fills and is aimed at a cell.
        var aimed = new UseOngoingActionCommand
        {
            SessionId = Guid.NewGuid(), CharacterId = Guid.NewGuid(), CastId = Guid.NewGuid(), ActionId = Guid.NewGuid(),
            AimCol = 4.5, AimRow = 7.5,
        };
        using var aimedRpc = JsonDocument.Parse(RpcPayload.Serialize(aimed));
        Assert.Equal((4.5, 7.5), (aimedRpc.RootElement.GetProperty("aimCol").GetDouble(), aimedRpc.RootElement.GetProperty("aimRow").GetDouble()));
        var area = AsHttp<OngoingActionData>($$"""
            {"castId":"{{cast}}","actionId":"{{Guid.NewGuid()}}","effect":"Flaming Sphere","label":"Move the sphere",
             "cost":"bonusAction","rangeFeet":30,"area":{"shape":"sphere","size":5,"width":5,"origin":"point","selection":"all"},
             "pick":"point","movesFeet":20,"nearZone":5}
            """);
        Assert.Equal(("sphere", 5, "point"), (area.GetProperty("area").GetProperty("shape").GetString(),
            area.GetProperty("area").GetProperty("size").GetInt32(), area.GetProperty("pick").GetString()));
        Assert.Equal((20, 5), (area.GetProperty("movesFeet").GetInt32(), area.GetProperty("nearZone").GetInt32()));
        Assert.False(area.GetProperty("carries").GetBoolean());
        var carried = AsHttp<OngoingActionData>($$"""
            {"castId":"{{cast}}","actionId":"{{Guid.NewGuid()}}","effect":"Telekinesis","label":"Telekinesis",
             "cost":"magic","rangeFeet":60,"pick":"creature","movesFeet":30,"carries":true}
            """);
        Assert.Equal((30, true), (carried.GetProperty("movesFeet").GetInt32(), carried.GetProperty("carries").GetBoolean()));
    }

    [Fact]
    public void Encounter_includes_deadline_and_held_spell_without_pending_cast_internals()
    {
        var spell = Guid.NewGuid();
        var value = AsHttp<SessionEncounterData>($$$"""
            {"encounter":{"serverNowUtc":"2026-01-01T10:00:00Z","pendingCast":{"secret":"private"},
             "offers":[{"heldSpellId":"{{{spell}}}","expiresAtUtc":"2026-01-01T10:01:00Z"}]}}
            """).GetProperty("encounter");
        var offer = value.GetProperty("offers")[0];
        Assert.Equal(spell, offer.GetProperty("heldSpellId").GetGuid());
        Assert.Equal(TimeSpan.FromMinutes(1), offer.GetProperty("expiresAtUtc").GetDateTime() - value.GetProperty("serverNowUtc").GetDateTime());
        Assert.False(value.TryGetProperty("pendingCast", out _));
    }

    [Fact]
    public void Session_preserves_custom_travel_rules()
    {
        var portal = AsHttp<SessionSpellData>("""
            {"name":"Moon bridge","effect":{"teleport":"destination","portalRadiusFeet":10}}
            """).GetProperty("effect");
        Assert.Equal(10, portal.GetProperty("portalRadiusFeet").GetInt32());
        var group = AsHttp<SessionSpellData>("""
            {"name":"Far shore","effect":{"teleport":"destination","groupLimit":3,
                "requiresFamiliarity":true,"companionRangeFeet":15}}
            """).GetProperty("effect");
        Assert.Equal(3, group.GetProperty("groupLimit").GetInt32());
        Assert.True(group.GetProperty("requiresFamiliarity").GetBoolean());
        Assert.Equal(15, group.GetProperty("companionRangeFeet").GetInt32());
    }

    [Fact]
    public void Session_displays_source_specific_stats_teleport_and_silence()
    {
        var classId = Guid.NewGuid();
        var spell = AsHttp<SessionSpellData>($$$"""
            {"sources":[{"classId":"{{{classId}}}","attackBonus":7,"saveDc":15}],
             "effect":{"teleport":"visible","teleportRangeFeet":30}}
            """);
        var source = spell.GetProperty("sources")[0];
        Assert.Equal(classId, source.GetProperty("classId").GetGuid());
        Assert.Equal(7, source.GetProperty("attackBonus").GetInt32());
        Assert.Equal(15, source.GetProperty("saveDc").GetInt32());
        Assert.Equal("visible", spell.GetProperty("effect").GetProperty("teleport").GetString());
        Assert.Equal(30, spell.GetProperty("effect").GetProperty("teleportRangeFeet").GetInt32());
        var area = AsHttp<SceneAreaData>("""{"effect":{"silence":true}}""");
        Assert.True(area.GetProperty("effect").GetProperty("silence").GetBoolean());
    }

    // zone-holes (Plant Growth): the squares a zone leaves out reach the frontend, so it doesn't paint them.
    [Fact]
    public void The_squares_a_zone_leaves_out_reach_the_frontend()
    {
        var area = AsHttp<SceneAreaData>("""{"excluded":[[3,4],[5,6]]}""");
        Assert.Equal([[3, 4], [5, 6]], area.GetProperty("excluded").EnumerateArray()
            .Select(c => c.EnumerateArray().Select(n => n.GetInt32()).ToArray()).ToArray());
    }

    private static JsonElement AsHttp<T>(string wire)
        => JsonSerializer.SerializeToElement(JsonConvert.DeserializeObject<T>(wire), Web);
}
