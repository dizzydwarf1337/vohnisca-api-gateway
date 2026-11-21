using System.Text.Json;
using Application.Interfaces.RpcClients;
using Newtonsoft.Json;

namespace Tests;

public class NpcContractTests
{
    [Theory]
    [InlineData("character")]
    [InlineData("bestiary")]
    public void Rpc_deserialize_and_http_serialize_preserve_existing_npc_builder_metadata(string role)
    {
        var id = Guid.NewGuid();
        var wire = System.Text.Json.JsonSerializer.Serialize(new
        {
            id, name = "QA065 NPC", description = "", source = "", creatureType = "humanoid", size = "medium", alignment = "unaligned",
            armorClass = 0, maxHitPoints = 0, hitDiceFormula = "", speed = 0, challengeRating = 0, proficiencyBonus = 2,
            specialSpeeds = new { }, abilityScores = new { strength = 17 }, savingThrowProficiencies = new[] { "strength" },
            skillBonuses = new { athletics = 4 }, damageResistances = Array.Empty<string>(), damageImmunities = Array.Empty<string>(),
            damageVulnerabilities = Array.Empty<string>(), conditionImmunities = Array.Empty<string>(), senses = new { },
            languages = Array.Empty<string>(), traits = Array.Empty<object>(), actions = Array.Empty<object>(),
            owner = (object?)null, visibility = "private", imagePath = (string?)null,
            role, hpFormula = role == "bestiary" ? "3d8+6" : null, rollHpOnSpawn = role == "bestiary",
            raceId = id, classId = id, level = 5, subclassId = id, isOwner = true,
        });
        var dto = JsonConvert.DeserializeObject<WorkshopNpcDetail>(wire)!;
        var http = System.Text.Json.JsonSerializer.SerializeToElement(dto, new JsonSerializerOptions(JsonSerializerDefaults.Web));
        using var expected = JsonDocument.Parse(wire);
        foreach (var name in new[] { "role", "hpFormula", "rollHpOnSpawn", "raceId", "classId", "level", "subclassId", "isOwner" })
        {
            Assert.True(http.TryGetProperty(name, out var value), $"Gateway dropped {name}");
            Assert.Equal(expected.RootElement.GetProperty(name).ToString(), value.ToString());
        }
        Assert.Equal(JsonValueKind.Null, http.GetProperty("owner").ValueKind);
    }
}
