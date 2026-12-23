using System.Text.Json;
using Application.Commands.User.Session.AssignNpcController;
using Application.Commands.User.Session.CastSpell;
using Application.Commands.User.Session.MoveSceneToken;
using Application.Commands.User.Session.PlaceReturn;
using Application.Commands.User.Session.ResolveGmChoice;
using Application.Interfaces.RpcClients;
using static Tests.FeatureContractTests;

namespace Tests;

// Step 12 (16-stage-12-contract): the GM's choice, an NPC's controller and a move's mode go to the session service as sent;
// the GM's choices, a token's controller and airborne, a character's speeds reach the frontend, and an older reply reads
// without them.
public class Step12ContractTests
{
    [Fact]
    public async Task The_gms_choice_the_controller_and_the_mode_go_as_sent()
    {
        var (sessionId, choiceId, template, tokenId) = (Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());

        var (method, sent, _, _) = await Sent(client => client.ResolveGmChoice(
            new ResolveGmChoiceCommand { SessionId = sessionId, ChoiceId = choiceId, TemplateId = template, Token = "verified-token" }, "verified-token"),
            new { Id = sessionId });
        Assert.Equal("ResolveGmChoice", method);
        Assert.Equal((sessionId, choiceId, template), (sent.GetProperty("sessionId").GetGuid(), sent.GetProperty("choiceId").GetGuid(), sent.GetProperty("templateId").GetGuid()));
        Assert.False(sent.TryGetProperty("token", out _));

        (method, sent, _, _) = await Sent(client => client.AssignNpcController(
            new AssignNpcControllerCommand { SessionId = sessionId, TokenId = tokenId, Token = "verified-token" }, "verified-token"),
            new { Scene = (object?)null });
        Assert.Equal("AssignNpcController", method);
        // Taken back from its controller: a null isn't sent (DotnetRpcClient.ToDict), the service's own default is null.
        Assert.False(sent.TryGetProperty("characterId", out _));

        (method, sent, _, _) = await Sent(client => client.MoveSceneToken(
            new MoveSceneTokenCommand { SessionId = sessionId, TokenId = tokenId, Col = 2, Row = 3, Mode = "fly", Token = "verified-token" }, "verified-token"),
            new { Scene = (object?)null });
        Assert.Equal("fly", sent.GetProperty("mode").GetString());

        (method, sent, _, _) = await Sent(client => client.PlaceReturn(
            new PlaceReturnCommand { SessionId = sessionId, TokenId = tokenId, Col = 4, Row = 5, Token = "verified-token" }, "verified-token"),
            new { Scene = (object?)null });
        Assert.Equal("PlaceReturn", method);
        Assert.Equal((tokenId, 4, 5), (sent.GetProperty("tokenId").GetGuid(), sent.GetProperty("col").GetInt32(), sent.GetProperty("row").GetInt32()));
    }

    [Fact]
    public void The_controller_airborne_and_the_speeds_reach_the_frontend()
    {
        var controller = Guid.NewGuid();
        var token = Relayed<SceneTokenData>($$"""{"id":"{{Guid.NewGuid()}}","kind":"npc","name":"Djinni","controllerCharacterId":"{{controller}}","airborne":true}""");
        Assert.Equal((controller, true), (token.GetProperty("controllerCharacterId").GetGuid(), token.GetProperty("airborne").GetBoolean()));
        var old = Relayed<SceneTokenData>($$"""{"id":"{{Guid.NewGuid()}}","kind":"npc","name":"Ogre"}""");
        Assert.Equal((JsonValueKind.Null, false), (old.GetProperty("controllerCharacterId").ValueKind, old.GetProperty("airborne").GetBoolean()));

        var blinked = Relayed<SceneTokenData>($$$"""{"id":"{{{Guid.NewGuid()}}}","kind":"character","name":"Ana","plane":"ethereal","returnOffer":{"col":3,"row":4,"feet":10},"aloftFeet":20}""");
        Assert.Equal(("ethereal", 10), (blinked.GetProperty("plane").GetString(), blinked.GetProperty("returnOffer").GetProperty("feet").GetInt32()));
        Assert.Equal(20, blinked.GetProperty("aloftFeet").GetInt32());
        Assert.Equal(JsonValueKind.Null, old.GetProperty("returnOffer").ValueKind);

        var sheet = Relayed<SessionCharacterData>("""{"speeds":{"walk":30,"fly":60},"hovers":true}""");
        Assert.Equal((60, true), (sheet.GetProperty("speeds").GetProperty("fly").GetInt32(), sheet.GetProperty("hovers").GetBoolean()));
    }

    [Fact]
    public void The_gms_choices_reach_the_frontend_the_offer_as_the_service_gives_it()
    {
        var (choice, template) = (Guid.NewGuid(), Guid.NewGuid());
        var session = Relayed<SessionData>($$"""
            {"id":"{{Guid.NewGuid()}}","players":[],"log":[],"gmChoices":[{"id":"{{choice}}","characterId":"{{Guid.NewGuid()}}",
             "spellId":"{{Guid.NewGuid()}}","spellName":"Planar Ally","characterName":"Ana","offer":[{"templateId":"{{template}}","name":"Djinni","cr":11}]}]}
            """);
        var row = Assert.Single(session.GetProperty("gmChoices").EnumerateArray());
        Assert.Equal((choice, "Planar Ally"), (row.GetProperty("id").GetGuid(), row.GetProperty("spellName").GetString()));
        Assert.Equal(template, Assert.Single(row.GetProperty("offer").EnumerateArray()).GetProperty("templateId").GetGuid());
    }

