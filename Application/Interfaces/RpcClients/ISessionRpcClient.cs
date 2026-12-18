using Application.Commands.User.Session.SetBreakableWalls;
using Application.Commands.User.Session.SetWallPiece;
using Application.Commands.User.Session.SetObjectToughness;
using Application.Commands.User.Session.SetTimeScale;
using Application.Commands.User.Session.PassTime;
using Application.Commands.User.Session.TimeCondition;
using Application.Commands.User.Session.CancelTimer;
using Application.Commands.User.Session.SetSceneVision;
using Application.Commands.User.Session.SetVisionGroups;
using Application.Commands.User.Session.SetTokenLight;
using Application.Commands.User.Session.PlaceSceneDoor;
using Application.Commands.User.Session.SetSceneLock;
using Application.Commands.User.Session.SetContainerContents;
using Application.Commands.User.Session.UseDoor;
using Application.Commands.User.Session.OpenContainer;
using Application.Commands.User.Session.TakeFromContainer;
using Application.Commands.User.Session.PutIntoContainer;
using Application.Commands.User.Session.UnlockLock;
using Application.Commands.User.Session.GatherSpill;
using Application.Commands.User.Session.IgniteSceneTerrain;
using Application.Commands.User.Session.SetSceneWalls;
using Application.Queries.User.Session.GetSpellInfo;
using Application.Queries.User.Session.GetItemInfo;
using Application.Commands.User.Session.SetLongRest;
using Application.Commands.User.Session.EquipSessionItem;
using Application.Commands.User.Session.UnequipSessionItem;
using Application.Commands.User.Session.DropItem;
using Application.Commands.User.Session.UseItemCharges;
using Application.Commands.User.Session.ActivateItemCapability;
using Application.Commands.User.Session.ResolveLastCharge;
using Application.Commands.User.Session.PickUpItem;
using Application.Commands.User.Session.UseItem;
using Application.Commands.User.Session.ThrowItem;
using Application.Commands.User.Session.AddSceneTerrain;
using Application.Commands.User.Session.UpdateSceneTerrain;
using Application.Commands.User.Session.RemoveSceneTerrain;
using Application.Queries.User.Session.GetEncounter;
using Application.Commands.User.Session.CastSpell;
using Application.Commands.User.Session.SetShortRest;
using Application.Commands.User.Session.TakeLongRest;
using Application.Commands.User.Session.StartCombat;
using Application.Commands.User.Session.JoinCombat;
using Application.Commands.User.Session.RemoveCombatant;
using Application.Commands.User.Session.SetInitiative;
using Application.Commands.User.Session.EndTurn;
using Application.Commands.User.Session.EndCombat;
using Application.Commands.User.Session.SetSpent;
using Application.Commands.User.Session.Dash;
using Application.Commands.User.Session.FrightenSceneToken;
using Application.Commands.User.Session.SetHeroicInspiration;
using Application.Commands.User.Session.GiveHeroicInspiration;
using Application.Commands.User.Session.DecideHeroicInspiration;
using Application.Commands.User.Session.AnswerReaction;
using Application.Commands.User.Session.StopMove;
using Application.Commands.User.Session.RecoverAmmunition;
using Application.Commands.User.Session.GiveAway;
using Application.Commands.User.Session.ReadyAction;
using Application.Commands.User.Session.TriggerReady;
using Application.Commands.User.Session.ReadySpell;
using Application.Commands.User.Session.Search;
using Application.Commands.User.Session.Study;
using Application.Commands.User.Session.Utilize;
using Application.Commands.User.Session.Influence;
using Application.Commands.User.Session.ResolveInfluence;
using Application.Commands.User.Session.AnnounceSpell;
using Application.Commands.User.Session.Attack;
using Application.Queries.User.Session.GetDiceRolls;
using Application.Commands.User.Session.RollDice;
using Application.Commands.User.Session.RollCheck;
using Application.Queries.User.Session.GetScene;
using Application.Commands.User.Session.SetScene;
using Application.Commands.User.Session.LoadMapLevel;
using Application.Commands.User.Session.SaveSceneToMap;
using Application.Commands.User.Session.PlaceWorkshopNpc;
using Application.Commands.User.Session.SetSceneFog;
using Application.Commands.User.Session.RevealSceneCells;
using Application.Commands.User.Session.AddSceneToken;
using Application.Commands.User.Session.UpdateSceneToken;
using Application.Commands.User.Session.DestroySceneItem;
using Application.Commands.User.Session.RemoveSceneToken;
using Application.Commands.User.Session.RemoveSceneArea;
using Application.Commands.User.Session.TakeCombatAction;
using Application.Commands.User.Session.MoveSceneToken;
using Application.Commands.User.Session.ApplySessionAction;
using Application.Commands.User.Session.EndSession;
using Application.Commands.User.Session.JoinSession;
using Application.Commands.User.Session.LeaveSession;
using Application.Commands.User.Session.OpenSession;
using Application.Commands.User.Session.SetSessionReady;
using Application.Commands.User.Session.StartSession;
using Application.Commands.User.Session.SetSessionJoinable;
using Application.Queries.User.Session.GetCampaignSession;
using Application.Queries.User.Session.GetSession;
using Application.Queries.User.Session.ListMySessions;
using Application.Queries.User.Session.GetSessionDashboard;
using Application.Queries.User.Session.GetCampaignHistory;

namespace Application.Interfaces.RpcClients;

