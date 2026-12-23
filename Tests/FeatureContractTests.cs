using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using Application.Commands.User.Session.PreviewAim;
using Application.Commands.User.Session.UseFeature;
using Application.Interfaces.RpcClients;
using Infrastructure.RpcClients;
using Microsoft.Extensions.Configuration;

namespace Tests;

// A character's features at the table (step 5b): what the sheet says of them reaches the frontend
// through REST as it does through the hub, and UseFeature goes to the session service as sent.
public class FeatureContractTests
{
    [Fact]
    public void The_usable_features_and_the_automation_problems_reach_the_frontend()
    {
        var (id, key, option) = (Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
        var character = Relayed<SessionCharacterData>($$"""
            {"id":"{{Guid.NewGuid()}}","automationProblems":["Odd Ward: not automated — x"],
             "usableFeatures":[{"id":"{{id}}","name":"Second Wind","cost":"bonusAction","resources":[{"type":"secondWind","sourceId":null}],"left":2,
               "aim":{"pick":"self","count":1,"range":0,"relation":null,"area":null},
               "choices":[{"key":"{{key}}","kind":0,"when":0,"perTarget":false,"required":true,"min":null,"max":null,
                 "options":[{"id":"{{option}}","label":"Heal","aim":{"pick":"creature","count":1,"range":30,"relation":"other","area":null} }],"values":[],"budget":null,"capPerTarget":null,"label":"How to help"}]}]}
            """);

        Assert.Equal("Odd Ward: not automated — x", Assert.Single(character.GetProperty("automationProblems").EnumerateArray()).GetString());
        var usable = Assert.Single(character.GetProperty("usableFeatures").EnumerateArray());
        Assert.Equal(id, usable.GetProperty("id").GetGuid());
        var aim = usable.GetProperty("aim");
        Assert.Equal(("Second Wind", "bonusAction", "self"), (usable.GetProperty("name").GetString(), usable.GetProperty("cost").GetString(), aim.GetProperty("pick").GetString()));
        Assert.Equal(("secondWind", 2, 1, 0), (Assert.Single(usable.GetProperty("resources").EnumerateArray()).GetProperty("type").GetString(),
            usable.GetProperty("left").GetInt32(), aim.GetProperty("count").GetInt32(), aim.GetProperty("range").GetInt32()));
        Assert.False(usable.TryGetProperty("pick", out _));
        var choice = Assert.Single(usable.GetProperty("choices").EnumerateArray());
        Assert.Equal((key, "How to help"), (choice.GetProperty("key").GetGuid(), choice.GetProperty("label").GetString()));
        var asked = Assert.Single(choice.GetProperty("options").EnumerateArray());
        Assert.Equal((option, "other", 30), (asked.GetProperty("id").GetGuid(), asked.GetProperty("aim").GetProperty("relation").GetString(),
            asked.GetProperty("aim").GetProperty("range").GetInt32()));
    }

    // 5c: a resource row as 08-stage5-contract says, a feature's own uses keyed by its Id.
    [Fact]
    public void A_resource_carries_its_key_label_pool_and_recoveries()
    {
        var source = Guid.NewGuid();
        var character = Relayed<SessionCharacterData>($$"""
            {"id":"{{Guid.NewGuid()}}","resources":[
               {"type":"layOnHands","sourceId":null,"label":"Lay On Hands (Hit Points)","current":12,"max":25,"pool":true,
                "recovers":[{"on":"longRest","amount":null}]},
               {"type":"featureUses","sourceId":"{{source}}","label":"Warding Word","current":1,"max":2,"pool":false,
                "recovers":[{"on":"shortRest","amount":1},{"on":"dawn","amount":null}]}],
             "usableFeatures":[{"id":"{{source}}","name":"Warding Word","cost":"action","resources":[{"type":"featureUses","sourceId":"{{source}}"}],
               "left":1,"aim":{"pick":"self","count":1,"range":0,"relation":null,"area":null},"choices":[]}]}
            """);
        var rows = character.GetProperty("resources").EnumerateArray().ToArray();
        Assert.Equal(("layOnHands", JsonValueKind.Null, "Lay On Hands (Hit Points)", true), (rows[0].GetProperty("type").GetString(),
            rows[0].GetProperty("sourceId").ValueKind, rows[0].GetProperty("label").GetString(), rows[0].GetProperty("pool").GetBoolean()));
        Assert.Equal(JsonValueKind.Null, Assert.Single(rows[0].GetProperty("recovers").EnumerateArray()).GetProperty("amount").ValueKind);
        Assert.Equal(("featureUses", source), (rows[1].GetProperty("type").GetString(), rows[1].GetProperty("sourceId").GetGuid()));
        Assert.Equal(new[] { ("shortRest", 1), ("dawn", -1) }, rows[1].GetProperty("recovers").EnumerateArray()
            .Select(r => (r.GetProperty("on").GetString()!, r.GetProperty("amount").ValueKind == JsonValueKind.Null ? -1 : r.GetProperty("amount").GetInt32())));
        Assert.False(rows[0].TryGetProperty("name", out _));
        var key = Assert.Single(Assert.Single(character.GetProperty("usableFeatures").EnumerateArray()).GetProperty("resources").EnumerateArray());
        Assert.Equal(("featureUses", source), (key.GetProperty("type").GetString(), key.GetProperty("sourceId").GetGuid()));
    }

    [Fact]
    public void A_free_feature_keeps_no_left_and_a_sheet_without_them_keeps_null()
    {
        var free = Relayed<SessionCharacterData>($$"""
            {"id":"{{Guid.NewGuid()}}","usableFeatures":[{"id":"{{Guid.NewGuid()}}","name":"Shout","cost":"action","resources":[],
              "left":null,"aim":{"pick":"creature","count":1,"range":null,"relation":null,"area":null},"choices":[]}]}
            """);
        var usable = Assert.Single(free.GetProperty("usableFeatures").EnumerateArray());
        Assert.Equal(JsonValueKind.Null, usable.GetProperty("left").ValueKind);
        Assert.Equal(JsonValueKind.Null, usable.GetProperty("aim").GetProperty("range").ValueKind);

        var bare = Relayed<SessionCharacterData>("{}");
        Assert.Equal(JsonValueKind.Null, bare.GetProperty("usableFeatures").ValueKind);
        Assert.Equal(JsonValueKind.Null, bare.GetProperty("automationProblems").ValueKind);
    }

    // What an effect makes a creature do (ForcedBehaviour): on an NPC's token and on a character's sheet, the same record;
    // a source the viewer can't see comes with no id and no name.
    [Fact]
    public void What_a_creature_is_compelled_to_do_reaches_the_frontend_on_its_token_its_sheet_and_its_member_row()
    {
        var source = Guid.NewGuid();
        var token = Relayed<SceneTokenData>($$"""
            {"id":"{{Guid.NewGuid()}}","kind":"npc","name":"Zombie","compelled":[{"behaviour":"flee","sourceTokenId":"{{source}}","sourceName":"Ilse"},
              {"behaviour":"approach","sourceTokenId":null,"sourceName":null}]}
            """);
        var compelled = token.GetProperty("compelled").EnumerateArray().ToArray();
        Assert.Equal(("flee", source, "Ilse"), (compelled[0].GetProperty("behaviour").GetString(), compelled[0].GetProperty("sourceTokenId").GetGuid(),
            compelled[0].GetProperty("sourceName").GetString()));
        Assert.Equal((JsonValueKind.Null, JsonValueKind.Null), (compelled[1].GetProperty("sourceTokenId").ValueKind, compelled[1].GetProperty("sourceName").ValueKind));

        var sheet = Relayed<SessionCharacterData>($$"""
            {"id":"{{Guid.NewGuid()}}","compelled":[{"behaviour":"flee","sourceTokenId":null,"sourceName":null}]}
            """);
        Assert.Equal("flee", Assert.Single(sheet.GetProperty("compelled").EnumerateArray()).GetProperty("behaviour").GetString());
        Assert.Equal(JsonValueKind.Null, Relayed<SessionCharacterData>("{}").GetProperty("compelled").ValueKind);

        var member = Relayed<SessionMemberData>($$"""
            {"id":"{{Guid.NewGuid()}}","name":"Bram","compelled":[{"behaviour":"flee","sourceTokenId":"{{source}}","sourceName":"Ilse"}]}
            """);
        Assert.Equal(("flee", source), Assert.Single(member.GetProperty("compelled").EnumerateArray()) is var row
            ? (row.GetProperty("behaviour").GetString(), row.GetProperty("sourceTokenId").GetGuid()) : default);
        Assert.Equal(JsonValueKind.Null, Relayed<SessionMemberData>("{}").GetProperty("compelled").ValueKind);
    }

    // Stage 7: effects are records on sheets and members alike, read whatever the service's casing, sent on in camelCase.
    [Fact]
    public void Effects_AreRecords_OnSheetsAndMembers()
    {
        const string row = """{"Name":"Wild Shape","Choice":"fire","SecondsLeft":120}""";
        foreach (var effects in new[]
                 {
                     Relayed<SessionCharacterData>($$"""{"id":"{{Guid.NewGuid()}}","effects":[{{row}}]}""").GetProperty("effects"),
                     Relayed<TokenSheetData>($$"""{"effects":[{{row}}]}""").GetProperty("effects"),
                     Relayed<SessionMemberData>($$"""{"id":"{{Guid.NewGuid()}}","effects":[{{row}}]}""").GetProperty("effects"),
                 })
        {
            var e = Assert.Single(effects.EnumerateArray());
            Assert.Equal(("Wild Shape", "fire", 120), (e.GetProperty("name").GetString(), e.GetProperty("choice").GetString(), e.GetProperty("secondsLeft").GetInt32()));
        }
    }

    // A spell says how it is cast, whom it aims at and whom in its area it affects, and where it comes from.
    [Fact]
    public void A_spell_carries_its_ways_aim_and_source_label()
    {
        var spell = Relayed<SessionSpellData>($$"""
            {"id":"{{Guid.NewGuid()}}","name":"Sleep","level":1,"castingTime":"Action","range":"60 feet",
             "activations":[{"cost":"reaction","triggered":true},{"cost":"action","triggered":false}],
             "sources":[{"source":"Pact of the Tome","ability":"charisma","freeUsesLeft":null,"label":"Pact of the Tome"}],
             "effect":{"damageChoices":[],"spares":true,
               "area":{"shape":"wall","size":60,"width":1,"fromCaster":false,"origin":"point","selection":"chosen","height":20,"solidWall":true},
               "aim":{"pick":"point","count":null,"range":60,"relation":null,
                 "area":{"shape":"sphere","size":5,"width":5,"fromCaster":false,"origin":"point","selection":"chosen"} } } }
            """);
        Assert.Equal(new[] { ("reaction", true), ("action", false) }, spell.GetProperty("activations").EnumerateArray()
            .Select(a => (a.GetProperty("cost").GetString(), a.GetProperty("triggered").GetBoolean())));
        Assert.Equal("Pact of the Tome", Assert.Single(spell.GetProperty("sources").EnumerateArray()).GetProperty("label").GetString());
        var effect = spell.GetProperty("effect");
        var area = effect.GetProperty("area");
        Assert.False(area.TryGetProperty("fromCaster", out _));
        Assert.Equal(("point", "chosen", 20, true), (area.GetProperty("origin").GetString(), area.GetProperty("selection").GetString(),
            area.GetProperty("height").GetInt32(), area.GetProperty("solidWall").GetBoolean()));
        Assert.False(effect.TryGetProperty("targeting", out _));
        var targeting = effect.GetProperty("aim");
        Assert.Equal((JsonValueKind.Null, 60, "chosen"), (targeting.GetProperty("count").ValueKind, targeting.GetProperty("range").GetInt32(),
            targeting.GetProperty("area").GetProperty("selection").GetString()));
    }

    [Fact]
    public async Task UseFeature_sends_the_feature_its_targets_and_decisions()
    {
        var (target, key, option) = (Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
        var command = new UseFeatureCommand
        {
            SessionId = Guid.NewGuid(), CharacterId = Guid.NewGuid(), FeatureId = Guid.NewGuid(), TargetTokenIds = [target],
            Decisions = [new CastDecisionData(key, OptionId: option)], Token = "verified-token",
            AimCol = 4.5, AimRow = 7.5, SparedTokenIds = [target],
        };

        var (method, request, headers, result) = await Sent(client => client.UseFeature(command, "verified-token"), new { Log = new[] { "done" } });
        Assert.Equal("done", Assert.Single(result.Data!.Log));

        Assert.Equal("UseFeature", method);
        Assert.Contains("Authorization: Bearer verified-token", headers);
        Assert.Equal((command.SessionId, command.CharacterId, command.FeatureId),
            (request.GetProperty("sessionId").GetGuid(), request.GetProperty("characterId").GetGuid(), request.GetProperty("featureId").GetGuid()));
        Assert.Equal(target, Assert.Single(request.GetProperty("targetTokenIds").EnumerateArray()).GetGuid());
        // The nested records go in the client's own casing; the session service reads names case-insensitively (RpcDispatch).
        var decision = Assert.Single(request.GetProperty("decisions").EnumerateArray()).EnumerateObject()
            .ToDictionary(p => p.Name, p => p.Value, StringComparer.OrdinalIgnoreCase);
        Assert.Equal((key, option), (decision["key"].GetGuid(), decision["optionId"].GetGuid()));
        Assert.Equal((4.5, 7.5, target), (request.GetProperty("aimCol").GetDouble(), request.GetProperty("aimRow").GetDouble(),
            Assert.Single(request.GetProperty("sparedTokenIds").EnumerateArray()).GetGuid()));
        Assert.False(request.TryGetProperty("token", out _));
    }

    // aim-preview: the feature (or spell), its decisions and the point go as sent; the ids come back as the service gives them.
    [Fact]
    public async Task PreviewAim_sends_what_is_aimed_and_relays_whom_it_takes()
    {
        var (feature, key, option, undead) = (Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
        var command = new PreviewAimCommand
        {
            SessionId = Guid.NewGuid(), CharacterId = Guid.NewGuid(), FeatureId = feature,
            Decisions = [new CastDecisionData(key, OptionId: option)], AimCol = 3.5, AimRow = 9.5, SlotLevel = 4, Token = "verified-token",
        };
        var (method, request, _, result) = await Sent(client => client.PreviewAim(command, "verified-token"), new { AffectedTokenIds = new[] { undead } });

        Assert.Equal("PreviewAim", method);
        Assert.Equal((feature, 3.5, 9.5), (request.GetProperty("featureId").GetGuid(), request.GetProperty("aimCol").GetDouble(), request.GetProperty("aimRow").GetDouble()));
        // No spell named: absent or null, as the session service reads it.
        Assert.True(!request.TryGetProperty("spellId", out var spell) || spell.ValueKind == JsonValueKind.Null);
        Assert.Single(request.GetProperty("decisions").EnumerateArray());
        Assert.Equal(4, request.GetProperty("slotLevel").GetInt32());
        var web = JsonDocument.Parse(JsonSerializer.Serialize(result.Data, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase })).RootElement;
        Assert.Equal(undead, Assert.Single(web.GetProperty("affectedTokenIds").EnumerateArray()).GetGuid());
    }

    // A service reply read as BaseRpcClient reads it (Newtonsoft), then written as the controllers write it (camelCase).
    internal static JsonElement Relayed<T>(string serviceJson)
    {
        var data = Newtonsoft.Json.JsonConvert.DeserializeObject<T>(serviceJson, new Infrastructure.RpcClients.JsonElementConverter())!;
        var web = JsonSerializer.Serialize(data, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
        return JsonDocument.Parse(web).RootElement.Clone();
    }

    // What the real client puts on the wire: the method, params.request and the headers; answered as the service does.
    internal static async Task<(string Method, JsonElement Request, List<string> Headers, RpcResult<T> Result)> Sent<T>(
        Func<SessionRpcClient, Task<RpcResult<T>>> call, object data)
    {
        using var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["RpcServices:SessionService"] = $"http://{listener.LocalEndpoint}/"
        }).Build();
        var pending = call(new SessionRpcClient(config));
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));
        using var socket = await listener.AcceptTcpClientAsync(timeout.Token);
        var stream = socket.GetStream();
        using var reader = new StreamReader(stream, Encoding.UTF8, leaveOpen: true);
        var headers = new List<string>();
        while (await reader.ReadLineAsync(timeout.Token) is { Length: > 0 } line) headers.Add(line);
        var length = int.Parse(headers.Single(h => h.StartsWith("Content-Length:", StringComparison.OrdinalIgnoreCase)).Split(':')[1]);
        var body = new char[length];
        Assert.Equal(length, await reader.ReadBlockAsync(body, timeout.Token));
        using var json = JsonDocument.Parse(new string(body));
        var response = JsonSerializer.Serialize(new
        {
            jsonrpc = "2.0", id = json.RootElement.GetProperty("id"),
            result = new { IsSuccess = true, Data = data, Error = (string?)null, StatusCode = 200 }
        });
        await stream.WriteAsync(Encoding.UTF8.GetBytes($"HTTP/1.1 200 OK\r\nContent-Type: application/json\r\nContent-Length: {Encoding.UTF8.GetByteCount(response)}\r\nConnection: close\r\n\r\n{response}"), timeout.Token);
        var result = await pending.WaitAsync(timeout.Token);
        Assert.True(result.IsSuccess);
        return (json.RootElement.GetProperty("method").GetString()!,
            json.RootElement.GetProperty("params").GetProperty("request").Clone(), headers, result);
    }
}
