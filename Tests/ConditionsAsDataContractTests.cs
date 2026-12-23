using System.Text.Json;
using Application.Commands.User.Session.AttackOdds;
using Application.Commands.User.Session.GiveCondition;
using Application.Commands.User.Session.UseAid;
using Application.Commands.User.Session.UseRemedy;
using Application.Interfaces.RpcClients;
using Application.Queries.User.Session.ListConditions;
using static Tests.FeatureContractTests;

namespace Tests;

// Stage 7 (11-stages-7-9-contract): conditions, limits, remedies, aid, odds and the offers' label and moment reach the
// frontend through REST as through the hub, a service before stage 7 still reads as it did, and the new calls go out
// as sent.
public class ConditionsAsDataContractTests
{
    [Fact]
    public void Limits_remedies_and_effect_records_reach_the_frontend()
    {
        var character = Relayed<SessionCharacterData>($$"""
            {"id":"{{Guid.NewGuid()}}","effects":[{"name":"Resistance","choice":"fire","secondsLeft":54},{"name":"Bless","choice":null,"secondsLeft":null}],
             "limits":{"act":null,"bonusAct":"Stunned","react":"Stunned","move":null,"cast":"Can't cast in this form"},
             "remedies":[{"id":"r1","label":"Stand up","cost":"movement","why":null} ]}
            """);
        var effects = character.GetProperty("effects").EnumerateArray().ToArray();
        Assert.Equal(("Resistance", "fire", 54), (effects[0].GetProperty("name").GetString(), effects[0].GetProperty("choice").GetString(),
            effects[0].GetProperty("secondsLeft").GetInt32()));
        Assert.Equal(("Bless", JsonValueKind.Null), (effects[1].GetProperty("name").GetString(), effects[1].GetProperty("choice").ValueKind));
        var limits = character.GetProperty("limits");
        Assert.Equal((JsonValueKind.Null, "Stunned", "Can't cast in this form"), (limits.GetProperty("act").ValueKind,
            limits.GetProperty("bonusAct").GetString(), limits.GetProperty("cast").GetString()));
        var remedy = Assert.Single(character.GetProperty("remedies").EnumerateArray());
        Assert.Equal(("r1", "Stand up", "movement", JsonValueKind.Null), (remedy.GetProperty("id").GetString(),
            remedy.GetProperty("label").GetString(), remedy.GetProperty("cost").GetString(), remedy.GetProperty("why").ValueKind));

        var token = Relayed<SceneTokenData>($$"""
            {"id":"{{Guid.NewGuid()}}","kind":"npc","name":"Ogre","conditions":[],"invisible":true,
             "movement":{"ignoresDifficultTerrain":true},
             "aid":[{"id":"a1","label":"Stabilize","cost":"action","reachFeet":5,"why":null} ],
             "sheet":{"effects":[{"name":"Hex","choice":null,"secondsLeft":3600}],"limits":{"act":"Unconscious","bonusAct":null,"react":null,"move":null,"cast":null},
               "remedies":[]} }
            """);
        Assert.True(token.GetProperty("invisible").GetBoolean());
        Assert.True(token.GetProperty("movement").GetProperty("ignoresDifficultTerrain").GetBoolean());
        var aid = Assert.Single(token.GetProperty("aid").EnumerateArray());
        Assert.Equal(("a1", 5), (aid.GetProperty("id").GetString(), aid.GetProperty("reachFeet").GetInt32()));
        var sheet = token.GetProperty("sheet");
        Assert.Equal(("Hex", "Unconscious", 0), (Assert.Single(sheet.GetProperty("effects").EnumerateArray()).GetProperty("name").GetString(),
            sheet.GetProperty("limits").GetProperty("act").GetString(), sheet.GetProperty("remedies").GetArrayLength()));

        // A service before stage 7: none of it, and the frontend reads the old wire.
        var old = Relayed<SceneTokenData>($$"""{"id":"{{Guid.NewGuid()}}","kind":"npc","name":"Ogre","conditions":["prone"]}""");
        Assert.Equal((JsonValueKind.Null, JsonValueKind.Null, JsonValueKind.Null), (old.GetProperty("aid").ValueKind,
            old.GetProperty("invisible").ValueKind, old.GetProperty("movement").ValueKind));
    }

    [Fact]
    public void An_offer_brings_its_label_and_moment_and_each_option_whether_it_asks_or_aims()
    {
        var offer = Relayed<ReactionOfferData>($$"""
            {"id":"{{Guid.NewGuid()}}","kind":"feature","reactorName":"Hero","text":"","label":"Parry","moment":"beforeHit",
             "options":[{"id":"use","label":"Use","asks":true,"aim":{"pick":"creature","count":1,"range":30,"relation":null,"area":null} },
               {"id":"keep","label":"Keep","asks":false,"aim":null}]}
            """);
        Assert.Equal(("Parry", "beforeHit"), (offer.GetProperty("label").GetString(), offer.GetProperty("moment").GetString()));
        var options = offer.GetProperty("options").EnumerateArray().ToArray();
        Assert.Equal((true, "creature", 30), (options[0].GetProperty("asks").GetBoolean(),
            options[0].GetProperty("aim").GetProperty("pick").GetString(), options[0].GetProperty("aim").GetProperty("range").GetInt32()));
        Assert.Equal((false, JsonValueKind.Null), (options[1].GetProperty("asks").GetBoolean(), options[1].GetProperty("aim").ValueKind));

        var old = Relayed<ReactionOfferData>($$"""
            {"id":"{{Guid.NewGuid()}}","kind":"smite","reactorName":"Hero","text":"","options":[{"id":"use","label":"Smite"}]}
            """);
        Assert.Equal((JsonValueKind.Null, JsonValueKind.Null), (old.GetProperty("label").ValueKind, old.GetProperty("moment").ValueKind));
        Assert.Equal(JsonValueKind.Null, Assert.Single(old.GetProperty("options").EnumerateArray()).GetProperty("asks").ValueKind);
    }