    // show-info (Locate Object): a choice of a catalog item (kind 11) reaches the frontend with no options, and the item picked
    // goes back as the decision's entityId; object-aim: a spell aimed at an object says so.
    [Fact]
    public async Task An_item_choice_reaches_the_frontend_and_the_item_picked_goes_as_sent()
    {
        var (key, item) = (Guid.NewGuid(), Guid.NewGuid());
        var spell = Relayed<SessionSpellData>($$"""
            {"id":"{{Guid.NewGuid()}}","name":"Locate Object","level":2,
             "effect":{"damageChoices":[],"aim":{"pick":"object","count":1,"range":5,"relation":null,"area":null},
               "choices":[{"key":"{{key}}","kind":11,"when":0,"perTarget":false,"required":true,"min":null,"max":null,
                 "options":[],"values":[],"budget":null,"capPerTarget":null,"label":"Object"}]} }
            """);
        var effect = spell.GetProperty("effect");
        Assert.Equal("object", effect.GetProperty("aim").GetProperty("pick").GetString());
        var choice = Assert.Single(effect.GetProperty("choices").EnumerateArray());
        Assert.Equal((11, "Object", 0), (choice.GetProperty("kind").GetInt32(), choice.GetProperty("label").GetString(),
            choice.GetProperty("options").GetArrayLength()));

        var cast = new CastSpellCommand
        {
            SessionId = Guid.NewGuid(), CharacterId = Guid.NewGuid(), SpellId = Guid.NewGuid(), SlotLevel = 2,
            Decisions = [new CastDecisionData(key, EntityId: item)], Token = "verified-token",
        };
        var (_, request, _, _) = await Sent(client => client.CastSpell(cast, "verified-token"), new { Log = new[] { "cast" } });
        var decision = Assert.Single(request.GetProperty("decisions").EnumerateArray()).EnumerateObject()
            .ToDictionary(p => p.Name, p => p.Value, StringComparer.OrdinalIgnoreCase);
        Assert.Equal((key, item), (decision["key"].GetGuid(), decision["entityId"].GetGuid()));
        Assert.Equal(JsonValueKind.Null, decision["optionId"].ValueKind);
    }

    // near-hit-damage (Conjure Minor Elementals): the types its hits ask for reach the frontend; the one picked goes with the attack.
    [Fact]
    public async Task The_elements_a_hit_asks_for_reach_the_frontend_and_the_one_picked_goes_with_the_attack()
    {
        var sheet = Relayed<SessionCharacterData>("""{"hitElements":[{"label":"Conjure Minor Elementals","types":["Acid","Cold","Fire","Lightning"]}]}""");
        var offered = Assert.Single(sheet.GetProperty("hitElements").EnumerateArray());
        Assert.Equal(("Conjure Minor Elementals", 4), (offered.GetProperty("label").GetString(), offered.GetProperty("types").GetArrayLength()));

        var attack = new Application.Commands.User.Session.Attack.AttackCommand
        {
            SessionId = Guid.NewGuid(), AttackerTokenId = Guid.NewGuid(), TargetTokenId = Guid.NewGuid(), OptionId = "main", Element = "Cold",
            Token = "verified-token",
        };
        var (method, request, _, _) = await Sent(client => client.Attack(attack, "verified-token"), new { Log = new[] { "hit" } });
        Assert.Equal(("Attack", "Cold"), (method, request.GetProperty("element").GetString()));

        var cast = new CastSpellCommand
        {
            SessionId = Guid.NewGuid(), CharacterId = Guid.NewGuid(), SpellId = Guid.NewGuid(), SlotLevel = 1,
            TargetTokenIds = [Guid.NewGuid()], Element = "Fire", Token = "verified-token",
        };
        (_, request, _, _) = await Sent(client => client.CastSpell(cast, "verified-token"), new { Log = new[] { "cast" } });
        Assert.Equal("Fire", request.GetProperty("element").GetString());
    }

    // retransform (Animal Shapes): the choices an ongoing action asks anew reach the frontend; its answers go with the action.
    [Fact]
    public async Task The_choices_an_ongoing_action_asks_anew_reach_the_frontend_and_its_answers_go_with_it()
    {
        var (spellId, key, option) = (Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
        var sheet = Relayed<SessionCharacterData>($$"""{"ongoingActions":[{"castId":"{{Guid.NewGuid()}}","actionId":"{{Guid.NewGuid()}}","effect":"Animal Shapes","label":"Transform again","cost":"Magic","spellId":"{{spellId}}","reAsks":["{{key}}"]}]}""");
        var row = Assert.Single(sheet.GetProperty("ongoingActions").EnumerateArray());
        Assert.Equal((spellId, key), (row.GetProperty("spellId").GetGuid(), Assert.Single(row.GetProperty("reAsks").EnumerateArray()).GetGuid()));

        var use = new Application.Commands.User.Session.UseOngoingAction.UseOngoingActionCommand
        {
            SessionId = Guid.NewGuid(), CharacterId = Guid.NewGuid(), CastId = Guid.NewGuid(), ActionId = Guid.NewGuid(),
            TargetTokenIds = [Guid.NewGuid()], Decisions = [new CastDecisionData(key, OptionId: option)], Token = "verified-token",
        };
        var (method, request, _, _) = await Sent(client => client.UseOngoingAction(use, "verified-token"), new { Log = new[] { "done" } });
        // Names inside the request go as declared; the service reads them in any case.
        var decision = Assert.Single(request.GetProperty("decisions").EnumerateArray()).EnumerateObject()
            .ToDictionary(p => p.Name, p => p.Value, StringComparer.OrdinalIgnoreCase);
        Assert.Equal(("UseOngoingAction", key, option), (method, decision["key"].GetGuid(), decision["optionId"].GetGuid()));
    }
}