// The session service (game sessions of a campaign: lobby and play).
public interface ISessionRpcClient
{
    Task<RpcResult<SessionData>> OpenSession(OpenSessionCommand request, string token);
    Task<RpcResult<CampaignSessionData>> GetCampaignSession(GetCampaignSessionQuery request, string token);
    Task<RpcResult<SessionData>> GetSession(GetSessionQuery request, string token);
    Task<RpcResult<List<SessionNoticeData>>> ListMySessions(ListMySessionsQuery request, string token);
    Task<RpcResult<SessionDashboardData>> GetSessionDashboard(GetSessionDashboardQuery request, string token);
    Task<RpcResult<CampaignHistoryData>> GetCampaignHistory(GetCampaignHistoryQuery request, string token);
    Task<RpcResult<SessionData>> JoinSession(JoinSessionCommand request, string token);
    Task<RpcResult<SessionData>> LeaveSession(LeaveSessionCommand request, string token);
    Task<RpcResult<SessionData>> SetSessionReady(SetSessionReadyCommand request, string token);
    Task<RpcResult<SessionData>> StartSession(StartSessionCommand request, string token);
    Task<RpcResult<SessionData>> SetSessionJoinable(SetSessionJoinableCommand request, string token);
    Task<RpcResult<SessionData>> SetCarryingAffectsMovement(Application.Commands.User.Session.SetCarryingAffectsMovement.SetCarryingAffectsMovementCommand request, string token);
    Task<RpcResult<SessionData>> SetRequireSpellComponents(Application.Commands.User.Session.SetRequireSpellComponents.SetRequireSpellComponentsCommand request, string token);
    Task<RpcResult<SessionData>> ApplySessionAction(ApplySessionActionCommand request, string token);
    Task<RpcResult<bool>> EndSession(EndSessionCommand request, string token);
    Task<RpcResult<SessionData>> SetShortRest(SetShortRestCommand request, string token);
    Task<RpcResult<SessionData>> SetLongRest(SetLongRestCommand request, string token);
    Task<RpcResult<SessionData>> EquipSessionItem(EquipSessionItemCommand request, string token);
    Task<RpcResult<SessionData>> UnequipSessionItem(UnequipSessionItemCommand request, string token);
    Task<RpcResult<SessionData>> DropItem(DropItemCommand request, string token);
    Task<RpcResult<SessionData>> UseItemCharges(UseItemChargesCommand request, string token);
    Task<RpcResult<CombatResultData>> ActivateItemCapability(ActivateItemCapabilityCommand request, string token);
    Task<RpcResult<SessionData>> ResolveLastCharge(ResolveLastChargeCommand request, string token);
    Task<RpcResult<SessionData>> PickUpItem(PickUpItemCommand request, string token);
    Task<RpcResult<SessionSceneData>> SetSceneVision(SetSceneVisionCommand request, string token);
    Task<RpcResult<SessionData>> SetVisionGroups(SetVisionGroupsCommand request, string token);
    Task<RpcResult<SessionData>> SetTimeScale(SetTimeScaleCommand request, string token);
    Task<RpcResult<SessionData>> PassTime(PassTimeCommand request, string token);
    Task<RpcResult<SessionData>> TimeCondition(TimeConditionCommand request, string token);
    Task<RpcResult<SessionData>> CancelTimer(CancelTimerCommand request, string token);
    Task<RpcResult<SessionSceneData>> SetTokenLight(SetTokenLightCommand request, string token);
    Task<RpcResult<SessionSceneData>> PlaceSceneDoor(PlaceSceneDoorCommand request, string token);
    Task<RpcResult<SessionSceneData>> SetSceneLock(SetSceneLockCommand request, string token);
    Task<RpcResult<SessionSceneData>> SetObjectToughness(SetObjectToughnessCommand request, string token);
    Task<RpcResult<SessionSceneData>> SetBreakableWalls(SetBreakableWallsCommand request, string token);
    Task<RpcResult<SessionSceneData>> SetWallPiece(SetWallPieceCommand request, string token);
    Task<RpcResult<SessionSceneData>> SetContainerContents(SetContainerContentsCommand request, string token);
    Task<RpcResult<SessionData>> UseDoor(UseDoorCommand request, string token);
    Task<RpcResult<SessionData>> OpenContainer(OpenContainerCommand request, string token);
    Task<RpcResult<SessionData>> TakeFromContainer(TakeFromContainerCommand request, string token);
    Task<RpcResult<SessionData>> PutIntoContainer(PutIntoContainerCommand request, string token);
    Task<RpcResult<CombatResultData>> UnlockLock(UnlockLockCommand request, string token);
    Task<RpcResult<CombatResultData>> UseItem(UseItemCommand request, string token);
    Task<RpcResult<CombatResultData>> ThrowItem(ThrowItemCommand request, string token);
    Task<RpcResult<SessionSceneData>> AddSceneTerrain(AddSceneTerrainCommand request, string token);
    Task<RpcResult<SessionSceneData>> UpdateSceneTerrain(UpdateSceneTerrainCommand request, string token);
    Task<RpcResult<SessionSceneData>> RemoveSceneTerrain(RemoveSceneTerrainCommand request, string token);
    Task<RpcResult<SessionData>> TakeLongRest(TakeLongRestCommand request, string token);
    Task<RpcResult<CombatResultData>> CastSpell(CastSpellCommand request, string token);

