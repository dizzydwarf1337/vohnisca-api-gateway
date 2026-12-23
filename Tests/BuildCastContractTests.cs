using System.Text.Json;
using Application.Commands.User.Session.CastSpell;
using Application.Commands.User.Session.PreviewCast;
using Application.Interfaces.RpcClients;
using static Tests.FeatureContractTests;

namespace Tests;

// Contract 15: a typed weapon proficiency, cast modifiers on the
// character and the spell, the Ids a cast and its preview send, and the preview's numbers.
public class BuildCastContractTests
{
    [Fact]
    public void A_weapon_proficiency_reaches_the_frontend_typed()
    {
        var typed = Relayed<List<WeaponProficiencyData>>("""
            [{"category":"Martial","weapon":null,"properties":["Finesse","Light"]},
             {"category":null,"weapon":{"key":"0b6c1f2e-2a8f-4d4e-9d63-0f7a5b1c2d3e","name":"Hand Crossbow"},"properties":[]}]
            """);
        Assert.Equal("Martial", typed[0].GetProperty("category").GetString());
        Assert.Equal(new[] { "Finesse", "Light" }, typed[0].GetProperty("properties").EnumerateArray().Select(p => p.GetString()!));
        Assert.Equal("0b6c1f2e-2a8f-4d4e-9d63-0f7a5b1c2d3e", typed[1].GetProperty("weapon").GetProperty("key").GetString());
        Assert.Equal("Hand Crossbow", typed[1].GetProperty("weapon").GetProperty("name").GetString());
        Assert.False(typed[1].TryGetProperty("legacy", out _));
    }

    [Fact]
    public void Cast_modifiers_reach_the_frontend_on_the_character_and_the_spell()
    {
        var careful = Guid.NewGuid();
        var spell = Relayed<SessionSpellData>($$"""
            {"id":"{{Guid.NewGuid()}}","name":"Fireball","level":3,"ritual":false,"concentration":false,"freeUsesLeft":null,
             "ritualOnly":false,"castingTime":"Action","range":"150 feet","effect":null,"castModifiers":["{{careful}}"]}
            """);
        Assert.Equal(careful, spell.GetProperty("castModifiers")[0].GetGuid());

        var modifier = Relayed<CastModifierData>($$"""
            {"id":"{{careful}}","label":"Careful Spell","cost":{"resource":"sorceryPoints","amount":1},"stacks":false}
            """);
        Assert.Equal(("Careful Spell", "sorceryPoints", 1, false), (modifier.GetProperty("label").GetString(),
            modifier.GetProperty("cost").GetProperty("resource").GetString(), modifier.GetProperty("cost").GetProperty("amount").GetInt32(),
            modifier.GetProperty("stacks").GetBoolean()));

        var preview = Relayed<CastNumbersData>("""{"rangeFeet":300,"durationSeconds":120,"targets":2}""");
        Assert.Equal((300, 120d, 2), (preview.GetProperty("rangeFeet").GetInt32(), preview.GetProperty("durationSeconds").GetDouble(),
            preview.GetProperty("targets").GetInt32()));
        // A Self spell, an instantaneous one: no such number.
        Assert.Equal(JsonValueKind.Null, Relayed<CastNumbersData>("""{"rangeFeet":null,"durationSeconds":null,"targets":null}""")
            .GetProperty("durationSeconds").ValueKind);
    }

    [Fact]
    public async Task A_cast_and_its_preview_send_the_chosen_cast_modifiers()
    {
        var (careful, asked) = (Guid.NewGuid(), Guid.NewGuid());
        var cast = new CastSpellCommand
        {
            SessionId = Guid.NewGuid(), CharacterId = Guid.NewGuid(), SpellId = Guid.NewGuid(), SlotLevel = 3,
            CastModifiers = [careful], Decisions = [new CastDecisionData(asked, Text: "a deva")], Token = "verified-token",
        };
        var (_, request, _, _) = await Sent(client => client.CastSpell(cast, "verified-token"), new { Log = new[] { "cast" } });
        Assert.Equal(careful, request.GetProperty("castModifiers")[0].GetGuid());
        var decision = Assert.Single(request.GetProperty("decisions").EnumerateArray()).EnumerateObject()
            .ToDictionary(p => p.Name, p => p.Value, StringComparer.OrdinalIgnoreCase);
        Assert.Equal((asked, "a deva"), (decision["key"].GetGuid(), decision["text"].GetString()));

        var numbers = new PreviewCastCommand
        {
            SessionId = Guid.NewGuid(), CharacterId = Guid.NewGuid(), SpellId = Guid.NewGuid(), SlotLevel = 3,
            CastModifiers = [careful], Token = "verified-token",
        };
        var (method, sent, _, _) = await Sent(client => client.PreviewCast(numbers, "verified-token"),
            new { RangeFeet = 60, DurationSeconds = (double?)null, Targets = 1 });
        Assert.Equal("PreviewCast", method);
        Assert.Equal((careful, 3), (sent.GetProperty("castModifiers")[0].GetGuid(), sent.GetProperty("slotLevel").GetInt32()));
    }
}
