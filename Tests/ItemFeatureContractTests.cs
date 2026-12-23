using System.Text.Json;
using Application.Commands.User.Session.UseItemCapability;
using Application.Interfaces.RpcClients;
using static Tests.FeatureContractTests;

namespace Tests;

// Stage 9 (11-stages-7-9-contract, clarifications 13, 16, 19): an item's capabilities reach the frontend as usable features
// with their attunement and the server's word on them, its light as lightSource, and UseItemCapability goes as sent.
public class ItemFeatureContractTests
{
    [Fact]
    public void An_items_features_and_light_reach_the_frontend()
    {
        var (instance, capability) = (Guid.NewGuid(), Guid.NewGuid());
        var row = Relayed<InventoryRowData>($$"""
            {"itemId":"{{instance}}","name":"Wand of Magic Missiles","kind":"gear","quantity":1,"light":false,"instanceId":"{{instance}}",
             "features":[{"id":"{{capability}}","name":"Magic Missile","cost":"action","resources":[{"type":"charges","sourceId":"{{instance}}"}],
               "left":7,"aim":{"pick":"creature","count":3,"range":120,"relation":"enemy","area":null},
               "choices":[{"key":"{{Guid.NewGuid()}}","kind":8,"when":0,"perTarget":false,"required":true,"min":1,"max":3,"options":[],
                 "values":[],"budget":null,"capPerTarget":null,"label":"Charges to spend"}],
               "attunement":"none","canUseNow":false,"why":"No charges left","manual":["The GM rolls 1d20 on the last charge"],
               "spell":{"id":"{{capability}}","name":"Magic Missile","level":1},"spellLevel":{"base":1,"perCharge":1,"charges":"{{instance}}"} }],
             "lightSource":{"brightFeet":20,"dimFeet":20},"throwRangeFeet":20 }
            """);

        var feature = Assert.Single(row.GetProperty("features").EnumerateArray());
        Assert.Equal((capability, "none", false, "No charges left"), (feature.GetProperty("id").GetGuid(),
            feature.GetProperty("attunement").GetString(), feature.GetProperty("canUseNow").GetBoolean(), feature.GetProperty("why").GetString()));
        var charges = Assert.Single(feature.GetProperty("resources").EnumerateArray());
        Assert.Equal(("charges", instance), (charges.GetProperty("type").GetString(), charges.GetProperty("sourceId").GetGuid()));
        var choice = Assert.Single(feature.GetProperty("choices").EnumerateArray());
        Assert.Equal((1, 3), (choice.GetProperty("min").GetInt32(), choice.GetProperty("max").GetInt32()));
        Assert.Equal("The GM rolls 1d20 on the last charge", Assert.Single(feature.GetProperty("manual").EnumerateArray()).GetString());
        Assert.Equal("Magic Missile", feature.GetProperty("spell").GetProperty("name").GetString());
        var level = feature.GetProperty("spellLevel");
        Assert.Equal((1, 1, instance), (level.GetProperty("base").GetInt32(), level.GetProperty("perCharge").GetInt32(), level.GetProperty("charges").GetGuid()));
        Assert.Equal((20, 20), (row.GetProperty("lightSource").GetProperty("brightFeet").GetInt32(), row.GetProperty("lightSource").GetProperty("dimFeet").GetInt32()));
        Assert.Equal(20, row.GetProperty("throwRangeFeet").GetInt32());
        // Stage 9: capabilities, throw and throwRange are gone from the row; a row without the new fields relays them null.
        Assert.False(row.TryGetProperty("capabilities", out _) || row.TryGetProperty("throw", out _) || row.TryGetProperty("throwRange", out _));
        var old = Relayed<InventoryRowData>("""{"name":"Torch"}""");
        Assert.Equal((JsonValueKind.Null, JsonValueKind.Null), (old.GetProperty("features").ValueKind, old.GetProperty("lightSource").ValueKind));
    }

    [Fact]
    public async Task UseItemCapability_sends_the_instance_its_capability_its_targets_and_decisions()
    {
        var (target, key) = (Guid.NewGuid(), Guid.NewGuid());
        var command = new UseItemCapabilityCommand
        {
            SessionId = Guid.NewGuid(), CharacterId = Guid.NewGuid(), InstanceId = Guid.NewGuid(), CapabilityId = Guid.NewGuid(),
            TargetTokenIds = [target], Decisions = [new CastDecisionData(key, Value: 2)], Token = "verified-token", AimCol = 1.5, AimRow = 2.5,
        };

        var (method, request, headers, result) = await Sent(client => client.UseItemCapability(command, "verified-token"), new { Log = new[] { "zap" } });
        Assert.Equal("zap", Assert.Single(result.Data!.Log));
        Assert.Equal("UseItemCapability", method);
        Assert.Contains("Authorization: Bearer verified-token", headers);
        Assert.Equal((command.SessionId, command.CharacterId, command.InstanceId, command.CapabilityId),
            (request.GetProperty("sessionId").GetGuid(), request.GetProperty("characterId").GetGuid(),
             request.GetProperty("instanceId").GetGuid(), request.GetProperty("capabilityId").GetGuid()));
        Assert.Equal(target, Assert.Single(request.GetProperty("targetTokenIds").EnumerateArray()).GetGuid());
        Assert.Equal((1.5, 2.5), (request.GetProperty("aimCol").GetDouble(), request.GetProperty("aimRow").GetDouble()));
        Assert.False(request.TryGetProperty("token", out _));
    }
}