    Task<RpcResult<SessionSceneData>> GetScene(GetSceneQuery request, string token);
    Task<RpcResult<SessionData>> GatherSpill(GatherSpillCommand request, string token);
    Task<RpcResult<SessionSceneData>> IgniteSceneTerrain(IgniteSceneTerrainCommand request, string token);
    Task<RpcResult<SessionSceneData>> SetSceneWalls(SetSceneWallsCommand request, string token);
    Task<RpcResult<SpellInfoData>> GetSpellInfo(GetSpellInfoQuery request, string token);
    Task<RpcResult<ItemInfoData>> GetItemInfo(GetItemInfoQuery request, string token);
    Task<RpcResult<SessionSceneData>> SetScene(SetSceneCommand request, string token);
    // The workshop's maps and NPCs at the table.
    Task<RpcResult<SessionSceneData>> LoadMapLevel(LoadMapLevelCommand request, string token);
    Task<RpcResult<SessionSceneData>> SaveSceneToMap(SaveSceneToMapCommand request, string token);
    Task<RpcResult<SessionSceneData>> PlaceWorkshopNpc(PlaceWorkshopNpcCommand request, string token);
    Task<RpcResult<SessionSceneData>> SetSceneFog(SetSceneFogCommand request, string token);
    Task<RpcResult<SessionSceneData>> RevealSceneCells(RevealSceneCellsCommand request, string token);
    Task<RpcResult<SessionSceneData>> AddSceneToken(AddSceneTokenCommand request, string token);
    Task<RpcResult<SessionSceneData>> UpdateSceneToken(UpdateSceneTokenCommand request, string token);
    Task<RpcResult<SessionSceneData>> RemoveSceneToken(RemoveSceneTokenCommand request, string token);
    Task<RpcResult<SessionSceneData>> DestroySceneItem(DestroySceneItemCommand request, string token);
    Task<RpcResult<SessionSceneData>> RemoveSceneArea(RemoveSceneAreaCommand request, string token);
    Task<RpcResult<CombatResultData>> TakeCombatAction(TakeCombatActionCommand request, string token);
    Task<RpcResult<SessionSceneData>> MoveSceneToken(MoveSceneTokenCommand request, string token);

    Task<RpcResult<DiceRollsData>> GetDiceRolls(GetDiceRollsQuery request, string token);
    Task<RpcResult<DiceRollData>> RollDice(RollDiceCommand request, string token);
    Task<RpcResult<DiceRollData>> RollCheck(RollCheckCommand request, string token);

    Task<RpcResult<SessionEncounterData>> GetEncounter(GetEncounterQuery request, string token);
    Task<RpcResult<SessionEncounterData>> StartCombat(StartCombatCommand request, string token);
    Task<RpcResult<SessionEncounterData>> JoinCombat(JoinCombatCommand request, string token);
    Task<RpcResult<SessionEncounterData>> RemoveCombatant(RemoveCombatantCommand request, string token);
    Task<RpcResult<SessionEncounterData>> SetInitiative(SetInitiativeCommand request, string token);
    Task<RpcResult<SessionEncounterData>> EndTurn(EndTurnCommand request, string token);
    Task<RpcResult<bool>> EndCombat(EndCombatCommand request, string token);
    Task<RpcResult<SessionEncounterData>> SetSpent(SetSpentCommand request, string token);
    Task<RpcResult<SessionEncounterData>> Dash(DashCommand request, string token);
    Task<RpcResult<CombatResultData>> FrightenSceneToken(FrightenSceneTokenCommand request, string token);
    Task<RpcResult<SessionData>> SetHeroicInspiration(SetHeroicInspirationCommand request, string token);
    Task<RpcResult<SessionData>> GiveHeroicInspiration(GiveHeroicInspirationCommand request, string token);
    Task<RpcResult<SessionData>> DecideHeroicInspiration(DecideHeroicInspirationCommand request, string token);
    Task<RpcResult<CombatResultData>> Attack(AttackCommand request, string token);
    Task<RpcResult<CombatResultData>> AnswerReaction(AnswerReactionCommand request, string token);
    Task<RpcResult<CombatResultData>> StopMove(StopMoveCommand request, string token);
    Task<RpcResult<CombatResultData>> RecoverAmmunition(RecoverAmmunitionCommand request, string token);
    Task<RpcResult<CombatResultData>> GiveAway(GiveAwayCommand request, string token);
    Task<RpcResult<CombatResultData>> ReadyAction(ReadyActionCommand request, string token);
    Task<RpcResult<CombatResultData>> TriggerReady(TriggerReadyCommand request, string token);
    Task<RpcResult<CombatResultData>> ReadySpell(ReadySpellCommand request, string token);
    Task<RpcResult<CombatResultData>> Search(SearchCommand request, string token);
    Task<RpcResult<CombatResultData>> Study(StudyCommand request, string token);
    Task<RpcResult<CombatResultData>> Utilize(UtilizeCommand request, string token);
    Task<RpcResult<CombatResultData>> Influence(InfluenceCommand request, string token);
    Task<RpcResult<CombatResultData>> ResolveInfluence(ResolveInfluenceCommand request, string token);
    Task<RpcResult<CombatResultData>> AnnounceSpell(AnnounceSpellCommand request, string token);
}

