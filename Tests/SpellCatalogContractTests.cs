using System.Text.Json;
using Application.Commands.User.Workshop.CreateSpell;
using Application.Commands.User.Workshop.UpdateSpell;
using Application.Commands.User.Workshop.UpdateItem;
using Application.Interfaces.RpcClients;
using Infrastructure.RpcClients;
using Newtonsoft.Json;
using JsonSerializer = System.Text.Json.JsonSerializer;

namespace Tests;

public class SpellCatalogContractTests
{
    private static readonly JsonSerializerOptions Web = new(JsonSerializerDefaults.Web);
    private const string Payload = """
        {"hasVerbalComponent":true,"hasSomaticComponent":false,"hasMaterialComponent":true,
         "materialComponents":"two diamonds","atHigherLevels":"more targets","isRitual":true,"isConcentration":true,
         "materials":[{"tag":"diamond","description":"two diamonds","quantity":2,"costCp":50000,"perTarget":true,"consumed":true}]}
        """;

    [Fact]
    public void Both_commands_send_the_components_and_the_detail_returns_them()
    {
        foreach (var request in new object[] {
            JsonSerializer.Deserialize<CreateWorkshopSpellCommand>(Payload, Web)!,
            JsonSerializer.Deserialize<UpdateWorkshopSpellCommand>(Payload, Web)!
        })
        {
            var json = RpcPayload.Serialize(request);
            var fromWorkshop = JsonConvert.DeserializeObject<SpellDetail>(json)!;
            var http = JsonSerializer.SerializeToElement(fromWorkshop, Web);
            using var expected = JsonDocument.Parse(Payload);
            foreach (var field in expected.RootElement.EnumerateObject())
                Assert.True(JsonElement.DeepEquals(field.Value, http.GetProperty(field.Name)), field.Name);
        }
    }

    [Fact]
    public void Old_update_omits_fields_but_explicit_clears_are_forwarded()
    {
        var old = JsonSerializer.Deserialize<UpdateWorkshopSpellCommand>("{}", Web)!;
        using var omitted = JsonDocument.Parse(RpcPayload.Serialize(old));
        foreach (var name in new[] { "hasVerbalComponent", "hasSomaticComponent", "hasMaterialComponent", "materials",
            "materialComponents", "atHigherLevels", "isRitual", "isConcentration" })
            Assert.False(omitted.RootElement.TryGetProperty(name, out _));

        var clear = JsonSerializer.Deserialize<UpdateWorkshopSpellCommand>("""{"materials":[],"hasMaterialComponent":false}""", Web)!;
        using var sent = JsonDocument.Parse(RpcPayload.Serialize(clear));
        Assert.False(sent.RootElement.GetProperty("hasMaterialComponent").GetBoolean());
        Assert.Empty(sent.RootElement.GetProperty("materials").EnumerateArray());
    }

    [Fact]
    public void Automation_travels_unchanged_and_its_removal_is_explicit()
    {
        const string automation = """{"duration":{"amount":1,"unit":"minute"},"rules":[{"when":"applied","steps":[{"operation":"damage","dice":{"count":2,"die":"d6"},"damageType":"fire"}]}]}""";
        var update = JsonSerializer.Deserialize<UpdateWorkshopSpellCommand>($$"""{"automation":{{automation}}}""", Web)!;
        var json = RpcPayload.Serialize(update);
        using var sent = JsonDocument.Parse(json);
        using var expected = JsonDocument.Parse(automation);
        Assert.True(JsonElement.DeepEquals(expected.RootElement, sent.RootElement.GetProperty("automation")));
        Assert.False(sent.RootElement.GetProperty("clearAutomation").GetBoolean());

        var detail = JsonConvert.DeserializeObject<SpellDetail>(json, new JsonElementConverter())!;
        Assert.True(JsonElement.DeepEquals(expected.RootElement, detail.Automation!.Value));

        var keep = JsonSerializer.Deserialize<UpdateWorkshopSpellCommand>("{}", Web)!;
        using var kept = JsonDocument.Parse(RpcPayload.Serialize(keep));
        Assert.False(kept.RootElement.TryGetProperty("automation", out _));
    }

    [Fact]
    public void Item_scope_survives_both_serializers()
    {
        const string item = """
            {"capabilities":[{"modifiers":[{"spellClassId":"81458c4c-f0bf-4aeb-8857-238929ec3048"},{"thisWeaponOnly":true}]}]}
            """;
        var command = JsonSerializer.Deserialize<UpdateWorkshopItemCommand>(item, Web)!;
        var detail = JsonConvert.DeserializeObject<ItemDetail>(RpcPayload.Serialize(command), new JsonElementConverter())!;
        Assert.True(JsonElement.DeepEquals(command.Capabilities!.Value, detail.Capabilities!.Value));
    }
}

internal sealed class RpcPayload() : DotnetRpcClient("http://localhost")
{
    public static string Serialize(object request)
        => JsonConvert.SerializeObject(ToDict(request), new JsonElementConverter());
}
