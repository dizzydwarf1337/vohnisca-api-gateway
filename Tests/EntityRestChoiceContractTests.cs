using System.Text.Json;
using Application.Commands.User.Session.DismissEntity;
using Application.Commands.User.Session.TouchMarker;
using Application.Commands.User.Session.RevertForm;
using Application.Commands.User.Session.SetRestChoices;
using Application.Interfaces.RpcClients;
using Application.Queries.User.Session.ListTemplates;
using static Tests.FeatureContractTests;

namespace Tests;

// 5d, 5e and stage 6 (08-stage5-contract, 09-stage6-contract): a feature's reaction offer, the rest choices, the
// entities and forms reach the frontend through REST as through the hub, and the new calls go out as sent.
public class EntityRestChoiceContractTests
{
    [Fact]
    public void A_feature_reaction_offer_carries_the_feature_its_cost_resources_and_choices()
    {
        var (feature, source, key) = (Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
        var offer = Relayed<ReactionOfferData>($$"""
            {"id":"{{Guid.NewGuid()}}","reactorTokenId":"{{Guid.NewGuid()}}","reactorName":"Ilse","kind":"feature",
             "triggerTokenId":"{{Guid.NewGuid()}}","spellId":null,"text":"Ilse may halve the hit","options":[{"id":"use","label":"Dodge"}],
             "featureId":"{{feature}}","featureName":"Uncanny Dodge","cost":"reaction",
             "resources":[{"type":"featureUses","sourceId":"{{source}}"}],
             "choices":[{"key":"{{key}}","kind":0,"when":0,"perTarget":false,"required":true,"min":null,"max":null,
               "options":[],"values":[],"budget":null,"capPerTarget":null}]}
            """);
        Assert.Equal(("feature", feature, "Uncanny Dodge", "reaction"), (offer.GetProperty("kind").GetString(),
            offer.GetProperty("featureId").GetGuid(), offer.GetProperty("featureName").GetString(), offer.GetProperty("cost").GetString()));
        Assert.Equal(source, Assert.Single(offer.GetProperty("resources").EnumerateArray()).GetProperty("sourceId").GetGuid());
        Assert.Equal(key, Assert.Single(offer.GetProperty("choices").EnumerateArray()).GetProperty("key").GetGuid());
        Assert.Equal(("use", "Dodge"), Assert.Single(offer.GetProperty("options").EnumerateArray()) is var yes
            ? (yes.GetProperty("id").GetString(), yes.GetProperty("label").GetString()) : default);

        var spell = Relayed<ReactionOfferData>($$"""
            {"id":"{{Guid.NewGuid()}}","kind":"spell","spellId":"{{Guid.NewGuid()}}","options":[]}
            """);
        Assert.Equal((JsonValueKind.Null, JsonValueKind.Null), (spell.GetProperty("featureId").ValueKind, spell.GetProperty("choices").ValueKind));
    }

    [Fact]
    public void The_rest_choices_and_the_form_reach_the_frontend_and_are_null_without_them()
    {
        var (source, key, option, other) = (Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
        var character = Relayed<SessionCharacterData>($$"""
            {"id":"{{Guid.NewGuid()}}",
             "restChoices":[{"sourceId":"{{source}}","sourceName":"Weapon Mastery",
               "choice":{"key":"{{key}}","kind":0,"when":3,"perTarget":false,"required":true,"min":null,"max":null,
                 "options":[{"id":"{{option}}","label":"Longsword","aim":null},{"id":"{{other}}","label":"Spear","aim":null}],
                 "values":[],"budget":null,"capPerTarget":null,"label":"Mastered weapon"},
               "current":{"optionId":"{{option}}","value":null},"pending":{"optionId":"{{other}}"} },
               {"sourceId":"{{source}}","sourceName":"Tactical Mind",
                "choice":{"key":"{{Guid.NewGuid()}}","kind":2,"when":2,"perTarget":false,"required":false,"min":1,"max":3,
                  "options":[],"values":[],"budget":null,"capPerTarget":null},
                "current":{"value":2},"pending":null}],
             "form":{"name":"Brown Bear","sourceName":"Wild Shape","revertCost":"bonusAction"} }
            """);
        var rows = character.GetProperty("restChoices").EnumerateArray().ToArray();
        Assert.Equal((source, "Weapon Mastery", 3), (rows[0].GetProperty("sourceId").GetGuid(), rows[0].GetProperty("sourceName").GetString(),
            rows[0].GetProperty("choice").GetProperty("when").GetInt32()));
        Assert.Equal((option, other), (rows[0].GetProperty("current").GetProperty("optionId").GetGuid(),
            rows[0].GetProperty("pending").GetProperty("optionId").GetGuid()));
        Assert.Equal((2, JsonValueKind.Null), (rows[1].GetProperty("current").GetProperty("value").GetInt32(), rows[1].GetProperty("pending").ValueKind));
        var form = character.GetProperty("form");
        Assert.Equal(("Brown Bear", "Wild Shape", "bonusAction"), (form.GetProperty("name").GetString(),
            form.GetProperty("sourceName").GetString(), form.GetProperty("revertCost").GetString()));

        var bare = Relayed<SessionCharacterData>("{}");
        Assert.Equal((JsonValueKind.Null, JsonValueKind.Null), (bare.GetProperty("restChoices").ValueKind, bare.GetProperty("form").ValueKind));
    }

    [Fact]
    public void A_made_token_carries_its_entity_and_form()
    {
        var token = Relayed<SceneTokenData>($$"""
            {"id":"{{Guid.NewGuid()}}","kind":"npc","name":"Owl","summonerCharacterId":"{{Guid.NewGuid()}}",
             "entity":{"kind":"familiar","sourceName":"Find Familiar","control":"obeys","commandCost":"free","turn":"own",
               "dismissCost":"action","commandMoveFeet":null,"leashFeet":100,"canCommandNow":true,"interactions":true},
             "form":{"name":"Frog","sourceName":"Polymorph","revertCost":null} }
            """);
        var entity = token.GetProperty("entity");
        Assert.Equal(("familiar", "Find Familiar", "obeys", "free", "own", "action"), (entity.GetProperty("kind").GetString(),
            entity.GetProperty("sourceName").GetString(), entity.GetProperty("control").GetString(), entity.GetProperty("commandCost").GetString(),
            entity.GetProperty("turn").GetString(), entity.GetProperty("dismissCost").GetString()));
        Assert.Equal((JsonValueKind.Null, 100, true, true), (entity.GetProperty("commandMoveFeet").ValueKind, entity.GetProperty("leashFeet").GetInt32(),
            entity.GetProperty("canCommandNow").GetBoolean(), entity.GetProperty("interactions").GetBoolean()));
        Assert.Equal(JsonValueKind.Null, token.GetProperty("form").GetProperty("revertCost").ValueKind);
        Assert.Equal(JsonValueKind.Null, Relayed<SceneTokenData>("{}").GetProperty("entity").ValueKind);
    }

    [Fact]
    public void A_spell_and_a_feature_say_what_they_place_and_a_template_choice_whether_its_list_is_open()
    {
        var spell = Relayed<SessionSpellData>($$"""
            {"id":"{{Guid.NewGuid()}}","name":"Conjure Animals","level":3,
             "effect":{"damageChoices":[],"dispels":true,"declared":true,"areaFeetPerSlot":20,"entity":{"kind":"creature","count":2,"sizeCells":1,"replaces":"none"},
               "choices":[{"key":"{{Guid.NewGuid()}}","kind":10,"when":0,"perTarget":false,"required":true,"min":null,"max":null,
                 "options":[],"values":[],"budget":null,"capPerTarget":null,"templates":true,"asksText":true,"gm":true,"areaCopies":true}]} }
            """);
        var effect = spell.GetProperty("effect");
        Assert.Equal((true, true, 20), (effect.GetProperty("dispels").GetBoolean(), effect.GetProperty("declared").GetBoolean(), effect.GetProperty("areaFeetPerSlot").GetInt32()));
        var placed = effect.GetProperty("entity");
        Assert.Equal(("creature", 2, 1, "none"), (placed.GetProperty("kind").GetString(), placed.GetProperty("count").GetInt32(),
            placed.GetProperty("sizeCells").GetInt32(), placed.GetProperty("replaces").GetString()));
        var choice = Assert.Single(effect.GetProperty("choices").EnumerateArray());
        Assert.Equal((10, true, true, true, true), (choice.GetProperty("kind").GetInt32(), choice.GetProperty("templates").GetBoolean(),
            choice.GetProperty("asksText").GetBoolean(), choice.GetProperty("gm").GetBoolean(), choice.GetProperty("areaCopies").GetBoolean()));

        var character = Relayed<SessionCharacterData>($$"""
            {"id":"{{Guid.NewGuid()}}","usableFeatures":[{"id":"{{Guid.NewGuid()}}","name":"Wild Shape","cost":"bonusAction","resources":[],
              "left":null,"aim":{"pick":"self","count":1,"range":0,"relation":null,"area":null},"choices":[],
              "entity":{"kind":"creature","count":1,"sizeCells":1,"replaces":"casterForm"},"formsLacking":3 }]}
            """);
        var usable = Assert.Single(character.GetProperty("usableFeatures").EnumerateArray());
        Assert.Equal("casterForm", usable.GetProperty("entity").GetProperty("replaces").GetString());
        // known-forms: the forms it may still learn on a rest mark its tile.
        Assert.Equal(3, usable.GetProperty("formsLacking").GetInt32());
    }

    [Fact]
    public async Task SetRestChoices_sends_the_decisions_by_source_and_key()
    {
        var (source, key, option, cleared) = (Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
        var command = new SetRestChoicesCommand
        {
            SessionId = Guid.NewGuid(), CharacterId = Guid.NewGuid(), Token = "verified-token",
            Decisions = [new RestChoiceDecisionData(source, key, OptionId: option), new RestChoiceDecisionData(source, cleared)],
        };
        var (method, request, headers, _) = await Sent(client => client.SetRestChoices(command, "verified-token"),
            new { Id = command.SessionId });

        Assert.Equal("SetRestChoices", method);
        Assert.Contains("Authorization: Bearer verified-token", headers);
        Assert.Equal((command.SessionId, command.CharacterId), (request.GetProperty("sessionId").GetGuid(), request.GetProperty("characterId").GetGuid()));
        var decisions = request.GetProperty("decisions").EnumerateArray()
            .Select(d => d.EnumerateObject().ToDictionary(p => p.Name, p => p.Value, StringComparer.OrdinalIgnoreCase)).ToArray();
        Assert.Equal((source, key, option), (decisions[0]["sourceId"].GetGuid(), decisions[0]["key"].GetGuid(), decisions[0]["optionId"].GetGuid()));
        // A decision with neither drops the pending pick: both go absent or null.
        Assert.Equal(cleared, decisions[1]["key"].GetGuid());
        Assert.All(new[] { "optionId", "value" }, name =>
            Assert.True(!decisions[1].TryGetValue(name, out var v) || v.ValueKind == JsonValueKind.Null));
        Assert.False(request.TryGetProperty("token", out _));
    }

    // known-forms (Wild Shape): the forms known, this rest's picks and their count reach the frontend; a form added and a
    // swap (Replaces) go to the service as sent.
    [Fact]
    public async Task Known_forms_reach_the_frontend_and_an_added_and_a_swapped_form_go_as_sent()
    {
        var (source, key, wolf, hawk, bear) = (Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
        var row = Relayed<RestChoiceData>($$"""
            {"sourceId":"{{source}}","sourceName":"Wild Shape","choice":{"key":"{{key}}","kind":10,"when":4,"label":"Known forms"},
             "current":null,"pending":null,"known":["{{wolf}}"],"pendingMany":[{"entityId":"{{bear}}","replaces":"{{wolf}}"}],"most":4}
            """);
        Assert.Equal((wolf, 4), (Assert.Single(row.GetProperty("known").EnumerateArray()).GetGuid(), row.GetProperty("most").GetInt32()));
        var swap = Assert.Single(row.GetProperty("pendingMany").EnumerateArray());
        Assert.Equal((bear, wolf), (swap.GetProperty("entityId").GetGuid(), swap.GetProperty("replaces").GetGuid()));

        var command = new SetRestChoicesCommand
        {
            SessionId = Guid.NewGuid(), CharacterId = Guid.NewGuid(), Token = "verified-token",
            Decisions = [new RestChoiceDecisionData(source, key, EntityId: hawk), new RestChoiceDecisionData(source, key, EntityId: bear, Replaces: wolf)],
        };
        var (_, request, _, _) = await Sent(client => client.SetRestChoices(command, "verified-token"), new { Id = command.SessionId });
        var sent = request.GetProperty("decisions").EnumerateArray()
            .Select(d => d.EnumerateObject().ToDictionary(p => p.Name, p => p.Value, StringComparer.OrdinalIgnoreCase)).ToArray();
        Assert.Equal(hawk, sent[0]["entityId"].GetGuid());
        Assert.Equal((bear, wolf), (sent[1]["entityId"].GetGuid(), sent[1]["replaces"].GetGuid()));
    }

    [Fact]
    public async Task ListTemplates_sends_the_source_key_target_and_search_and_relays_the_stat_blocks()
    {
        var (beast, target) = (Guid.NewGuid(), Guid.NewGuid());
        var query = new ListTemplatesQuery
        {
            SessionId = Guid.NewGuid(), CharacterId = Guid.NewGuid(), SourceId = Guid.NewGuid(), Key = Guid.NewGuid(),
            TargetTokenId = target, Search = "wol", Token = "verified-token",
        };
        var (method, request, _, result) = await Sent(client => client.ListTemplates(query, "verified-token"),
            new[] { new { Id = beast, Name = "Wolf", CreatureType = "beast", Size = "medium", Challenge = 0.25, Fly = false, Swim = false } });

        Assert.Equal("ListTemplates", method);
        Assert.Equal((query.SourceId, query.Key, target, "wol"), (request.GetProperty("sourceId").GetGuid(), request.GetProperty("key").GetGuid(),
            request.GetProperty("targetTokenId").GetGuid(), request.GetProperty("search").GetString()));
        var web = JsonDocument.Parse(JsonSerializer.Serialize(result.Data, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase })).RootElement;
        var wolf = Assert.Single(web.EnumerateArray());
        Assert.Equal((beast, "Wolf", "beast", "medium", 0.25), (wolf.GetProperty("id").GetGuid(), wolf.GetProperty("name").GetString(),
            wolf.GetProperty("creatureType").GetString(), wolf.GetProperty("size").GetString(), wolf.GetProperty("challenge").GetDouble()));
        Assert.Equal((false, false), (wolf.GetProperty("fly").GetBoolean(), wolf.GetProperty("swim").GetBoolean()));
    }

    [Fact]
    public async Task DismissEntity_and_RevertForm_name_the_token_and_the_character()
    {
        var dismiss = new DismissEntityCommand { SessionId = Guid.NewGuid(), TokenId = Guid.NewGuid(), Token = "verified-token" };
        var (method, request, _, _) = await Sent(client => client.DismissEntity(dismiss, "verified-token"), new { Id = dismiss.SessionId });
        Assert.Equal(("DismissEntity", dismiss.SessionId, dismiss.TokenId), (method, request.GetProperty("sessionId").GetGuid(),
            request.GetProperty("tokenId").GetGuid()));

        var revert = new RevertFormCommand { SessionId = Guid.NewGuid(), CharacterId = Guid.NewGuid(), Token = "verified-token" };
        (method, request, _, _) = await Sent(client => client.RevertForm(revert, "verified-token"), new { Id = revert.SessionId });
        Assert.Equal(("RevertForm", revert.SessionId, revert.CharacterId), (method, request.GetProperty("sessionId").GetGuid(),
            request.GetProperty("characterId").GetGuid()));
    }

    // bead-touch: a touch names the character, the marker and the throw's aim; the marker says it may be touched and how far it flies.
    [Fact]
    public async Task TouchMarker_sends_the_marker_and_the_aim_and_the_token_says_it_is_touchable()
    {
        var touch = new TouchMarkerCommand
        {
            SessionId = Guid.NewGuid(), CharacterId = Guid.NewGuid(), MarkerTokenId = Guid.NewGuid(), AimCol = 6.5, AimRow = 2.5,
            Token = "verified-token",
        };
        var (method, request, _, _) = await Sent(client => client.TouchMarker(touch, "verified-token"), new { Id = touch.SessionId });
        Assert.Equal(("TouchMarker", touch.CharacterId, touch.MarkerTokenId, 6.5), (method, request.GetProperty("characterId").GetGuid(),
            request.GetProperty("markerTokenId").GetGuid(), request.GetProperty("aimCol").GetDouble()));

        var bead = Relayed<SceneTokenData>("""{"touchable":true,"throwFeet":40}""");
        Assert.Equal((true, 40), (bead.GetProperty("touchable").GetBoolean(), bead.GetProperty("throwFeet").GetInt32()));
    }
}
