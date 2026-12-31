using System.Collections;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using Application.Core.Responses;
using Application.Interfaces.RpcClients;

namespace Tests;

// A field a service sends and no record here has is dropped without a word: the client reads undefined. Data/session-wire.json and
// character-wire.json are the session and the character service's own lists of what they send (their GatewayWireTests writes them); each
// field of them is passed on, or left out here by name.
public class SessionWireTests
{
    private static readonly Dictionary<string, Type> Session = new()
    {
        ["SessionView"] = typeof(SessionData), ["SessionScene"] = typeof(SessionSceneData), ["SceneManager.DrawingView"] = typeof(DrawingData), ["SessionEncounter"] = typeof(SessionEncounterData),
        ["CombatManager.CombatResult"] = typeof(CombatResultData), ["DiceRoll"] = typeof(DiceRollData), ["DiceRolls"] = typeof(DiceRollsData),
        ["SpellInfo"] = typeof(SpellInfoData), ["ItemInfo"] = typeof(ItemInfoData), ["SessionManager.ConditionInfo"] = typeof(ConditionInfoData),
        ["SessionHistory.Dashboard"] = typeof(SessionDashboardData), ["CampaignSession"] = typeof(CampaignSessionData), ["SessionHistory.CampaignHistory"] = typeof(CampaignHistoryData),
        ["SessionNotice"] = typeof(SessionNoticeData), ["CastManager.TemplateRow"] = typeof(CreatureTemplateData), ["CastManager.CastNumbers"] = typeof(CastNumbersData),
        ["CombatManager.TargetOdds"] = typeof(TargetOddsData), ["SessionController.AimPreview"] = typeof(AimPreviewData),
    };

    private static readonly Dictionary<string, Type> Character = new()
    {
        ["GetCharacterByIdQuery.Result"] = typeof(CharacterSheetData), ["GetCharacterProgressionQuery.Result"] = typeof(CharacterProgressionData),
        ["PaginationResponse`1"] = typeof(PaginationResponse<CharacterListRow>), ["GetSharedCharactersListQuery.Row"] = typeof(SharedCharacterRow),
        ["CharacterDraft"] = typeof(CharacterDraftRow),
        ["GetCharacterSharesQuery.Row"] = typeof(CharacterShareRow), ["ChoiceDescriptor"] = typeof(CreationChoiceRow), ["GetLevelUpPreviewQuery.Result"] = typeof(LevelUpPreviewData),
        ["GetLearnableSpellsQuery.ClassRow"] = typeof(LearnableSpellClassRow), ["SpellDetails"] = typeof(CatalogSpellInfo), ["ItemDetails"] = typeof(CatalogItemInfo),
        ["GetInstanceChargesQuery.Result"] = typeof(InstanceChargesData),
    };

