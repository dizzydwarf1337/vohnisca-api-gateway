using System.Text.Json;
using System.Text.Json.Nodes;

namespace Tests;

// The catalog of items over HTTP: what the page asks for reaches the workshop, and what it answers reaches the page.
public class ItemCatalogContractTests
{
    private const string Id = "70a2ccc2-1013-4d2c-8b69-2782f0ade337";
    private const string Page = $$$"""
        {"Total":7,"Corrected":true,"Page":1,"PageSize":20,"HasNextPage":false,"PagesCount":1,"Items":[
         {"Id":"{{{Id}}}","Name":"Weapon, +1","ItemType":"gear","Rarity":"uncommon","Weight":0,"ValueInCopper":41000,"Visibility":"public","Owner":null,"ImagePath":null,
          "PackSize":1,"Library":null,"CatalogKey":"item.weapon-1","CatalogCategory":"weapon","FamilyKey":"item.weapon-1","RequiresAttunement":true,"Labels":["Boss"],
          "Family":{"Key":"item.weapon-1","Name":"Weapon, +1","CatalogKey":"item.weapon-1","Count":38,"Matched":3,"Rarities":["uncommon"],"MinValueInCopper":41000,"MaxValueInCopper":45000}}]}
        """;

    private static void Same(string expected, JsonNode? actual) => Assert.True(JsonNode.DeepEquals(JsonNode.Parse(expected), actual), actual?.ToJsonString());

    [Theory]
    [InlineData("/items")]
    [InlineData("/workshop/items")]
    public async Task Every_filter_reaches_the_workshop(string path)
    {
        await using var host = await GatewayHost.Start();
        host.AnswerData("ListItems", Page);
        await host.Get(path + "?search=sword&match=name&grouped=true&familyKey=item.weapon-1&categories=weapon&categories=rod&rarities=veryRare"
                       + "&requiresAttunement=false&minValueInCopper=0&maxValueInCopper=500&labels=Boss&labels=%D0%9B%D0%B5%D1%81");
        var given = host.Given("ListItems")!;
        foreach (var (field, value) in new[]
                 {
                     ("match", "\"name\""), ("grouped", "true"), ("familyKey", "\"item.weapon-1\""), ("categories", """["weapon","rod"]"""), ("rarities", """["veryRare"]"""),
                     ("requiresAttunement", "false"), ("minValueInCopper", "0"), ("maxValueInCopper", "500"), ("labels", """["Boss","Лес"]"""),
                 })
            Same(value, given[field]);

        await host.Get(path);
        given = host.Given("ListItems")!;
        foreach (var field in new[] { "match", "familyKey", "requiresAttunement", "minValueInCopper", "maxValueInCopper" }) Assert.Null(given[field]);
    }

    [Fact]
    public async Task The_page_gets_the_families_and_the_count()
    {
        await using var host = await GatewayHost.Start();
        host.AnswerData("ListItems", Page);
        var value = await host.Get("/items?grouped=true");
        Assert.Equal((7, true), (value.GetProperty("total").GetInt32(), value.GetProperty("corrected").GetBoolean()));
        var row = JsonNode.Parse(value.GetProperty("items")[0].GetRawText())!;
        Assert.Equal(("weapon", "item.weapon-1", true), ((string?)row["catalogCategory"], (string?)row["familyKey"], (bool)row["requiresAttunement"]!));
        Same("""["Boss"]""", row["labels"]);
        Same("""{"key":"item.weapon-1","name":"Weapon, +1","catalogKey":"item.weapon-1","count":38,"matched":3,"rarities":["uncommon"],"minValueInCopper":41000,"maxValueInCopper":45000}""", row["family"]);
    }

    [Theory]
    [InlineData("/npcs", "ListNpcs")]
    [InlineData("/maps", "ListMaps")]
    public async Task Labels_narrow_the_other_lists_too(string path, string method)
    {
        await using var host = await GatewayHost.Start();
        host.AnswerData(method, """{"Items":[],"Page":1,"PageSize":20,"PagesCount":0,"HasNextPage":false}""");
        await host.Get(path + "?labels=Boss");
        Same("""["Boss"]""", host.Given(method)!["labels"]);
    }

    [Fact]
    public async Task Labels_are_set_and_listed()
    {
        await using var host = await GatewayHost.Start();
        host.AnswerData("SetContentLabels", """{"Labels":["Boss"]}""");
        host.AnswerData("ListContentLabels", """{"Items":[{"Label":"Boss","Count":2}]}""");

        using var answer = await host.Client.PutAsync($"/workshop/labels/item/{Id}", new StringContent("""{"labels":["Boss"]}""", System.Text.Encoding.UTF8, "application/json"));
        Assert.True(answer.IsSuccessStatusCode);
        Same("""{"labels":["Boss"]}""", JsonNode.Parse(await answer.Content.ReadAsStringAsync())!["value"]);
        var given = host.Given("SetContentLabels")!;
        Assert.Equal(("item", Id), ((string?)given["kind"], (string?)given["contentId"]));
        Same("""["Boss"]""", given["labels"]);

        Same("""{"items":[{"label":"Boss","count":2}]}""", JsonNode.Parse((await host.Get("/workshop/labels?kind=item")).GetRawText()));
        Assert.Equal("item", (string?)host.Given("ListContentLabels")!["kind"]);
    }

    // A form as the page sends it: a new weapon's numbers, whole and unread by the gateway.
    private static MultipartFormDataContent Form(string payload) => new() { { new StringContent(payload), "payload" } };

