using System.Text.Json;

namespace Tests;

// The catalog's keys the services set beside the names: each answer below has the fields they added, and the gateway's has every
// one of them. The session's are SessionWireTests'.
public class CatalogKeysTests
{
    private const string Id = "70a2ccc2-1013-4d2c-8b69-2782f0ade337";
    private const string Qualified = """{"Name":"Magic Initiate","CatalogKey":"feat.magic-initiate","Of":[{"Name":"Cleric","CatalogKey":"class.cleric"}]}""";
    private const string Feature = $$"""{"Id":"{{Id}}","Name":"Rage","CatalogKey":"feature.barbarian-rage"}""";
    private const string Item = $$"""{"Id":"{{Id}}","Name":"Dagger","CatalogKey":"item.dagger"}""";
    private const string Spell = $$"""{"Id":"{{Id}}","Name":"Bless","CatalogKey":"spell.bless"}""";
    private const string Options = $$"""
        [{"Key":"k","ChoiceCatalogKey":"feature.sorcerer-metamagic","ChoiceQualified":{{Qualified}},"Options":[{"Value":"v","CatalogKey":"class.cleric",
          "Letter":"A","Copper":1500,"Items":[{"ItemId":"{{Id}}","Name":"Dagger","CatalogKey":"item.dagger","Quantity":2}]}]}]
        """;

    private static string Page(string row) => $$"""{"Items":[{{row}}],"Page":1,"PageSize":20,"PagesCount":1,"HasNextPage":false}""";

    private static string Named(string key, string more = "") => $$"""{"Id":"{{Id}}","Name":"n","CatalogKey":"{{key}}"{{more}}}""";