// The session as the user may see it. Status: "lobby" | "live"; ShortRest: the GM called
// one. Enum values (conditions, resources, dice) come as camelCase names.
public record SessionData(
    Guid Id,
    Guid CampaignId,
    string CampaignTitle,
    Guid GmUserId,
    string GmName,
    string Status,
    DateTime OpenedAt,
    DateTime? StartedAt,
    bool ShortRest,
    // The GM called a long rest: players change their prepared spells until it ends.
    bool LongRest,
    List<SessionPlayerData> Players,
    List<SessionLogData> Log,
    // Characters that share sight (automatic sight).
    List<VisionGroupData>? VisionGroups = null,
    // The game time: Seconds as of At (out of a fight it runs on at Scale times the real
    // time; in a fight a round is 6 seconds), and what ends when.
    SessionClockData? Clock = null,
    // Out of a fight: what each token readied ("hiding", "rage"...); the characters helped
    // (advantage on their next ability check).
    Dictionary<Guid, List<string>>? Readied = null,
    List<Guid>? Helped = null,
    // Players may join it now (the GM opens and closes it).
    bool Joinable = true,
    // Influence requests waiting on the GM's word (the GM's all, a player's own).
    List<InfluenceAttemptData>? Influences = null,
    // I-03: what each character's rest is focused on, by character — it takes when the rest ends (a player's own).
    Dictionary<Guid, RestFocusData>? RestFocus = null,
    // I-12: what the characters carry bears on their Speed (the GM's setting).
    bool CarryingAffectsMovement = true,
    // F-02: spells' Material components are required (the GM's setting).
    bool RequireSpellComponents = false,
    // F-12: a command waits on a Heroic Inspiration decision.
    SessionHeldData? Held = null,
    // Stage 09.4: what the viewer may do here — the GM everything, a helping co-master the table keys of their set.
    SessionViewerData? Viewer = null);

public record SessionViewerData(bool Gm, List<string> Table);

// F-12: the roll a held command waits on — to its player and the GM as rolled (no DC, AC or outcome); to anyone else
// Waiting alone. Step: which roll of the command (a decision names it); CanReroll: the viewer is its player; Reserved: the
// characters whose inspiration a reroll earlier in the command has reserved (the GM's all, a player's own).
public record SessionHeldData(
    bool Waiting, Guid? Id = null, int? Step = null, Guid? CharacterId = null, string? CharacterName = null, string? Purpose = null,
    string? Expression = null, int? Total = null, List<DiceTermData>? Terms = null, bool CanReroll = false, List<Guid>? Reserved = null);

// I-12: what a character carries (SRD 5.2.1): Weight, Capacity and DragLimit in pounds; State "within" | "overCarry" | "overDrag".
public record LoadData(double Weight, double Capacity, double DragLimit, string State);

// ItemId: the inventory row (an instance) or a bond's instance; Attune false: ending the bond.
public record RestFocusData(Guid ItemId, bool Attune);

public record InfluenceAttemptData(Guid Id, Guid ActorTokenId, Guid? CharacterId, Guid TargetTokenId, string Skill, string Request);

// Kind: "spell" | "condition" | "wake"; EndsAt: in game seconds.
public record SessionClockData(double Seconds, DateTime? At, double Scale, List<SessionTimerData> Timers);
public record SessionTimerData(Guid Id, string Kind, string Name, double EndsAt, Guid? TokenId, Guid? CharacterId, string? Condition,
    Guid? SpellId = null, Guid? CasterId = null, string? SpellName = null);

public record VisionGroupData(Guid Id, string Name, List<Guid> CharacterIds);
public record VisionGroupInputData(string Name, List<Guid> CharacterIds);

// The scene's sight: automatic or by hand, its light ("bright" | "dim" | "dark"), how far
// anyone sees (null: the whole map).
public record SceneVisionData(bool Auto, string Light, int? RangeFeet);

// Character: the whole sheet in play (the user's own, or every one for the GM); Member:
// what the table sees of it.
// FearOf (F-06): the tokens its character is Frightened of that the viewer may see — to its player and the GM.
// SpareInspiration (F-12): it holds a Heroic Inspiration to give away — to its player and the GM.
public record SessionPlayerData(Guid UserId, string Username, bool Ready, SessionCharacterData? Character, SessionMemberData? Member, List<Guid>? FearOf = null, bool SpareInspiration = false);

public record SessionMemberData(
    Guid Id,
    string Name,
    string AvatarUrl,
    int Level,
    string Classes,
    int MaxHitPoints,
    int CurrentHitPoints,
    int TemporaryHitPoints,
    bool IsDead,
    List<string> Conditions,
    string? Concentration,
    List<string> Effects,
    Dictionary<string, string>? EffectChoices = null,
    // F-12: the table sees who holds Heroic Inspiration — whom a spare one may go to.
    bool HasInspiration = false,
    int? PassivePerception = null);

// Kind "combat": what an attack or a spell did (Text may run over several lines).
public record SessionLogData(DateTime At, Guid UserId, Guid? CharacterId, string Text, string? Kind);

// The dashboard: Open — sessions in the user's campaigns now; Recent — the latest ones over
// that they ran or played in, newest first; PlaytimeMinutes — played in sessions over.
// A campaign's sessions over (newest first) and its totals.
public record CampaignHistoryData(List<SessionSummaryData> Sessions, int SessionsPlayed, int PlaytimeMinutes, int Total);

public record SessionDashboardData(List<SessionSummaryData> Open, List<SessionSummaryData> Recent, int SessionsPlayed, int PlaytimeMinutes);

// Gm: the user ran it. Status: "lobby" | "live" | "ended" | "cancelled". Fights: how many
// were started. Log: its last lines, as the user may read them.
public record SessionSummaryData(
    Guid Id, Guid CampaignId, string CampaignTitle, Guid GmUserId, string GmName, bool Gm, string Status,
    DateTime OpenedAt, DateTime? StartedAt, DateTime? EndedAt, bool KeptGameState, List<SessionSummaryPlayerData> Players,
    int DiceRolled, int Fights, List<SessionLogData> Log);

