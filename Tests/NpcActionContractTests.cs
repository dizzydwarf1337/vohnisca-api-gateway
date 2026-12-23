using System.Text.Json;
using Application.Commands.User.Session.UseNpcAction;
using Application.Interfaces.RpcClients;
using static Tests.FeatureContractTests;

namespace Tests;

// Stage 8 (11-stages-7-9-contract): a stat block's actions, its Multiattack and legendary actions reach the frontend as the
// session service sends them, and UseNpcAction goes to it as sent.
public class NpcActionContractTests
{
    [Fact]
    public void A_stat_blocks_actions_multiattack_and_legendary_actions_reach_the_frontend()
    {
        var (bite, breath, claw) = (Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
        var sheet = Relayed<TokenSheetData>($$"""
            {"saves":{},"resistances":[],"immunities":[],"vulnerabilities":[],"conditionImmunities":[],"effects":[],"attacks":[],
             "attacksPerAction":1,"deathSaves":false,"deathSaveSuccesses":0,"deathSaveFailures":0,
             "actions":[
               {"id":"{{bite}}","name":"Bite","description":"Melee Attack Roll: +14","kind":"action","cost":"action",
                "aim":{"pick":"creature","count":1,"range":10,"relation":null,"area":null},"choices":[],
                "attack":{"bonus":14,"damage":"2d10+8","damageType":"piercing","reachFeet":10,"rangeFeet":null,
                          "extra":[{"dice":"2d6","type":"fire"}]},
                "recharge":null,"uses":null,"legendaryCost":null,"canUseNow":true,"why":null,"manual":["Plus 2d6 Fire"]},
               {"id":"{{breath}}","name":"Fire Breath","description":"","kind":"action","cost":"action",
                "aim":{"pick":"creature","count":null,"range":0,"relation":null,"area":null},"choices":[],
                "attack":null,"recharge":{"from":5,"ready":false},"uses":{"left":2,"max":3,"per":"day"},"legendaryCost":2,
                "canUseNow":false,"why":"Not recharged","manual":[]}],
             "multiattack":{"label":"Three attacks: one Bite and two Claws",
               "steps":[{"actionId":"{{bite}}","spellKey":null,"count":1},{"actionId":"{{claw}}","spellKey":null,"count":2}],
               "choose":0,"options":[],"anyCombination":false,
               "left":[{"actionId":"{{claw}}","spellKey":null,"count":1}]} }
            """);

        var actions = sheet.GetProperty("actions").EnumerateArray().ToArray();
        Assert.Equal((bite, "action", 14, "2d10+8", 10), (actions[0].GetProperty("id").GetGuid(), actions[0].GetProperty("kind").GetString(),
            actions[0].GetProperty("attack").GetProperty("bonus").GetInt32(), actions[0].GetProperty("attack").GetProperty("damage").GetString(),
            actions[0].GetProperty("attack").GetProperty("reachFeet").GetInt32()));
        Assert.Equal(JsonValueKind.Null, actions[0].GetProperty("attack").GetProperty("rangeFeet").ValueKind);
        Assert.Equal("Plus 2d6 Fire", Assert.Single(actions[0].GetProperty("manual").EnumerateArray()).GetString());
        Assert.Equal("Melee Attack Roll: +14", actions[0].GetProperty("description").GetString());
        var extra = Assert.Single(actions[0].GetProperty("attack").GetProperty("extra").EnumerateArray());
        Assert.Equal(("2d6", "fire"), (extra.GetProperty("dice").GetString(), extra.GetProperty("type").GetString()));
        Assert.True(actions[0].GetProperty("canUseNow").GetBoolean());
        Assert.Equal((5, false, 2, 3, "day", 2, false, "Not recharged"), (actions[1].GetProperty("recharge").GetProperty("from").GetInt32(),
            actions[1].GetProperty("recharge").GetProperty("ready").GetBoolean(), actions[1].GetProperty("uses").GetProperty("left").GetInt32(),
            actions[1].GetProperty("uses").GetProperty("max").GetInt32(), actions[1].GetProperty("uses").GetProperty("per").GetString(),
            actions[1].GetProperty("legendaryCost").GetInt32(), actions[1].GetProperty("canUseNow").GetBoolean(), actions[1].GetProperty("why").GetString()));
        var multiattack = sheet.GetProperty("multiattack");
        Assert.Equal(("Three attacks: one Bite and two Claws", 2), (multiattack.GetProperty("label").GetString(), multiattack.GetProperty("steps").GetArrayLength()));
        var left = Assert.Single(multiattack.GetProperty("left").EnumerateArray());
        Assert.Equal((claw, 1), (left.GetProperty("actionId").GetGuid(), left.GetProperty("count").GetInt32()));
        Assert.Equal((0, false), (multiattack.GetProperty("choose").GetInt32(), multiattack.GetProperty("anyCombination").GetBoolean()));
        // A step that is a spell it casts has no action: a null Id must pass, not fail the whole sheet.
        var spell = Guid.NewGuid();
        var cast = Relayed<TokenSheetData>($$"""{"multiattack":{"label":"Multiattack","steps":[{"actionId":null,"spellKey":"{{spell}}","count":1}],"choose":1,"options":[[{"actionId":"{{bite}}","spellKey":null,"count":2}]],"anyCombination":false,"choosesLeft":1} }""").GetProperty("multiattack");
        Assert.Equal(1, cast.GetProperty("choosesLeft").GetInt32());
        Assert.Equal(JsonValueKind.Null, multiattack.GetProperty("choosesLeft").ValueKind);
        var step = Assert.Single(cast.GetProperty("steps").EnumerateArray());
        Assert.Equal((JsonValueKind.Null, spell), (step.GetProperty("actionId").ValueKind, step.GetProperty("spellKey").GetGuid()));
        Assert.Equal(bite, cast.GetProperty("options")[0][0].GetProperty("actionId").GetGuid());

        var token = Relayed<SceneTokenData>("""{"legendary":{"uses":2,"max":3,"inLair":true}}""");
        Assert.Equal((2, 3, true), (token.GetProperty("legendary").GetProperty("uses").GetInt32(), token.GetProperty("legendary").GetProperty("max").GetInt32(),
            token.GetProperty("legendary").GetProperty("inLair").GetBoolean()));
        // The spell an action casts, why the table can't cast it, and what the NPC concentrates on.
        var caster = Relayed<TokenSheetData>($$"""{"concentration":"Hold Person","actions":[{"id":"{{bite}}","spell":{"spellId":"{{spell}}","level":5,"dc":15,"attack":7,"concentration":true,"problem":"it summons"} }]}""");
        Assert.Equal("Hold Person", caster.GetProperty("concentration").GetString());
        var casts = caster.GetProperty("actions")[0].GetProperty("spell");
        Assert.Equal((spell, 5, 15, 7, true, "it summons"), (casts.GetProperty("spellId").GetGuid(), casts.GetProperty("level").GetInt32(), casts.GetProperty("dc").GetInt32(),
            casts.GetProperty("attack").GetInt32(), casts.GetProperty("concentration").GetBoolean(), casts.GetProperty("problem").GetString()));

        // A service before stage 8 sends none of them: the frontend reads null.
        Assert.Equal(JsonValueKind.Null, Relayed<SceneTokenData>("{}").GetProperty("legendary").ValueKind);
        var bare = Relayed<TokenSheetData>("{}");
        Assert.Equal((JsonValueKind.Null, JsonValueKind.Null), (bare.GetProperty("actions").ValueKind, bare.GetProperty("multiattack").ValueKind));
        var offer = Relayed<ReactionOfferData>($$"""{"kind":"feature","actionId":"{{bite}}","options":[]}""");
        Assert.Equal(bite, offer.GetProperty("actionId").GetGuid());
    }

    [Fact]
    public async Task UseNpcAction_sends_the_token_its_action_its_targets_and_decisions()
    {
        var (target, key, option) = (Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
        var command = new UseNpcActionCommand
        {
            SessionId = Guid.NewGuid(), TokenId = Guid.NewGuid(), ActionId = Guid.NewGuid(), TargetTokenIds = [target],
            Decisions = [new CastDecisionData(key, OptionId: option)], Token = "verified-token", AimCol = 2.5, AimRow = 3.5, SparedTokenIds = [target],
            Mode = "advantage", CompanionCol = 6, CompanionRow = 7, Choice = "seenOnce",
        };

        var (method, request, headers, result) = await Sent(client => client.UseNpcAction(command, "verified-token"), new { Log = new[] { "bit" } });
        Assert.Equal("bit", Assert.Single(result.Data!.Log));
        Assert.Equal("UseNpcAction", method);
        Assert.Contains("Authorization: Bearer verified-token", headers);
        Assert.Equal((command.SessionId, command.TokenId, command.ActionId),
            (request.GetProperty("sessionId").GetGuid(), request.GetProperty("tokenId").GetGuid(), request.GetProperty("actionId").GetGuid()));
        Assert.Equal(target, Assert.Single(request.GetProperty("targetTokenIds").EnumerateArray()).GetGuid());
        Assert.Equal((2.5, 3.5), (request.GetProperty("aimCol").GetDouble(), request.GetProperty("aimRow").GetDouble()));
        Assert.Equal(1, request.GetProperty("decisions").GetArrayLength());
        Assert.Equal("advantage", request.GetProperty("mode").GetString());
        Assert.Equal((6, 7, "seenOnce"),
            (request.GetProperty("companionCol").GetDouble(), request.GetProperty("companionRow").GetDouble(), request.GetProperty("choice").GetString()));
        Assert.False(request.TryGetProperty("token", out _));
    }

    // Reach and range are numbers on every path: a token's attacks and an action's attack from the service, a made-up
    // attack (combat/attack, odds) from the frontend; a ranged one carries its long range.
    [Fact]
    public void Reach_and_range_are_relayed_as_three_numbers()
    {
        var attack = Relayed<NpcAttackData>($$"""
            {"id":"{{Guid.NewGuid()}}","name":"Javelin","bonus":5,"damage":"3d6+3","damageType":"piercing",
             "reachFeet":10,"rangeFeet":30,"rangeLongFeet":120}
            """);
        Assert.Equal((10, 30, 120), (attack.GetProperty("reachFeet").GetInt32(), attack.GetProperty("rangeFeet").GetInt32(),
            attack.GetProperty("rangeLongFeet").GetInt32()));
        var action = Relayed<NpcActionAttackData>("""
            {"bonus":5,"damage":"5d6","damageType":"fire","reachFeet":null,"rangeFeet":150,"rangeLongFeet":150}
            """);
        Assert.Equal(150, action.GetProperty("rangeLongFeet").GetInt32());
        Assert.Equal(JsonValueKind.Null, action.GetProperty("reachFeet").ValueKind);

        var web = new JsonSerializerOptions(JsonSerializerDefaults.Web);
        var custom = JsonSerializer.Deserialize<CustomAttackData>(
            """{"name":"Spear","bonus":4,"damage":"1d6+2","damageType":"piercing","reachFeet":5,"rangeFeet":20,"rangeLongFeet":60}""", web)!;
        Assert.Equal((5, 20, 60), (custom.ReachFeet, custom.RangeFeet, custom.RangeLongFeet));
        var odds = JsonSerializer.Deserialize<OddsCustomData>("""{"bonus":4,"damage":"1d6","damageType":"slashing","reachFeet":10}""", web)!;
        Assert.Equal((10, (int?)null, (int?)null), (odds.ReachFeet, odds.RangeFeet, odds.RangeLongFeet));
    }

    // A conditional part of an attack's damage reaches the client with when it is dealt and whether it replaces the main one.
    [Fact]
    public void A_damage_part_keeps_its_condition()
    {
        var action = Relayed<NpcActionAttackData>("""
            {"bonus":4,"damage":"2d4","damageType":"piercing","reachFeet":5,"rangeFeet":null,
             "extra":[{"dice":"1d4","type":"piercing","when":"while Bloodied","replaces":true},{"dice":"1d6","type":"poison"}]}
            """);
        var extra = action.GetProperty("extra");
        Assert.Equal(("while Bloodied", true), (extra[0].GetProperty("when").GetString(), extra[0].GetProperty("replaces").GetBoolean()));
        Assert.Equal((JsonValueKind.Null, false), (extra[1].GetProperty("when").ValueKind, extra[1].GetProperty("replaces").GetBoolean()));
    }
}