    public static readonly TheoryData<string, string, string> DotNet = new()
    {
        { "/races", "ListRaces", Page(Named("species.elf")) },
        { $"/races/{Id}", "GetRaceById", Named("species.elf", $$""","RacialFeatures":[{{Feature}}],"SubRaces":[{"Name":"High Elf","CatalogKey":"species.high-elf","Features":[{{Feature}}]}]""") },
        { "/classes", "ListClasses", Page(Named("class.bard")) },
        { $"/classes/{Id}", "GetClassById", Named("class.bard", $$"""
            ,"StartingWeaponProficiencies":[{"Weapon":{"Key":"k","Name":"Dagger","CatalogKey":"item.dagger"} }],"StartingEquipment":[{"Item":{{Item}},"Quantity":1}],
            "EquipmentChoices":[{"Name":"e","Options":[{"Label":"A: Dagger","Letter":"A","Copper":2800,"Items":[{"Item":{{Item}},"Quantity":2}]}]}],
            "LevelProgressions":[{"Level":1,"Features":[{{Feature}}]}],"Subclasses":[{"Name":"s","CatalogKey":"subclass.fiend-patron"}]
            """) },
        { "/backgrounds", "ListBackgrounds", Page(Named("background.acolyte")) },
        { $"/backgrounds/{Id}", "GetBackgroundById", Named("background.acolyte", $$""","BackgroundFeature":{{Feature}},"StartingEquipment":[{{Item}}]""") },
        { "/features", "ListFeatures", Page(Feature) }, { $"/features/{Id}", "GetFeatureById", Feature },
        { "/items", "ListItems", Page(Item) }, { $"/workshop/items/{Id}", "GetItemById", Named("item.dagger", $$""","GrantedSpells":[{{Spell}}]""") },
        { "/spells", "ListSpells", Page(Spell) }, { $"/spells/{Id}", "GetSpellById", Spell },
        { "/npcs", "ListNpcs", Page(Named("npc.ghast")) },
        { $"/npcs/{Id}", "GetNpcById", Named("npc.ghast", """
            ,"Traits":[{"Name":"Stench","CatalogKey":"npc-trait.stench"}],"Actions":[{"Name":"Claw","CatalogKey":"npc-action.claw"}]
            """) },
        // Passed on whole, the way the class builder's answers are.
        { "/workshop/subclasses", "ListSubclasses", Page("""{"Name":"s","CatalogKey":"subclass.fiend-patron","ClassCatalogKey":"class.warlock"}""") },
        { "/workshop/library", "ListLibrary", Page("""{"Name":"s","CatalogKey":null,"ClassCatalogKey":"class.warlock"}""") },
        { $"/workshop/classes/{Id}", "GetClassById", """{"Draft":{"LevelProgressions":[{"FeatureChoices":[{"ChoiceName":"Metamagic","ChoiceCatalogKey":"feature.sorcerer-metamagic"}]}]}}""" },

        { "/characters", "ListCharacters", Page($$"""{"Id":"{{Id}}","Race":{"Name":"Elf","CatalogKey":"species.elf"},"Background":{"Name":"Sage","CatalogKey":"background.sage"} }""") },
        { $"/characters/{Id}", "GetCharacterById", $$"""
            {"Id":"{{Id}}","Race":{"Name":"Elf","CatalogKey":"species.elf"},"SubRace":{"Name":"Drow","CatalogKey":"species.drow"},"Background":{"Name":"Sage","CatalogKey":"background.sage"},
             "Classes":[{"Name":"Warlock","CatalogKey":"class.warlock","SubClass":{"Name":"Fiend Patron","CatalogKey":"subclass.fiend-patron"} }],
             "WeaponProficiencies":[{"Weapon":{"Key":"k","Name":"Dagger","CatalogKey":"item.dagger"} }],
             "Features":[{"Name":"Rage","CatalogKey":"feature.barbarian-rage","SourceCatalogKey":"class.barbarian","SourceLevel":2,"Qualified":{{Qualified}}}],
             "Spellcasting":[{"ClassName":"Warlock","ClassCatalogKey":"class.warlock","KnownSpells":[{{Spell}}],"PreparedSpells":[{{Spell}}],"AlwaysPreparedSpells":[{{Spell}}]}],
             "SpellGrants":[{"Spell":{{Spell}},"Source":"Magic Initiate (Cleric)","SourceCatalogKey":null,"SourceQualified":{{Qualified}}}],
             "Items":[{"Name":"Dagger","CatalogKey":"item.dagger"}],"ItemSpells":[{"Spell":{{Spell}},"ItemName":"Wand","ItemCatalogKey":"item.wand"}],
             "PendingAbilityScoreImprovements":[{"ClassName":"Warlock","ClassCatalogKey":"class.warlock"}],
             "Attunement":{"Max":3,"Bonds":[{"Name":"Wand","CatalogKey":"item.wand"}],"Pending":[]},"WeaponMasteryRefs":[{"Name":"Club","CatalogKey":"item.club"}]}
            """ },
        { $"/characters/{Id}/spells/learnable", "GetLearnableSpells", $$"""[{"ClassName":"Bard","ClassCatalogKey":"class.bard","Spells":[{{Spell}}],"PreparableSpells":[{{Spell}}]}]""" },
        { $"/spells/{Id}/info", "GetSpellInfo", Spell }, { $"/items/{Id}/info", "GetItemInfo", Item },
    };

    [Theory]
    [MemberData(nameof(DotNet))]
    public async Task A_net_services_keys_reach_the_client(string path, string method, string data)
    {
        await using var host = await GatewayHost.Start();
        host.AnswerData(method, data);
        Same(JsonDocument.Parse(data).RootElement, await host.Get(path), method);
    }

    // Without it the service hides another user's own item from the one whose character holds it.
    [Theory]
    [InlineData("spells", "GetSpellInfo", Spell)]
    [InlineData("items", "GetItemInfo", Item)]
    public async Task A_card_opened_from_a_sheet_says_whose_sheet_it_is(string of, string method, string data)
    {
        await using var host = await GatewayHost.Start();
        host.AnswerData(method, data);
        var character = Guid.NewGuid();
        await host.Get($"/{of}/{Id}/info?characterId={character}");
        Assert.Equal(character.ToString(), (string?)host.Given(method)!["characterId"]);
    }