public record SessionSummaryPlayerData(Guid UserId, string Username, Guid CharacterId, string? CharacterName);

public record SessionCharacterData(
    Guid Id,
    string Name,
    string AvatarUrl,
    int Level,
    string Classes,
    int MaxHitPoints,
    int CurrentHitPoints,
    int TemporaryHitPoints,
    int ArmorClass,
    string ArmorClassSource,
    int Speed,
    int DeathSaveSuccesses,
    int DeathSaveFailures,
    bool IsDead,
    List<string> Conditions,
    int Exhaustion,
    SessionSpellRef? Concentration,
    int? ConcentrationCheckDc,
    List<string> Effects,
    List<SessionSlotData> SpellSlots,
    List<SessionResourceData> Resources,
    List<SessionHitDiceData> HitDice,
    List<SessionSpellData> Spells,
    List<AttackOptionData> Attacks,
    int? SpellAttackBonus,
    List<InventoryRowData> Inventory,
    // Only during a long rest: the spells each class may prepare.
    List<PrepClassData>? Preparation,
    // Its class features' actions at the table: "rage", "reckless", "secondWind", "actionSurge", "layOnHands".
    List<string> ClassActions,
    // What the caster of a spell on it picked, by the effect's name (Resistance: "Fire").
    Dictionary<string, string>? EffectChoices = null,
    // The Metamagic options it knows ("quickened", "distant"...).
    List<string>? Metamagic = null,
    // Brutal Strike: the effects it may pick, and how many at once.
    List<string>? BrutalStrike = null,
    int BrutalEffects = 0,
    List<BondRowData>? Bonds = null,
    LoadData? Load = null,
    // F-07: the concentration saves it owes, first to roll first; Waiting: the damage of that one's hit isn't all in.
    List<ConcentrationRowData>? ConcentrationChecks = null,
    // F-12: Heroic Inspiration.
    bool HasInspiration = false,
    // Pact of the Blade: the weapons it may make its pact weapon (null: not a Pact of the Blade warlock).
    List<string>? PactBladeChoices = null, PactBladeData? PactBlade = null,
    int? PassivePerception = null);

public record PactBladeData(string Name, bool Conjured);

public record ConcentrationRowData(int Dc, bool Waiting);

// What a character carries. Kind: "weapon" | "armor" | "shield" | "gear"; Slot: where it's
// worn ("mainHand", "offHand", "armor", "shield", "accessory"; null in the pack); Throw: what
// throwing it does ("acid", "fire", "holy", "net", "oil", "caltrops", "bearings"; "item": it
// just lands; null: a weapon thrown with an attack).
// ItemId: what actions name the row by — a tracked item's instance (I-03), else the catalog item.
public record InventoryRowData(
    Guid ItemId, string Name, string Kind, int Quantity, string? Slot, bool Light, bool TwoHanded, bool Wearable,
    string? Throw, int ThrowRange, Guid? InstanceId = null, Guid? CatalogItemId = null, bool Attuned = false,
    // I-04: false when the item requires attunement the character lacks — its magic doesn't work.
    bool Unresolved = false, bool EffectsActive = true,
    // Every slot the row is in: a pair of one stack (two daggers) in both hands.
    List<string>? Slots = null,
    // I-08: its charges (null: it has none).
    ChargesData? Charges = null,
    // I-09: what using it does — its activated capabilities (null: none).
    List<CapabilityData>? Capabilities = null,
    // F-02: a Spellcasting Focus for the focus slot — "held" | "worn"; null: not one.
    string? Focus = null);

// I-09: an activated capability as the table offers it (session-service's CharacterView.CapabilityView): Cost "action" |
// "bonus" | "reaction" | "none" | "long"; Target "self" | "creature" | "effect"; Resource "none" | "charges" | "consume" |
// "uses"; Does: what the table plays; Manual: what the GM plays; Spell: the spell it casts, at SpellLevel; WhyNot: why
// it can't be used now.
public record CapabilityData(
    Guid Id, string Name, string Cost, string Target, int RangeFeet, string Resource, int MinCharges, int? MaxCharges, int? UsesLeft,
    List<string> Does, List<string> Manual, SessionSpellData? Spell, int SpellLevel, int LevelPerExtraCharge, string? WhyNot);

// I-03: a bond, also to an item no longer carried (a Short Rest ends it); Pending: a claim waiting for
// another creature's bond to end.
public record BondRowData(Guid InstanceId, string Name, bool InInventory, bool Cursed, bool Pending);

// Rule: "all" (change any), "one" (replace one this rest), "levelUp" (changes on a level up).
public record PrepClassData(Guid ClassId, string ClassName, string Rule, int Max, int Prepared, List<PrepSpellData> Spells);

public record PrepSpellData(Guid Id, string Name, int Level, string School, bool Prepared, bool Concentration, bool Ritual);