    [Fact]
    public async Task A_weapon_reaches_the_workshop_as_it_was_written()
    {
        await using var host = await GatewayHost.Start();
        host.AnswerData("CreateItem", $$"""{"Id":"{{Id}}","Revision":7}""");
        using var answer = await host.Client.PostAsync("/workshop/items", Form($$"""
            {"name":"Ember","itemType":"weapon","baseItemId":"{{Id}}","fromItemId":"{{Id}}","weapon":{"damageDice":"2d6","wrongField":1},"requirements":{"minLevel":5},"waterPints":0,"light":{"brightFeet":20,"dimFeet":40} }
            """));
        Assert.True(answer.IsSuccessStatusCode);
        var given = host.Given("CreateItem")!;
        Assert.Equal(("weapon", Id, Id), ((string?)given["itemType"], (string?)given["baseItemId"], (string?)given["fromItemId"]));
        // A wrong name too: the workshop refuses it at its field.
        Same("""{"damageDice":"2d6","wrongField":1}""", given["weapon"]);
        Same("""{"minLevel":5}""", given["requirements"]);
        Assert.Equal(0, (int?)given["waterPints"]);
        Assert.Equal((20, 40), ((int)given["light"]!["BrightFeet"]!, (int)given["light"]!["DimFeet"]!));
        // Left out, not zero: the workshop counts the price and the weight.
        Assert.False(given.ContainsKey("valueInCopper"));
        Assert.False(given.ContainsKey("weight"));
    }

    [Fact]
    public async Task An_edit_says_what_it_has_seen()
    {
        await using var host = await GatewayHost.Start();
        host.AnswerData("UpdateItem", $$"""{"Id":"{{Id}}","Revision":8}""");
        using var answer = await host.Client.PutAsync($"/workshop/items/{Id}", Form("""{"name":"Ember","expectedRevision":7,"itemType":"weapon"}"""));
        Assert.True(answer.IsSuccessStatusCode);
        Assert.Equal((7L, "weapon"), ((long)host.Given("UpdateItem")!["expectedRevision"]!, (string?)host.Given("UpdateItem")!["itemType"]));
    }

    [Fact]
    public async Task An_item_comes_with_its_numbers()
    {
        await using var host = await GatewayHost.Start();
        host.AnswerData("GetItemById", $$"""
            {"Id":"{{Id}}","Name":"Ember","Description":"","Source":"","Weight":3,"ValueInCopper":1500,"Rarity":"common","Visibility":"private","GrantedSpells":[],"AbilityScoreBonuses":{},"ArmorClassBonus":0,
             "ItemType":"weapon","Weapon":{"DamageDice":"1d8","DamageType":"slashing","VersatileDice":"1d10","Properties":["versatile"],"Category":"martial","IsMelee":true,"Mastery":"sap"},
             "Requirements":{"MinLevel":5,"MinAbilityScores":{"strength":13},"ClassIds":["{{Id}}"],"RaceIds":[]},"RequirementNames":[{"Id":"{{Id}}","Name":"Fighter","CatalogKey":"class.fighter"}],
             "Base":{"Id":"{{Id}}","Name":"Longsword","CatalogKey":"item.longsword"},"IsMine":true,"Revision":7,"WaterPints":4,"Light":{"BrightFeet":20,"DimFeet":40} }
            """);
        var item = JsonNode.Parse((await host.Get($"/items/{Id}")).GetRawText())!;
        Assert.Equal(("1d8", "1d10", "sap"), ((string?)item["weapon"]!["damageDice"], (string?)item["weapon"]!["versatileDice"], (string?)item["weapon"]!["mastery"]));
        Assert.Equal((5, 13, "Fighter"), ((int)item["requirements"]!["minLevel"]!, (int)item["requirements"]!["minAbilityScores"]!["strength"]!, (string?)item["requirementNames"]![0]!["name"]));
        Assert.Equal(4, (int?)item["waterPints"]);
        Assert.Equal((20, 40), ((int)item["light"]!["brightFeet"]!, (int)item["light"]!["dimFeet"]!));
        Assert.Equal(("Longsword", true, 7L), ((string?)item["base"]!["name"], (bool)item["isMine"]!, (long)item["revision"]!));
    }

    [Theory]
    [InlineData("/items")]
    [InlineData("/workshop/items")]
    public async Task Options_and_loot_pass_through(string path)
    {
        await using var host = await GatewayHost.Start();
        host.AnswerData("GetItemOptions", """{"Types":[{"Type":"weapon","NeedsBase":true}]}""");
        host.AnswerData("RollLoot", """{"Coins":{"Gp":12},"Items":[],"Seed":5}""");
        Same("""{"types":[{"type":"weapon","needsBase":true}]}""", JsonNode.Parse((await host.Get($"{path}/options?itemId={Id}")).GetRawText()));
        Assert.Equal(Id, (string?)host.Given("GetItemOptions")!["itemId"]);

        using var answer = await host.Client.PostAsync($"{path}/loot", new StringContent("""{"partyLevel":5,"hoard":true}""", System.Text.Encoding.UTF8, "application/json"));
        Same("""{"coins":{"gp":12},"items":[],"seed":5}""", JsonNode.Parse(await answer.Content.ReadAsStringAsync())!["value"]);
        Same("""{"partyLevel":5,"hoard":true}""", host.Given("RollLoot"));
    }
}
