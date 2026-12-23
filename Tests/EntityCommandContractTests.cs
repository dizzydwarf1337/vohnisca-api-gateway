using System.Text.Json;
using Application.Commands.User.Session.TakeCombatAction;
using Application.Interfaces.RpcClients;
using static Tests.FeatureContractTests;

namespace Tests;

// 1.17: an entity's command range, a stat block's speeds and its actions' numbers reach the frontend; "command" goes with
// the entity as its target.
public class EntityCommandContractTests
{
    [Fact]
    public void An_entitys_command_range_and_a_sheets_speeds_and_numbers_reach_the_frontend()
    {
        var entity = Relayed<SceneEntityData>("""
            {"kind":"Creature","sourceName":"Animate Dead","control":"dodgeUnlessCommanded","commandCost":"bonusAction",
             "turn":"own","dismissCost":null,"commandMoveFeet":null,"leashFeet":null,"canCommandNow":true,"interactions":false,
             "commandRangeFeet":60}
            """);
        Assert.Equal(60, entity.GetProperty("commandRangeFeet").GetInt32());

        var sheet = Relayed<TokenSheetData>("""
            {"saves":{},"resistances":[],"immunities":[],"vulnerabilities":[],"conditionImmunities":[],"effects":[],"attacks":[],
             "attacksPerAction":1,"deathSaves":false,"deathSaveSuccesses":0,"deathSaveFailures":0,
             "speeds":{"Fly":60},"actionNumbers":{"breath-weapon":{"name":"Breath Weapon","saveDc":15,"amount":null,"damageType":"Fire"},
               "healing-touch":{"name":"Healing Touch","saveDc":null,"amount":"2d8+4","damageType":null}}}
            """);
        Assert.Equal(60, sheet.GetProperty("speeds").GetProperty("Fly").GetInt32());
        var breath = sheet.GetProperty("actionNumbers").GetProperty("breath-weapon");
        Assert.Equal(("Breath Weapon", 15, "Fire"), (breath.GetProperty("name").GetString(), breath.GetProperty("saveDc").GetInt32(),
            breath.GetProperty("damageType").GetString()));
        Assert.Equal("2d8+4", sheet.GetProperty("actionNumbers").GetProperty("healing-touch").GetProperty("amount").GetString());

        var old = Relayed<TokenSheetData>("{}");
        Assert.Equal((JsonValueKind.Null, JsonValueKind.Null), (old.GetProperty("speeds").ValueKind, old.GetProperty("actionNumbers").ValueKind));
        Assert.Equal(JsonValueKind.Null, Relayed<SceneEntityData>("{}").GetProperty("commandRangeFeet").ValueKind);
    }

    [Fact]
    public async Task A_command_goes_with_its_entity_as_the_target()
    {
        var command = new TakeCombatActionCommand
        {
            SessionId = Guid.NewGuid(), TokenId = Guid.NewGuid(), Action = "command", TargetTokenId = Guid.NewGuid(), Token = "verified-token",
        };

        var (method, request, _, _) = await Sent(client => client.TakeCombatAction(command, "verified-token"), new { Log = new[] { "commands" } });
        Assert.Equal("TakeCombatAction", method);
        Assert.Equal(("command", command.TargetTokenId), (request.GetProperty("action").GetString(), request.GetProperty("targetTokenId").GetGuid()));
    }
}