    [Theory]
    [InlineData("CREATION", "GetCreationOptions", Options)]
    [InlineData("LEVEL", "GetLevelUpOptions", Options)]
    [InlineData("PREVIEW", "GetLevelUpPreview", """
        {"ClassName":"Bard","ClassCatalogKey":"class.bard","Features":[{"Name":"Expertise","CatalogKey":"feature.bard-expertise"}],
         "Spellcasting":[{"ClassName":"Bard","ClassCatalogKey":"class.bard"}],"Resources":[{"Name":"Bardic Inspiration","Type":"bardicInspiration"}]}
        """)]
    public async Task The_choices_of_a_level_keep_their_keys(string of, string method, string data)
    {
        await using var host = await GatewayHost.Start();
        host.AnswerData(method, data);
        using var body = new StringContent("{}", System.Text.Encoding.UTF8, "application/json");
        using var answer = await host.Client.PostAsync(of switch
        {
            "CREATION" => "/characters/creation-options", "LEVEL" => $"/characters/{Id}/level-up-options", _ => $"/characters/{Id}/level-up-preview",
        }, body);
        var text = await answer.Content.ReadAsStringAsync();
        Assert.True(answer.IsSuccessStatusCode, text);
        Same(JsonDocument.Parse(data).RootElement, JsonDocument.Parse(text).RootElement.GetProperty("value"), method);
    }

    private const string Good = """{"id":"g","refId":"r","refName":"Longsword","refCatalogKey":"item.longsword"}""";
    private const string Card = """{"id":"c","refId":"r","refName":"Ghast","refCatalogKey":"npc.ghast","refData":{"catalogKey":"npc.ghast","statBlock":{"traits":[{"name":"Stench","catalogKey":"npc-trait.stench"}]}}}""";
    // As a player gets a renamed one.
    private const string Renamed = """{"id":"c","title":"Kind Innkeeper","refId":null,"refName":null,"refCatalogKey":null,"refData":{"creatureType":"Undead"} }""";
    private const string Deal = """{"id":"p","refId":null,"itemCardId":"c","snapshot":{"itemName":"Old wand","itemCatalogKey":null}}""";
    private const string Deposit = """{"id":"d","itemRefId":null,"itemName":"Old wand","itemCatalogKey":null}""";

    public static readonly TheoryData<string, string, string, string> Campaign = new()
    {
        { $"/campaigns/{Id}/cards", "ListCampaignCards", "items", $$"""{"items":[{{Card}},{{Renamed}}]}""" },
        { $"/campaign-cards/{Id}", "GetCampaignCard", "card", $$"""{"card":{{Card}}}""" },
        { $"/campaign-cards/{Id}", "GetCampaignCard", "card", $$"""{"card":{{Renamed}}}""" },
        { $"/campaigns/{Id}/item-cards", "ListItemCards", "items", $$"""{"items":[{"id":"bag","children":[{{Card}},{{Renamed}}]}]}""" },
        { $"/campaigns/{Id}/stashes", "ListStashes", "stashes", $$"""{"stashes":[{"id":"s","coins":{"gp":1},"items":[{{Card}},{{Renamed}}]}]}""" },
        { $"/campaign-shop-cards/{Id}/goods", "ListShopGoods", "goods", $$"""{"goods":[{{Good}}]}""" },
        { $"/stashes/{Id}/deposits", "ListStashDeposits", "stashDeposits", $$"""{"stashDeposits":[{{Deposit}},{"id":"e","itemRefId":"r","itemCatalogKey":"item.wand"}]}""" },
        { $"/shop-purchases/{Id}", "GetShopPurchase", "shopPurchase", $$"""{"shopPurchase":{{Deal}}}""" },
        { $"/campaign-cards/{Id}", "GetCampaignCard", "card", """{"card":{"id":"shop","meta":{"keeper":{"cardId":"c","name":"Innkeeper","catalogKey":"npc.commoner"}}}}""" },
        { $"/campaigns/{Id}/plans/{Id}", "GetPlan", "plan", """
            {"plan":{"id":"p","steps":[{"materials":[{"id":"m","catalogKey":"npc.ghast","card":{"title":"Ghast","catalogKey":"npc.ghast"}},{"id":"n","catalogKey":null,"card":null}]}]}}
            """ },
        { $"/campaigns/{Id}/history", "ListCampaignHistory", "items", """{"items":[{"id":"h","fromRef":null,"payload":{"name":"Longsword","catalogKey":"item.longsword","itemCatalogKey":null}}]}""" },
    };