    // The service's type: its fields the client is not given, on purpose.
    private static readonly Dictionary<string, string> LeftOut = new()
    {
        // How the table places and fills the area; the client asks PreviewAim whom it covers.
        ["AreaSpec"] = """
                contiguous copies dispelsDarkness dispelsLight exclusive onCreature points selectionCount solid
                """,
        // What the table works the attack out from; the client shows its totals.
        ["CombatRules.AttackOption"] = """
                ability abilityModifier byItem finesse rangedWeapon unarmed
                """,
        // Who may see the roll: the service has already sent it to them alone.
        ["DiceRoll"] = """
                visibleTo
                """,
        // The rule's own name; the client shows the label.
        ["WeaponPropertyDefinition"] = """
                property
                """,
        // What the zone does, which the table applies itself.
        ["ZoneEffect"] = """
                alert alertTable antimagic antimagicImmune asks asksKey aura barrier barsGaseous becomes blocksSight breaksConcentration burnsAway
                conditionHeld costTowardCaster cover damagePool difficultForEnemiesOnly dimOnly dispelsDarkness disperses enclosure endsCasterOutside endsForm endsOnLeaving entrySave
                fog gas goesWithCaster grows halfCoverForCaster harms hitsObjects hold carriesHeld holdsOne immobile inAir keepsCondition keepsIn lays lift lightBeyond
                leashFeet lightDim marksSaved maxSize near noRangedWeaponAttacks occupantHeld ofForce onCasterTurnEnd onCasterTurnStart onSpellEnd
                onlyEnemies onlyTypes pushFeet reachesEthereal savedFor savesAs seesOut sparesCaster spellLevel staticOccupants stopsMissiles sunlight swim
                triggerBurst triggerAnswers triggerSpell undispellable undispellableOnceKept unless untilNextCommand wardsBothWays wardsDoors wardsSpells wardsTeleport wardsTeleportOf
                """,
        // The wall's numbers: each section comes with its own Hit Points.
        ["ZoneObject"] = """
                hp immune leaves sectionFeet vulnerable
                """,
        // What a layer does and is broken by, which the table applies itself.
        ["ZoneLayerEffect"] = """
                atLeast brokenByDamage brokenBySpells brokenByWind effect stopsMagicalRanged stopsNonmagicalRanged stopsSpells
                """,
        // What an option's label says instead of a hidden creature: the service has already put it there, both are empty as they leave it.
        ["ReactionOption"] = """
                about unseen
                """,
        // How the services keep a membership's requests in order; the client has its status.
        ["CampaignMembership"] = """
                lockedDecisions previousEpoch
                """,
    };

    private static readonly HashSet<string> Hidden = LeftOut
        .SelectMany(t => t.Value.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Select(f => $"{t.Key}.{f}")).ToHashSet();

    private static Dictionary<string, Dictionary<string, string>> Sent(string file)
        => JsonSerializer.Deserialize<Dictionary<string, Dictionary<string, string>>>(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Data", file)))!;

    [Fact]
    public void Every_field_the_session_service_sends_reaches_the_client() => Reaches(Sent("session-wire.json"), Session);

    [Fact]
    public void Every_field_the_character_service_sends_reaches_the_client() => Reaches(Sent("character-wire.json"), Character);

    [Fact]
    public void Nothing_is_left_out_that_no_service_sends()
        => Assert.Empty(Hidden.Except(Sent("session-wire.json").Concat(Sent("character-wire.json")).SelectMany(t => t.Value.Keys.Select(f => $"{t.Key}.{f}"))));

    private static void Reaches(Dictionary<string, Dictionary<string, string>> sent, Dictionary<string, Type> roots)
    {
        var lost = new SortedSet<string>(StringComparer.Ordinal);
        var seen = new HashSet<(string, Type)>();
        foreach (var (name, type) in roots) Compare(name, type);
        Assert.True(lost.Count == 0, "Lost in the gateway:\n" + string.Join("\n", lost));

        void Compare(string name, Type type)
        {
            if (!seen.Add((name, type))) return;
            var fields = type.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .ToDictionary(p => p.GetCustomAttribute<JsonPropertyNameAttribute>()?.Name ?? JsonNamingPolicy.CamelCase.ConvertName(p.Name), p => p.PropertyType);
            foreach (var (field, of) in sent[name])
            {
                if (Hidden.Contains($"{name}.{field}")) continue;
                if (!fields.TryGetValue(field, out var here)) lost.Add($"{name}.{field} ({type.Name})");
                else if (of.Length > 0 && Of(here) is { } next) Compare(of, next);
            }
        }
    }

    // The record a field's values are; null: passed on whole (JsonElement), or a plain value.
    private static Type? Of(Type type)
    {
        type = Nullable.GetUnderlyingType(type) ?? type;
        if (type.IsArray) return Of(type.GetElementType()!);
        if (type.IsGenericType && typeof(IEnumerable).IsAssignableFrom(type)) return Of(type.GetGenericArguments()[^1]);
        return type.IsEnum || type.Namespace?.StartsWith("System") == true ? null : type;
    }
}