// An attack the character can make (CombatRules.AttackOption): damage is DiceCount dice of
// DieFaces + DamageBonus (DamageMin: a die below it counts as it); Ranged: a ranged attack; Reach
// in feet for melee, RangeNormal / RangeLong for ranged; BonusAction: the two-weapon extra attack.
public record AttackOptionData(
    string Id,
    string Name,
    int AttackBonus,
    int DiceCount,
    int DieFaces,
    int DamageBonus,
    int? DamageMin,
    string DamageType,
    bool Ranged,
    int Reach,
    int? RangeNormal,
    int? RangeLong,
    bool BonusAction,
    // A Strength attack (Rage, Reckless Attack, Brutal Strike).
    bool UsesStrength = false,
    // I-10: the weapon thrown (Ranged: the attack is a ranged one; a melee weapon with Thrown has both).
    bool Thrown = false,
    bool Pact = false, bool MagicAction = false, string? Hand = null);

public record SessionSpellRef(Guid Id, string Name);

public record SessionSlotData(int Level, int Total, int Used, bool Pact);

public record SessionResourceData(string Type, string Name, int Current, int Max);

public record SessionHitDiceData(string Die, int Total, int Used);

// Effect: what the spell does to its targets (null when casting only spends what it costs).
// Sources: the grants that give it, each with its own ability and free uses; with two or more a
// cast names one (CastSpellCommand.Source).
public record SessionSpellData(
    Guid Id,
    string Name,
    int Level,
    bool Ritual,
    bool Concentration,
    int? FreeUsesLeft,
    bool RitualOnly,
    string CastingTime,
    string Range,
    SpellEffectData? Effect,
    List<SpellSourceData>? Sources = null);

public record SpellSourceData(string Source, string Ability, int? FreeUsesLeft,
    Guid? ClassId = null, int? SaveDc = null, int? AttackBonus = null, string? ClassName = null);

// A spell's mechanics at its own level for the character (a cantrip grown with its level):
// Attack "melee" | "ranged"; Save: the ability; Damage / Healing in dice notation (+ the
// spellcasting modifier when AddsModifier); DamageChoices: types the caster picks from
// when DamageType is null; Projectiles: darts, rays or beams, each picking a target
// (ProjectilePerSlot more per higher slot); Upcast: added per higher slot.
public record SpellEffectData(
    string? Attack,
    string? Save,
    bool HalfOnSave,
    string? Damage,
    string? DamageType,
    List<string> DamageChoices,
    string? Healing,
    bool AddsModifier,
    int Projectiles,
    bool ProjectilePerSlot,
    string? Upcast,
    string? OnFailedSave,
    int? RangeFeet,
    bool Lasting,
    SpellAreaData? Area,
    bool AreaStays,
    // Its caster picks creatures it leaves alone (Spirit Guardians).
    bool Spares,
    // It brings the dead back (Revivify), or makes the dying Stable (Spare the Dying).
    bool Revives,
    bool Stabilizes,
    // A spell attack that may target a door or a chest.
    bool HitsObjects = false,
    // A buff whose caster picks something: "damageType" | "skill" | "ability", from these.
    string? Choose = null,
    List<string>? ChooseFrom = null,
    string? Teleport = null,
    int? TeleportRangeFeet = null,
    int GroupLimit = 0, bool RequiresFamiliarity = false, int? PortalRadiusFeet = null,
    int CompanionRangeFeet = 5, string? CollisionDamage = null,
    // It brings a creature onto the map (Find Familiar, Pact of the Chain).
    bool Summon = false, int SummonSize = 1);

// The area a spell fills: Shape "sphere" | "cylinder" | "cone" | "cube" | "line" |
// "emanation"; Size: radius, length or side in feet; Width: a line's; FromCaster: it
// starts at the caster (otherwise it's placed at a point in range).
public record SpellAreaData(string Shape, int Size, int Width, bool FromCaster);

// Session is null when the campaign has none open.
public record CampaignSessionData(SessionData? Session);

public record SessionNoticeData(Guid SessionId, Guid CampaignId, string CampaignTitle, string GmName, string Status);

// The map of a session as the user may see it (Scene is null until the GM sets one).
public record SessionSceneData(SceneData? Scene);

// Revealed: cells (row * cols + col) the players see when Fog is on.
public record SceneData(
    string Name,
    string ImageUrl,
    int Cols,
    int Rows,
    int StartCol,
    int StartRow,
    bool Fog,
    List<int> Revealed,
    List<SceneTokenData> Tokens,
    List<SceneAreaData> Areas,
    List<SceneTerrainData> Terrain,
    // Wall squares as [col, row] (nobody walks into them).
    List<int[]> Walls,
    // Doors: closed, a wall; Broken: forced open for good.
    List<SceneDoorData>? Doors = null,
    SceneVisionData? Vision = null,
    // Automatic sight: the squares (row * cols + col) the viewer's characters see now.
    List<int>? Visible = null,
    // Breakable walls (players: those the GM showed, and the broken ones).
    List<SceneWallPieceData>? BreakableWalls = null,
    // The workshop map level it came from or was saved to (only the GM gets it).
    SceneSourceData? Source = null,
    // The GM's: the scene came from the campaign's last session and hasn't been kept or changed yet.
    bool Carried = false);

public record SceneSourceData(Guid MapId, string MapName, Guid LevelId, string LevelName);

// A breakable wall square: Ac only for the GM; Hidden: the players don't know of it; Broken: a gap now.
public record SceneWallPieceData(Guid Id, int Col, int Row, int? Ac, int Hp, int MaxHp, bool Hidden, bool Broken);

// A lock: its DCs (pick, force) and key only for the GM.
public record SceneLockData(bool Locked, int? Dc, int? BreakDc, Guid? KeyItemId, string? KeyName);