    [Theory]
    [MemberData(nameof(Campaign))]
    public async Task The_campaigns_keys_reach_the_client_and_a_hidden_source_stays_empty(string path, string method, string field, string result)
    {
        await using var host = await GatewayHost.Start();
        host.Answer(method, result);
        var value = await host.Get(path);
        Same(JsonDocument.Parse(result).RootElement.GetProperty(field), value, method);
        // Nothing asks the workshop what a card is.
        Assert.Equal([method], host.Asked.Select(a => a.Method));
    }

    [Theory]
    [InlineData($"/campaigns/{Id}/search?q=x", "SearchCampaign", """{"cards":[],"quests":[{"id":"q","title":"The Lost Bell","status":"active"}]}""")]
    [InlineData($"/sources/{Id}/uses", "ListSourceUses", """{"cards":[{"id":"c","title":"Ghast","catalogKey":"npc.ghast"},{"id":"d","title":"Old Nan","catalogKey":null}]}""")]
    public async Task An_answer_passed_on_whole_keeps_what_the_campaign_adds_to_it(string path, string method, string result)
    {
        await using var host = await GatewayHost.Start();
        host.Answer(method, result);
        Same(JsonDocument.Parse(result).RootElement, await host.Get(path), method);
    }

    [Theory]
    [InlineData("&inTexts=true", true)]
    [InlineData("", null)]
    public async Task The_campaign_is_searched_by_its_texts_when_asked(string asked, bool? sent)
    {
        await using var host = await GatewayHost.Start();
        const string result = """{"cards":[{"id":"c","title":"Old Nan","excerpt":"…keeps the bell…"}],"chapters":[]}""";
        host.Answer("SearchCampaign", result);
        Same(JsonDocument.Parse(result).RootElement, await host.Get($"/campaigns/{Id}/search?q=bell{asked}"), "SearchCampaign");
        var given = host.Given("SearchCampaign")!;
        Assert.Equal((sent is not null, sent), (given.ContainsKey("inTexts"), (bool?)given["inTexts"]));
    }

    // Everything sent is received, under its camelCase name; what the gateway adds is its records' other fields, empty.
    private static void Same(JsonElement sent, JsonElement got, string path)
    {
        Assert.True(sent.ValueKind == got.ValueKind, $"{path}: {sent} -> {got}");
        switch (sent.ValueKind)
        {
            case JsonValueKind.Object:
                foreach (var field in sent.EnumerateObject())
                {
                    var name = JsonNamingPolicy.CamelCase.ConvertName(field.Name);
                    Assert.True(got.TryGetProperty(name, out var value), $"{path}.{name} is lost");
                    Same(field.Value, value, $"{path}.{name}");
                }
                break;
            case JsonValueKind.Array:
                Assert.Equal(sent.GetArrayLength(), got.GetArrayLength());
                foreach (var (a, b) in sent.EnumerateArray().Zip(got.EnumerateArray())) Same(a, b, path + "[]");
                break;
            default:
                Assert.True(sent.ToString() == got.ToString(), $"{path}: {sent} -> {got}");
                break;
        }
    }
}