    [Fact]
    public void An_item_window_brings_the_masterys_name_and_rule_text()
    {
        var item = Relayed<ItemInfoData>($$"""
            {"id":"{{Guid.NewGuid()}}","name":"Longsword","kind":"weapon","properties":[],"magic":[],"mastery":"sap",
             "masteryLabel":"Sap","masteryDescription":"A creature you hit has Disadvantage on its next attack roll."}
            """);
        Assert.Equal(("Sap", "A creature you hit has Disadvantage on its next attack roll."),
            (item.GetProperty("masteryLabel").GetString(), item.GetProperty("masteryDescription").GetString()));
    }

    [Fact]
    public async Task The_conditions_catalog_remedies_aid_and_odds_go_out_as_sent()
    {
        var sessionId = Guid.NewGuid();
        var gm = Guid.NewGuid();
        var (method, sent, _, conditions) = await Sent(client => client.ListConditions(new ListConditionsQuery { SessionId = sessionId, Token = "verified-token" }, "verified-token"),
            new object[]
            {
                new { Id = Guid.NewGuid(), Condition = "prone", Label = "Prone", Description = "…", Icon = "prone", NeedsSource = false, OwnerId = (Guid?)null },
                new { Id = Guid.NewGuid(), Condition = (string?)null, Label = "Soaked", Description = "…", Icon = (string?)null, NeedsSource = true, OwnerId = (Guid?)gm },
            });
        Assert.Equal(("ListConditions", sessionId), (method, sent.GetProperty("sessionId").GetGuid()));
        Assert.Equal([("Prone", "prone", (Guid?)null), ("Soaked", null, gm)], conditions.Data!.Select(c => (c.Label, c.Condition, c.OwnerId)));

        var give = new GiveConditionCommand { SessionId = sessionId, TokenId = Guid.NewGuid(), ConditionId = conditions.Data![1].Id, SourceTokenId = Guid.NewGuid(), Token = "verified-token" };
        (method, var given, _, _) = await Sent(client => client.GiveCondition(give, "verified-token"), new { Log = new[] { "done" } });
        Assert.Equal(("GiveCondition", give.TokenId, give.ConditionId, give.SourceTokenId), (method, given.GetProperty("tokenId").GetGuid(),
            given.GetProperty("conditionId").GetGuid(), (Guid?)given.GetProperty("sourceTokenId").GetGuid()));

        var remedy = new UseRemedyCommand { SessionId = Guid.NewGuid(), TokenId = Guid.NewGuid(), RemedyId = "r1", Token = "verified-token" };
        (method, var request, _, _) = await Sent(client => client.UseRemedy(remedy, "verified-token"), new { Id = remedy.SessionId });
        Assert.Equal(("UseRemedy", remedy.SessionId, remedy.TokenId, "r1"), (method, request.GetProperty("sessionId").GetGuid(),
            request.GetProperty("tokenId").GetGuid(), request.GetProperty("remedyId").GetString()));

        var aid = new UseAidCommand
        {
            SessionId = Guid.NewGuid(), ActorTokenId = Guid.NewGuid(), AidId = "a1", TargetTokenId = Guid.NewGuid(), Token = "verified-token",
        };
        (method, request, _, _) = await Sent(client => client.UseAid(aid, "verified-token"), new { Id = aid.SessionId });
        Assert.Equal(("UseAid", aid.ActorTokenId, "a1", aid.TargetTokenId), (method, request.GetProperty("actorTokenId").GetGuid(),
            request.GetProperty("aidId").GetString(), request.GetProperty("targetTokenId").GetGuid()));

        var target = Guid.NewGuid();
        var odds = new AttackOddsCommand
        {
            SessionId = Guid.NewGuid(), AttackerTokenId = Guid.NewGuid(), AttackId = "main", TargetTokenIds = [target], Mode = "advantage",
            Token = "verified-token",
        };
        (method, request, _, var counted) = await Sent(client => client.AttackOdds(odds, "verified-token"),
            new[] { new { TargetTokenId = target, Mode = "normal", Reasons = new[] { "Prone target", "Advantage" }, Cover = "half" } });
        Assert.Equal(("AttackOdds", "main", "advantage", target), (method, request.GetProperty("attackId").GetString(),
            request.GetProperty("mode").GetString(), Assert.Single(request.GetProperty("targetTokenIds").EnumerateArray()).GetGuid()));
        var row = Assert.Single(counted.Data!);
        Assert.Equal((target, "normal", 2, "half"), (row.TargetTokenId, row.Mode, row.Reasons.Count, row.Cover));
    }
}