// As an object: Ac (the GM's to know), Hp of MaxHp (what it takes to break).
// Side: set in that side of its square ("n", "e", "s", "w" — a thin door); Material: its look.
public record SceneDoorData(Guid Id, int Col, int Row, bool Open, bool Broken, SceneLockData? Lock, int? Ac = null, int Hp = 0, int MaxHp = 0,
    string? Side = null, string Material = "wood");

// A container (a chest, a pile): what's in it (for players once someone opened it).
public record ContainedItemData(Guid ItemId, string Name, int Quantity, Guid? InstanceId = null);

public record SceneContainerData(List<ContainedItemData>? Contents, bool Opened, bool Pile, SceneLockData? Lock, bool Broken = false, int? Ac = null, int Hp = 0, int MaxHp = 0);

// What the GM sets on a lock, and in a container.
public record LockSettingsData(bool Locked, int Dc, int? BreakDc, Guid? KeyItemId);

public record ContentRowData(Guid ItemId, int Quantity);

// Terrain the GM painted or something spilled: squares as [col, row]; Hidden: a trap (the
// GM only); FromItem: spilled (Caltrops, Ball Bearings).
// Fuel: poured oil, not lit; Gatherable: spilled Caltrops or Ball Bearings; BurnsOut: it
// burns for a few rounds.
public record SceneTerrainData(
    Guid Id, string Name, string Color, List<int[]> Cells, ZoneEffectData Effect, bool Hidden, bool FromItem, bool Fuel, bool Gatherable, bool BurnsOut,
    // "water" | "ice" | "brush" | "fire": what fire, cold and water do to it.
    string? Material = null);

// What a zone does to a creature in it: when (entering, the start or the end of its turn
// there), its save and DC, damage (dice and type; half on a save if HalfOnSave), a
// condition on a failure, Difficult Terrain, Stops (a failure ends its move), damage for
// every 5 feet moved through it. Abilities, damage types, conditions lower-case.
public record ZoneEffectData(
    bool OnEnter = false, bool OnStartTurn = false, bool OnEndTurn = false, string? Save = null, int? Dc = null, string? Damage = null,
    string? DamageType = null, bool HalfOnSave = false, string? Condition = null, bool Difficult = false, bool Stops = false,
    bool PerFiveFeet = false, bool Silence = false, int? MovementCost = null, bool? MagicalDarkness = null);

// A spell's area that stays on the map (everyone sees it): Origin is where the caster
// stood when it was cast; an emanation follows CasterTokenId.
public record SceneAreaData(
    Guid Id,
    string Name,
    string Shape,
    int Size,
    int Width,
    bool FromCaster,
    double AimCol,
    double AimRow,
    int OriginCol,
    int OriginRow,
    int OriginSize,
    string Color,
    Guid? CasterTokenId,
    ZoneEffectData? Effect, bool Silence = false, bool SolidWall = false, bool MagicalDarkness = false);

// Kind: "character" | "npc" | "item" | "marker" | "container"; OwnerUserId: the player of a character token.
// An NPC's numbers (MaxHp, Hp, Ac, Speed, InitiativeBonus) come to the GM; its Health and
// Conditions to everyone; its Sheet to the GM, and to players while SheetShown.
public record SceneTokenData(
    Guid Id,
    string Kind,
    Guid? RefId,
    string Name,
    string ImageUrl,
    int Col,
    int Row,
    int Size,
    int Quantity,
    bool Hidden,
    Guid? OwnerUserId,
    int? MaxHp,
    int? Hp,
    int? Ac,
    int? Speed,
    int? InitiativeBonus,
    string? Health,
    List<string> Conditions,
    bool SheetShown,
    TokenSheetData? Sheet,
    SceneContainerData? Container = null,
    // A character's or an NPC's side: "party", "hostile", "neutral" or a faction's name.
    string? Team = null,
    // The light it sheds: bright, then dim, in feet.
    int LightBright = 0,
    int LightDim = 0,
    // A tracked item lying here (I-03): what the GM destroys it by.
    Guid? InstanceId = null,
    // The GM's cover mark: "half" or "threeQuarters".
    string? Cover = null,
    // An NPC's sources of fear on the map (F-06), to the GM.
    List<Guid>? FrightenedOf = null, List<int>? PersonalSight = null,
    // A summoned creature's: the character who summoned it.
    Guid? SummonerCharacterId = null, bool CommandedForce = false, int MagicalSightFeet = 0,
    Guid? CarriedTokenId = null, string? CarriedName = null);

// An NPC's sheet: saving throw bonuses, damage resistances / immunities /
// vulnerabilities, condition immunities, and what lasts on it (spells, the GM's notes).
public record TokenSheetData(
    Dictionary<string, int> Saves,
    List<string> Resistances,
    List<string> Immunities,
    List<string> Vulnerabilities,
    List<string> ConditionImmunities,
    List<string> Effects,
    List<NpcAttackData> Attacks,
    // How many of its attacks one Attack action makes (Multiattack).
    int AttacksPerAction,
    // At 0 Hit Points it makes death saves (else it dies), and where they stand.
    bool DeathSaves,
    int DeathSaveSuccesses,
    int DeathSaveFailures,
    // What the caster of a spell on it picked, by the effect's name.
    Dictionary<string, string>? EffectChoices = null,
    // "Undead", "Fiend"... (Turn Undead, Divine Smite, Protection from Evil and Good).
    string? CreatureType = null);

// An NPC's attack the GM keeps on it: to hit, damage dice ("1d6+2"), type, reach or range.
public record NpcAttackData(Guid Id, string Name, int Bonus, string Damage, string DamageType, int RangeFeet);

// A roll at the table. Terms: each part of the roll (dice with their rolls and the dropped
// ones, or a flat number). Outcome: what a rule roll decided ("Success", "Heals 7").
public record DiceRollData(
    Guid Id,
    DateTime At,
    Guid UserId,
    string Username,
    Guid? CharacterId,
    string? CharacterName,
    string? Label,
    string Expression,
    int Total,
    List<DiceTermData> Terms,
    bool Secret,
    string? Outcome);

public record DiceTermData(string Text, int Sign, List<int> Rolls, List<int> Dropped, int Value);

public record DiceRollsData(List<DiceRollData> Rolls);

// The fight (Encounter is null when there's none).
public record SessionEncounterData(EncounterData? Encounter);

// Offers: the reactions on offer to this user (their character's; the NPCs' to the GM).
// Id: this fight; TurnId: the turn going on, which ending the turn names (EndTurnCommand.TurnId).
// WaitingMoverId: whose move waits on reactions to it (StopMoveCommand gives up the rest of it).
public record EncounterData(
    Guid Id, Guid TurnId, int Round, Guid? CurrentTokenId, List<CombatantData> Order, List<ReactionOfferData> Offers,
    Guid? WaitingMoverId = null, DateTime? ServerNowUtc = null);

// A reaction its trigger put on offer: Kind "opportunity" (a blow at an enemy leaving
// reach) | "spell" (SpellId, cast back at whoever hurt the reactor); Options: how it may be
// taken.
public record ReactionOfferData(
    Guid Id, Guid ReactorTokenId, string ReactorName, string Kind, Guid TriggerTokenId, Guid? SpellId, string Text, List<ReactionOptionData> Options,
    DateTime? ExpiresAtUtc = null, Guid? HeldSpellId = null);

public record ReactionOptionData(string Id, string Label);

// Health: how hurt an NPC looks. What's spent this turn: action, bonus action, reaction,
// movement (MovementLeft of Speed), attacks left in an Attack action already taken.
public record CombatantData(
    Guid TokenId,
    string Kind,
    Guid? CharacterId,
    Guid? OwnerUserId,
    string Name,
    string ImageUrl,
    int Initiative,
    string? Health,
    bool Hidden,
    bool ActionUsed,
    bool BonusActionUsed,
    bool ReactionUsed,
    int MovementLeft,
    int Speed,
    int AttacksLeft,
    bool Dodging,
    bool Disengaged,
    bool Assisted,
    bool Hiding,
    // It attacked with its main-hand weapon this turn: the off-hand attack may follow.
    bool OffHandReady,
    // Raging (Barbarian), attacking recklessly this turn, Action Surge taken this turn.
    bool Raging,
    bool Reckless,
    bool ActionSurged,
    // Steady Aim taken this turn, Unarmed Strikes left from Flurry of Blows, Sacred Weapon
    // and Innate Sorcery on for the fight.
    bool SteadyAim = false,
    int FlurryLeft = 0,
    bool SacredWeapon = false,
    bool InnateSorcery = false,
    // Ready: what it readied ("attack" | "move" | "other" | "spell") and its trigger — the GM's and its player's.
    string? ReadiedKind = null,
    string? ReadiedTrigger = null,
    // A readied move under way: the feet left of its one move (the GM's and its player's).
    int? ReadyMoveLeft = null,
    // I-06, on its own turn: what handling a weapon, an object and a shield costs now — the service's word.
    GearCostData? Gear = null,
    // Pact of the Blade: attacks left this turn with the pact weapon.
    int PactAttacksLeft = 0, Guid? ServantInteraction = null,
        List<Guid>? InitiativeAllies = null, Guid? InitiativeOfferedTo = null);

// "attack" (a handling of the Attack action under way) | "free" (the turn's free interaction) | "utilize" | "none".
public record GearCostData(string Weapon, string Object, string Shield, bool AttackCanBegin, int WeaponHandlingsLeft);

// An NPC's attack made up by the GM: Damage in dice notation ("1d6+2").
public record CustomAttackData(string Name, int Bonus, string Damage, string DamageType, int RangeFeet = 5);

// What an attack or a spell did, as the user may read it (the same goes to the log).
public record CombatResultData(List<string> Log);

// A spell's details: the SRD text and what it does at the table (Effect: for the character
// asked about — its cantrip damage; SaveDc / AttackBonus its own); Classes: whose lists have
// it; From: how the character has it (prepared as a Wizard, granted by a feat...).
public record SpellInfoData(
    Guid Id, string Name, int Level, string School, string CastingTime, string Range, string Components, string Duration,
    bool Concentration, bool Ritual, string Description, string AtHigherLevels, string Source, List<string> Classes,
    List<string> From, SpellEffectData? Effect, int? SaveDc, int? AttackBonus);

// An item's details: Kind "weapon" | "armor" | "shield" | "gear"; Damage, Range,
// Properties, Mastery for a weapon; ArmorClass, StrengthNeeded, StealthDisadvantage for
// armor; Magic: what makes it more than mundane (its capabilities among it); Throw: what throwing it does.
public record ItemInfoData(
    Guid Id, string Name, string Kind, string? Category, string Rarity, double Weight, string Value, string Description, string Source,
    string? Damage, string? Range, List<string> Properties, string? Mastery, string? ArmorClass, int? StrengthNeeded, bool StealthDisadvantage,
    List<string> Magic, string? Throw);
