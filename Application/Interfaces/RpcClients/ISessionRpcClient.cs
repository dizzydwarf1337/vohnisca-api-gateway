using Application.Commands.User.Session.SetHeroicOnFailure;
using Application.Commands.User.Session.SetManySlotsATurn;
using Application.Commands.User.Session.SetPlayersDraw;
using Application.Commands.User.Session.SetNeeds;
using Application.Commands.User.Session.SetPortions;
using Application.Commands.User.Session.GiveTurn;
using Application.Commands.User.Session.RestoreTurn;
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
using Application.Queries.User.Session.GetEffectInfo;
using Application.Queries.User.Session.GetPartySheet;
using Application.Queries.User.Session.GetSpellInfo;
using Application.Queries.User.Session.GetItemInfo;
using Application.Commands.User.Session.SetLongRest;
using Application.Commands.User.Session.EquipSessionItem;
using Application.Commands.User.Session.UnequipSessionItem;
using Application.Commands.User.Session.DropItem;
using Application.Commands.User.Session.UseItemCharges;
using Application.Commands.User.Session.ResolveLastCharge;
using Application.Commands.User.Session.PickUpItem;
using Application.Commands.User.Session.UseItem;
using Application.Commands.User.Session.ThrowItem;
using Application.Commands.User.Session.AddSceneTerrain;
using Application.Commands.User.Session.UpdateSceneTerrain;
using Application.Commands.User.Session.RemoveSceneTerrain;
using Application.Queries.User.Session.GetEncounter;
using Application.Commands.User.Session.CastSpell;
using Application.Commands.User.Session.PreviewAim;
using Application.Commands.User.Session.PreviewCast;
using Application.Commands.User.Session.UseFeature;
using Application.Commands.User.Session.UseOngoingAction;
using Application.Commands.User.Session.EndNpcConcentration;
using Application.Commands.User.Session.UseNpcAction;
using Application.Commands.User.Session.UseItemCapability;
using Application.Commands.User.Session.SetRestChoices;
using Application.Commands.User.Session.DismissEntity;
using Application.Commands.User.Session.SubmergeSceneToken;
using Application.Commands.User.Session.TouchMarker;
using Application.Commands.User.Session.UseRemedy;
using Application.Commands.User.Session.UseAid;
using Application.Commands.User.Session.AttackOdds;
using Application.Queries.User.Session.ListConditions;
using Application.Commands.User.Session.RevertForm;
using Application.Queries.User.Session.ListActionTemplates;
using Application.Queries.User.Session.ListTemplates;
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
using Application.Commands.User.Session.GiveCondition;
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
using Application.Queries.User.Session.GetDrawing;
using Application.Queries.User.Session.GetLeftLevels;
using Application.Commands.User.Session.SetScene;
using Application.Commands.User.Session.LoadMapLevel;
using Application.Commands.User.Session.ReturnToScene;
using Application.Commands.User.Session.RemoveLeftScene;
using Application.Commands.User.Session.SaveSceneToMap;
using Application.Commands.User.Session.PlaceWorkshopNpc;
using Application.Commands.User.Session.SetSceneFog;
using Application.Commands.User.Session.SetSceneFreePlacement;
using Application.Commands.User.Session.AssignNpcController;
using Application.Commands.User.Session.ResolveGmChoice;
using Application.Commands.User.Session.RevealSceneCells;
using Application.Commands.User.Session.AddSceneToken;
using Application.Commands.User.Session.UpdateSceneToken;
using Application.Commands.User.Session.DestroySceneItem;
using Application.Commands.User.Session.RemoveSceneToken;
using Application.Commands.User.Session.RemoveSceneArea;
using Application.Commands.User.Session.AddScenePicture;
using Application.Commands.User.Session.UpdateScenePicture;
using Application.Commands.User.Session.RemoveScenePicture;
using Application.Commands.User.Session.CopyScenePicture;
using Application.Commands.User.Session.AddSceneDecor;
using Application.Commands.User.Session.UpdateSceneDecor;
using Application.Commands.User.Session.RemoveSceneDecor;
using Application.Commands.User.Session.SearchDecor;
using Application.Commands.User.Session.SettleDecor;
using Application.Commands.User.Session.LightDecor;
using Application.Commands.User.Session.TakeCombatAction;
using Application.Commands.User.Session.MoveSceneToken;
using Application.Commands.User.Session.PlaceReturn;
using Application.Commands.User.Session.ApplySessionAction;
using Application.Commands.User.Session.EndSession;
using Application.Commands.User.Session.JoinSession;
using Application.Commands.User.Session.LeaveSession;
using Application.Commands.User.Session.RemoveSessionPlayer;
using Application.Commands.User.Session.PlaceHero;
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
    Task<RpcResult<SessionCharacterData>> GetPartySheet(GetPartySheetQuery request, string token);
    Task<RpcResult<List<SessionNoticeData>>> ListMySessions(ListMySessionsQuery request, string token);
    Task<RpcResult<SessionDashboardData>> GetSessionDashboard(GetSessionDashboardQuery request, string token);
    Task<RpcResult<CampaignHistoryData>> GetCampaignHistory(GetCampaignHistoryQuery request, string token);
    Task<RpcResult<SessionData>> JoinSession(JoinSessionCommand request, string token);
    Task<RpcResult<SessionData>> LeaveSession(LeaveSessionCommand request, string token);
    Task<RpcResult<SessionData>> RemoveSessionPlayer(RemoveSessionPlayerCommand request, string token);
    Task<RpcResult<SessionData>> PlaceHero(PlaceHeroCommand request, string token);
    Task<RpcResult<SessionData>> SetSessionReady(SetSessionReadyCommand request, string token);
    Task<RpcResult<SessionData>> StartSession(StartSessionCommand request, string token);
    Task<RpcResult<SessionData>> SetSessionJoinable(SetSessionJoinableCommand request, string token);
    Task<RpcResult<SessionData>> SetCarryingAffectsMovement(Application.Commands.User.Session.SetCarryingAffectsMovement.SetCarryingAffectsMovementCommand request, string token);
    Task<RpcResult<SessionData>> SetRequireSpellComponents(Application.Commands.User.Session.SetRequireSpellComponents.SetRequireSpellComponentsCommand request, string token);
    Task<RpcResult<SessionData>> SetLegendaryByGm(Application.Commands.User.Session.SetLegendaryByGm.SetLegendaryByGmCommand request, string token);
    Task<RpcResult<SessionData>> SetHeroicOnFailure(SetHeroicOnFailureCommand request, string token);
    Task<RpcResult<SessionData>> SetManySlotsATurn(SetManySlotsATurnCommand request, string token);
    Task<RpcResult<SessionData>> SetPlayersDraw(SetPlayersDrawCommand request, string token);
    Task<RpcResult<SessionData>> SetNeeds(SetNeedsCommand request, string token);
    Task<RpcResult<SessionData>> SetPortions(SetPortionsCommand request, string token);
    Task<RpcResult<SessionData>> ApplySessionAction(ApplySessionActionCommand request, string token);
    Task<RpcResult<bool>> EndSession(EndSessionCommand request, string token);
    Task<RpcResult<SessionData>> SetShortRest(SetShortRestCommand request, string token);
    Task<RpcResult<SessionData>> SetLongRest(SetLongRestCommand request, string token);
    Task<RpcResult<SessionData>> EquipSessionItem(EquipSessionItemCommand request, string token);
    Task<RpcResult<SessionData>> UnequipSessionItem(UnequipSessionItemCommand request, string token);
    Task<RpcResult<SessionData>> DropItem(DropItemCommand request, string token);
    Task<RpcResult<SessionData>> UseItemCharges(UseItemChargesCommand request, string token);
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
    Task<RpcResult<SessionSceneData>> SubmergeSceneToken(SubmergeSceneTokenCommand request, string token);
    Task<RpcResult<SessionSceneData>> SetWallPiece(SetWallPieceCommand request, string token);
    Task<RpcResult<SessionSceneData>> SetContainerContents(SetContainerContentsCommand request, string token);
    Task<RpcResult<SessionData>> UseDoor(UseDoorCommand request, string token);
    Task<RpcResult<SessionData>> OpenContainer(OpenContainerCommand request, string token);
    Task<RpcResult<SessionData>> TakeFromContainer(TakeFromContainerCommand request, string token);
    Task<RpcResult<SessionData>> PutIntoContainer(PutIntoContainerCommand request, string token);
    Task<RpcResult<CombatResultData>> SearchDecor(SearchDecorCommand request, string token);
    Task<RpcResult<CombatResultData>> SettleDecor(SettleDecorCommand request, string token);
    Task<RpcResult<SessionData>> LightDecor(LightDecorCommand request, string token);
    Task<RpcResult<CombatResultData>> UnlockLock(UnlockLockCommand request, string token);
    Task<RpcResult<CombatResultData>> UseItem(UseItemCommand request, string token);
    Task<RpcResult<CombatResultData>> ThrowItem(ThrowItemCommand request, string token);
    Task<RpcResult<SessionSceneData>> AddSceneTerrain(AddSceneTerrainCommand request, string token);
    Task<RpcResult<SessionSceneData>> UpdateSceneTerrain(UpdateSceneTerrainCommand request, string token);
    Task<RpcResult<SessionSceneData>> RemoveSceneTerrain(RemoveSceneTerrainCommand request, string token);
    Task<RpcResult<SessionData>> TakeLongRest(TakeLongRestCommand request, string token);
    Task<RpcResult<CombatResultData>> CastSpell(CastSpellCommand request, string token);
    Task<RpcResult<CombatResultData>> UseFeature(UseFeatureCommand request, string token);
    Task<RpcResult<CombatResultData>> UseOngoingAction(UseOngoingActionCommand request, string token);
    Task<RpcResult<CombatResultData>> UseNpcAction(UseNpcActionCommand request, string token);
    Task<RpcResult<CombatResultData>> EndNpcConcentration(EndNpcConcentrationCommand request, string token);
    Task<RpcResult<CombatResultData>> UseItemCapability(UseItemCapabilityCommand request, string token);
    Task<RpcResult<AimPreviewData>> PreviewAim(PreviewAimCommand request, string token);
    Task<RpcResult<CastNumbersData>> PreviewCast(PreviewCastCommand request, string token);
    Task<RpcResult<SessionData>> SetRestChoices(SetRestChoicesCommand request, string token);
    Task<RpcResult<List<CreatureTemplateData>>> ListTemplates(ListTemplatesQuery request, string token);
    Task<RpcResult<List<CreatureTemplateData>>> ListActionTemplates(ListActionTemplatesQuery request, string token);
    Task<RpcResult<SessionData>> DismissEntity(DismissEntityCommand request, string token);
    Task<RpcResult<SessionData>> TouchMarker(TouchMarkerCommand request, string token);
    Task<RpcResult<SessionData>> RevertForm(RevertFormCommand request, string token);
    Task<RpcResult<List<ConditionInfoData>>> ListConditions(ListConditionsQuery request, string token);
    Task<RpcResult<SessionData>> UseRemedy(UseRemedyCommand request, string token);
    Task<RpcResult<SessionData>> UseAid(UseAidCommand request, string token);
    Task<RpcResult<List<TargetOddsData>>> AttackOdds(AttackOddsCommand request, string token);

    Task<RpcResult<SessionSceneData>> GetScene(GetSceneQuery request, string token);
    Task<RpcResult<DrawingData>> GetDrawing(GetDrawingQuery request, string token);
    Task<RpcResult<SessionData>> GatherSpill(GatherSpillCommand request, string token);
    Task<RpcResult<SessionSceneData>> IgniteSceneTerrain(IgniteSceneTerrainCommand request, string token);
    Task<RpcResult<SessionSceneData>> SetSceneWalls(SetSceneWallsCommand request, string token);
    Task<RpcResult<EffectInfoData>> GetEffectInfo(GetEffectInfoQuery request, string token);
    Task<RpcResult<SpellInfoData>> GetSpellInfo(GetSpellInfoQuery request, string token);
    Task<RpcResult<ItemInfoData>> GetItemInfo(GetItemInfoQuery request, string token);
    Task<RpcResult<SessionSceneData>> SetScene(SetSceneCommand request, string token);
    // The workshop's maps and NPCs at the table.
    Task<RpcResult<LeftLevelsData>> ListLeftLevels(GetLeftLevelsQuery request, string token);
    Task<RpcResult<SessionSceneData>> LoadMapLevel(LoadMapLevelCommand request, string token);
    Task<RpcResult<SessionSceneData>> ReturnToScene(ReturnToSceneCommand request, string token);
    Task<RpcResult<LeftLevelsData>> RemoveLeftScene(RemoveLeftSceneCommand request, string token);
    Task<RpcResult<SessionSceneData>> SaveSceneToMap(SaveSceneToMapCommand request, string token);
    Task<RpcResult<SessionSceneData>> PlaceWorkshopNpc(PlaceWorkshopNpcCommand request, string token);
    Task<RpcResult<SessionSceneData>> SetSceneFog(SetSceneFogCommand request, string token);
    Task<RpcResult<SessionSceneData>> SetSceneFreePlacement(SetSceneFreePlacementCommand request, string token);
    // Step 12 (1b): the character the GM gives an NPC to (null: takes it back).
    Task<RpcResult<SessionSceneData>> AssignNpcController(AssignNpcControllerCommand request, string token);
    // Step 12 (1a): the GM's answer to a cast's choice (Planar Ally, Gate): a template, or none to decline.
    Task<RpcResult<SessionData>> ResolveGmChoice(ResolveGmChoiceCommand request, string token);
    Task<RpcResult<SessionSceneData>> RevealSceneCells(RevealSceneCellsCommand request, string token);
    Task<RpcResult<SessionSceneData>> AddSceneToken(AddSceneTokenCommand request, string token);
    Task<RpcResult<SessionSceneData>> UpdateSceneToken(UpdateSceneTokenCommand request, string token);
    Task<RpcResult<SessionSceneData>> RemoveSceneToken(RemoveSceneTokenCommand request, string token);
    Task<RpcResult<SessionSceneData>> DestroySceneItem(DestroySceneItemCommand request, string token);
    Task<RpcResult<SessionSceneData>> RemoveSceneArea(RemoveSceneAreaCommand request, string token);
    Task<RpcResult<SessionSceneData>> AddScenePicture(AddScenePictureCommand request, string token);
    Task<RpcResult<SessionSceneData>> UpdateScenePicture(UpdateScenePictureCommand request, string token);
    Task<RpcResult<SessionSceneData>> CopyScenePicture(CopyScenePictureCommand request, string token);
    Task<RpcResult<SessionSceneData>> RemoveScenePicture(RemoveScenePictureCommand request, string token);
    Task<RpcResult<SessionSceneData>> AddSceneDecor(AddSceneDecorCommand request, string token);
    Task<RpcResult<SessionSceneData>> UpdateSceneDecor(UpdateSceneDecorCommand request, string token);
    Task<RpcResult<SessionSceneData>> RemoveSceneDecor(RemoveSceneDecorCommand request, string token);
    Task<RpcResult<CombatResultData>> TakeCombatAction(TakeCombatActionCommand request, string token);
    Task<RpcResult<SessionSceneData>> MoveSceneToken(MoveSceneTokenCommand request, string token);
    Task<RpcResult<SessionSceneData>> PlaceReturn(PlaceReturnCommand request, string token);

    Task<RpcResult<DiceRollsData>> GetDiceRolls(GetDiceRollsQuery request, string token);
    Task<RpcResult<DiceRollData>> RollDice(RollDiceCommand request, string token);
    Task<RpcResult<DiceRollData>> RollCheck(RollCheckCommand request, string token);

    Task<RpcResult<SessionEncounterData>> GetEncounter(GetEncounterQuery request, string token);
    Task<RpcResult<SessionEncounterData>> StartCombat(StartCombatCommand request, string token);
    Task<RpcResult<SessionEncounterData>> JoinCombat(JoinCombatCommand request, string token);
    Task<RpcResult<SessionEncounterData>> RemoveCombatant(RemoveCombatantCommand request, string token);
    Task<RpcResult<SessionEncounterData>> SetInitiative(SetInitiativeCommand request, string token);
    Task<RpcResult<SessionEncounterData>> EndTurn(EndTurnCommand request, string token);
    Task<RpcResult<SessionEncounterData>> GiveTurn(GiveTurnCommand request, string token);
    Task<RpcResult<SessionEncounterData>> RestoreTurn(RestoreTurnCommand request, string token);
    Task<RpcResult<bool>> EndCombat(EndCombatCommand request, string token);
    Task<RpcResult<SessionEncounterData>> SetSpent(SetSpentCommand request, string token);
    Task<RpcResult<SessionEncounterData>> Dash(DashCommand request, string token);
    Task<RpcResult<CombatResultData>> GiveCondition(GiveConditionCommand request, string token);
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
    // Legendary actions at any time of the fight (the GM's setting; null: a session service without it).
    bool? LegendaryByGm = null,
    // Heroic Inspiration only on failed rolls; several spell slots a turn (the GM's settings).
    bool HeroicOnFailure = false,
    bool ManySlotsATurn = false,
    // Hunger and thirst (the GM's setting; null: a session service without it).
    NeedsRuleData? Needs = null,
    // F-12: a command waits on a Heroic Inspiration decision.
    SessionHeldData? Held = null,
    // Stage 09.4: what the viewer may do here — the GM everything, a helping co-master the table keys of their set.
    SessionViewerData? Viewer = null,
    // Step 12 (1a): casts' choices waiting on the GM (the GM's all, a player's own, without the offer).
    List<GmChoiceData>? GmChoices = null,
    // Players may draw on the table (the GM's setting).
    bool PlayersDraw = false);

// Offer: the bestiary's templates the spell allows, to the GM only; Request: what the caster asked for (Gate's name).
public record GmChoiceData(Guid Id, Guid CharacterId, Guid SpellId, string SpellName, string? Request = null,
    string? CharacterName = null, List<GmChoiceOfferData>? Offer = null,
    string? SpellCatalogKey = null);
// Cr: the template's challenge rating (0.125 for 1/8).
public record GmChoiceOfferData(Guid TemplateId, string Name, double Cr, string? CatalogKey = null);

// Watches: the scene, the fight, the dice and the log are given to them; false: whoever hasn't joined with a character.
public record SessionViewerData(bool Gm, List<string> Table, bool Watches = true);

// F-12: the roll a held command waits on — to its player and the GM as rolled (no DC, AC or outcome); to anyone else
// Waiting alone. Step: which roll of the command (a decision names it); CanReroll: the viewer is its player; Reserved: the
// characters whose inspiration a reroll earlier in the command has reserved (the GM's all, a player's own).
public record SessionHeldData(
    bool Waiting, Guid? Id = null, int? Step = null, Guid? CharacterId = null, string? CharacterName = null, string? Purpose = null,
    string? Expression = null, int? Total = null, List<DiceTermData>? Terms = null, bool CanReroll = false, List<Guid>? Reserved = null,
    // What a feature offers on the whole roll instead (its name and price): taken with Reroll and no die.
    // About: what is happening at the table as it is offered.
    string? Offer = null, string? About = null,
    MessageData? PurposeMessage = null, MessageData? OfferMessage = null, MessageData? AboutMessage = null);

// I-12: what a character carries (SRD 5.2.1): Weight, Capacity and DragLimit in pounds; State "within" | "overCarry" | "overDrag".
public record LoadData(double Weight, double Capacity, double DragLimit, string State);

// ItemId: the inventory row (an instance) or a bond's instance; Attune false: ending the bond.
public record RestFocusData(Guid ItemId, bool Attune);

// FeatureId: whether the creature is willing to have that feature used on it, not Influence; Request is then its name.
public record InfluenceAttemptData(Guid Id, Guid ActorTokenId, Guid? CharacterId, Guid TargetTokenId, string Skill, string Request,
    Guid? FeatureId = null, string? FeatureCatalogKey = null);

// Kind: "spell" | "condition" | "wake"; EndsAt: in game seconds.
public record SessionClockData(double Seconds, DateTime? At, double Scale, List<SessionTimerData> Timers);
public record SessionTimerData(Guid Id, string Kind, string Name, double EndsAt, Guid? TokenId, Guid? CharacterId, string? Condition,
    Guid? SpellId = null, Guid? CasterId = null, string? SpellName = null,
    string? SpellCatalogKey = null);

public record VisionGroupData(Guid Id, string Name, List<Guid> CharacterIds);
public record VisionGroupInputData(string Name, List<Guid> CharacterIds);

// The scene's sight: automatic or by hand, its light ("bright" | "dim" | "dark"), how far
// anyone sees (null: the whole map), whether it lies in sunlight.
public record SceneVisionData(bool Auto, string Light, int? RangeFeet, bool Sunlight = false);

// Character: the whole sheet in play (the user's own, or every one for the GM); Member:
// what the table sees of it.
// FearOf (F-06): the tokens its character is Frightened of that the viewer may see — to its player and the GM.
// SpareInspiration (F-12): it holds a Heroic Inspiration to give away — to its player and the GM.
// PlacedByGm: the GM put it on the table and plays it; its player is not there.
public record SessionPlayerData(Guid UserId, string Username, bool Ready, SessionCharacterData? Character, SessionMemberData? Member, List<Guid>? FearOf = null, bool SpareInspiration = false,
    HeroNeedsData? Needs = null, bool PlacedByGm = false);

// While the GM has hunger and thirst on — to its player and the GM. Eaten, Drunk: percent of the day's need; Provisions: days of
// food carried; Held: levels of Exhaustion that stay until it eats and drinks enough; Free: it needs neither.
public record HeroNeedsData(int Eaten, int Drunk, int Fasted, int Provisions, int Pints, int PintsMost, int Held, string Food, string Water, bool Free);

public record NeedsRuleData(bool On, bool FoodAround, bool WaterAround);

// Stage 7: what lasts on a creature — Choice: the caster's pick (Resistance: "fire"); SecondsLeft: null, it has no end.
// NotesCatalogKey: the entry Notes are of, to ask their translation by (the effect's name may be another's).
// Typed, not passed through raw: the service writes its records in PascalCase.
public record EffectRowData(string Name, string? Choice, int? SecondsLeft, List<string>? Notes = null, string? CatalogKey = null, string? NotesCatalogKey = null, Guid? SourceId = null);

public record EffectInfoData(Guid Id, string Name, string Description, string? CatalogKey = null);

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
    List<EffectRowData> Effects,
    // F-12: the table sees who holds Heroic Inspiration — whom a spare one may go to.
    bool HasInspiration = false,
    int? PassivePerception = null,
    // To whoever sees its token; the source hidden as on the token.
    List<CompelledData>? Compelled = null,
    string? ConcentrationCatalogKey = null, List<CharacterClassData>? ClassRows = null);

// Kind "combat": what an attack or a spell did (Text may run over several lines).
public record SessionLogData(DateTime At, Guid UserId, Guid? CharacterId, string Text, string? Kind, MessageData? Event = null);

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
    int DiceRolled, int Fights, List<SessionLogData> Log,
    bool GmNameKnown = true);

public record SessionSummaryPlayerData(Guid UserId, string Username, Guid CharacterId, string? CharacterName, bool NameKnown = true);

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
    List<EffectRowData> Effects,
    List<SessionSlotData> SpellSlots,
    List<SessionResourceData> Resources,
    List<SessionHitDiceData> HitDice,
    List<SessionSpellData> Spells,
    List<AttackOptionData> Attacks,
    int? SpellAttackBonus,
    List<InventoryRowData> Inventory,
    // Only during a long rest: the spells each class may prepare.
    List<PrepClassData>? Preparation,
    // Its class features' actions at the table: "cunningDash", "pactBlade".
    List<string> ClassActions,
    // near-hit-damage: the effects whose extra damage on a hit asks the attack for one of their types (AttackCommand.Element).
    List<HitElementsData>? HitElements = null,
    List<BondRowData>? Bonds = null,
    LoadData? Load = null,
    // F-07: the concentration saves it owes, first to roll first; Waiting: the damage of that one's hit isn't all in.
    List<ConcentrationRowData>? ConcentrationChecks = null,
    // F-12: Heroic Inspiration.
    bool HasInspiration = false,
    // Pact of the Blade: the weapons it may make its pact weapon (null: not a Pact of the Blade warlock).
    List<string>? PactBladeChoices = null, PactBladeData? PactBlade = null,
    int? PassivePerception = null,
    // Its features' automation the table can't run yet ("<feature>: not automated — <why>").
    List<string>? AutomationProblems = null,
    // Its features with an activation the table runs (UseFeature).
    List<UsableFeatureData>? UsableFeatures = null,
    List<CompelledData>? Compelled = null,
    // 5e: only during a rest of their kind, to the owner and the GM (SetRestChoices); null otherwise.
    List<RestChoiceData>? RestChoices = null,
    // The spells this rest lets it change for another (Memorize Spell, a Wizard's cantrip); sent with SetRestChoices.
    List<SpellSwapData>? SpellSwaps = null,
    CreatureFormData? Form = null,
    // Stage 7: what its conditions forbid now, and the actions that end one; null from a server before stage 7.
    ActionLimitsData? Limits = null, List<RemedyData>? Remedies = null,
    // Contract 15, step 11: what its features let it change in a cast (Metamagic, Sculpt Spells); null from a server before it.
    List<CastModifierData>? CastModifiers = null,
    // Step 11: what its lasting effects let it do while they last (Hunter's Mark: move the mark) — UseOngoingAction.
    List<OngoingActionData>? OngoingActions = null,
    // Step 12 (2): its speeds by mode ("walk", "fly", "swim", "climb", "burrow") as its effects change them; whether it hovers.
    Dictionary<string, int>? Speeds = null, bool Hovers = false,
    List<CharacterClassData>? ClassRows = null, List<CatalogNameRef>? PactBladeRows = null,
    MessageData? ArmorClassSourceMessage = null, List<MessageData?>? AutomationProblemsMessage = null,
    List<CrowdedPlaceData>? CrowdedPlaces = null,
    TokenDefensesData? Defenses = null,
    // What it is always able to: its languages, senses (feet), breath under water and the features that work by themselves.
    SessionTraitsData? Traits = null,
    // What it adds to each check, by the name it is rolled by ("skill:Stealth", "save:Wisdom", "tool:ThievesTools").
    Dictionary<string, int>? CheckModifiers = null,
    // The skills and tools it is proficient in: what it may help another's check with.
    List<string>? Proficiencies = null);

public record SessionTraitsData(List<string> Languages, Dictionary<string, int> Senses, bool BreathesWater, List<SessionTraitData> Features);

public record SessionTraitData(Guid Id, string Name, string Description, string? CatalogKey = null);

// CastId and ActionId: what UseOngoingAction takes; Effect: the effect's name; RangeFeet: how far its one creature may be,
// or its area's point. Step 12 (Q4): Area — what it fills when aimed (UseOngoingAction AimCol/AimRow); Pick — "creature",
// "point", "self"... as an aim's. MovesFeet: how far it moves the casting's zone first (Moonbeam: 60), aimed at the new
// point; NearZone: its creatures are within this many feet of that point (Spiritual Weapon: 5), not of the caster.
// Carries: MovesFeet moves the creature picked, to a point picked after it (Telekinesis), not a zone.
public record OngoingActionData(Guid CastId, Guid ActionId, string Effect, string Label, string Cost, int? RangeFeet,
    SpellAreaData? Area = null, string? Pick = null, int? MovesFeet = null, int? NearZone = null, bool Carries = false,
    // retransform: the keys of its spell's choices (SpellId's effect.choices) its use asks anew, sent as its decisions.
    Guid? SpellId = null, List<Guid>? ReAsks = null,
    string? EffectCatalogKey = null,
    MessageData? LabelMessage = null);

// Cost: what one use spends (null: free); Stacks: it may go with another on the same cast (Empowered, Seeking).
public record CastModifierData(Guid Id, string Label, CastModifierCostData? Cost, bool Stacks, bool Spares = false, string? CatalogKey = null);
public record CastModifierCostData(string Resource, int Amount);

// What an effect makes the creature do toward or away from its source (flee, approach); no source the viewer can't see.
public record CompelledData(string Behaviour, Guid? SourceTokenId, string? SourceName, string? SourceCatalogKey = null, int? SourceNameNumber = null);

// 5e: a choice a feature lets its character change while resting. Current is in effect; Pending, picked in
// this rest, takes its place when the rest ends uninterrupted.
// known-forms (Wild Shape): a choice of many kept answers — Known (catalog entities), the picks of this rest in PendingMany
// (an EntityId added, or one Replaces another on a long rest) and Most of them; Current and Pending are then null.
public record RestChoiceData(Guid SourceId, string SourceName, CastChoiceData Choice, RestDecisionData? Current,
    RestDecisionData? Pending, List<Guid>? Known = null, List<RestDecisionData>? PendingMany = null, int? Most = null,
    string? SourceCatalogKey = null);

// One of Now let go for one of Offered: Pending, picked in this rest (EntityId for Replaces), is taken as the rest ends.
// Pool: two swaps of one can't name the same spell or weapon on one rest.
public record SpellSwapData(Guid SourceId, Guid Key, string Label, List<SwappedSpellData> Now, List<SwappedSpellData> Offered,
    RestDecisionData? Pending = null, bool SameLevel = false, bool OfWeapons = false, string? Pool = null);
public record SwappedSpellData(Guid Id, string Name, int Level, string? CatalogKey = null);

// Exactly one of the two: OptionId for an Option choice, Value for the others; known-forms: EntityId, and Replaces.
public record RestDecisionData(Guid? OptionId = null, int? Value = null, Guid? EntityId = null, Guid? Replaces = null);

// Stage 6: another shape it wears; the server puts the form's numbers in the usual fields.
// RevertCost "free" | "bonusAction" | "action" | null (it can't revert itself). Whether it can cast: Limits.Cast.
public record CreatureFormData(string Name, string SourceName, string? RevertCost, string? CatalogKey = null, string? SourceCatalogKey = null);

// Stage 6: what a spell or a feature puts on the map. Kind "creature" | "object" | "light" | "illusion" |
// "mount" | "familiar"; SizeCells: the side of its square; Replaces "none" | "casterForm" | "targetForm".
public record EntitySpecData(string Kind, int Count, int SizeCells, string Replaces);

// Stage 6: a token something made. Control "obeys" | "independent" | "dodgeUnlessCommanded"; the costs
// "free" | "bonusAction" | "action" | null (it can't be done); Turn "shared" | "own"; the feet null: its own
// speed, no leash.
public record SceneEntityData(string Kind, string SourceName, string Control, string? CommandCost, string Turn,
    string? DismissCost, int? CommandMoveFeet, int? LeashFeet, bool CanCommandNow, bool Interactions,
    // 1.17: how far its owner's command reaches (null: anywhere).
    int? CommandRangeFeet = null,
    // What an attack of it costs its owner, one of these ("attackReplacement" | "bonusAction"); null: it doesn't attack for it.
    List<string>? AttackCosts = null,
    string? SourceCatalogKey = null);

// A stat block a Template choice may take (ListTemplates), filtered by the server.
public record CreatureTemplateData(Guid Id, string Name, string CreatureType, string Size, double Challenge,
    bool Fly, bool Swim,
    string? CatalogKey = null);

public record CharacterClassData(string Name, string? CatalogKey, int Level);

public record PactBladeData(string Name, bool Conjured, string? CatalogKey = null);

// A feature the character uses at the table. Cost: "action" | "bonusAction" | "magic" | "free";
// Left: uses of its scarcest resource (null: it costs none); Pick: "self" | "creature"...;
// Range in feet (0 itself, null any); Choices: what it asks, as a spell's.
// Manual (stage 9, clarification 13): what is left for the GM to play; a non-empty list is confirmed before it is spent.
public record UsableFeatureData(Guid Id, string Name, string Cost, List<ResourceKeyData> Resources, int? Left, AimData Aim,
    CastChoiceData[] Choices, EntitySpecData? Entity = null, List<string>? Manual = null,
    // known-forms (Wild Shape): how many forms it may still learn on a rest; null when none.
    int? FormsLacking = null,
    // Declared with an attack (AttackCommand.Strikes), never used by itself.
    bool WithAttack = false,
    // Only as a Short Rest ends.
    bool AfterShortRest = false,
    // It heals and harms nobody: an area of it spares the foes at first.
    bool Heals = false,
    string? CatalogKey = null);

public record DeclaredStrikeData(Guid FeatureId, List<CastDecisionData>? Decisions = null);

// Whom the area would take: none the asker can't see.
public record AimPreviewData(List<Guid> AffectedTokenIds);

// Contract 15: a cast's numbers with its CastModifiers; null where the spell has none (Self, instantaneous, no count of targets).
public record CastNumbersData(int? RangeFeet, double? DurationSeconds, int? Targets);

// 5c: a resource's key — SourceId the feature's Id when Type is "featureUses", else null.
public record ResourceKeyData(string Type, Guid? SourceId);

// Whom a use picks, before the click (the server checks): Pick "creature" | "self" | "point"...;
// Count null: whoever its area covers; Range in feet (0 itself, null any); Relation "ally" |
// "enemy" | "self" | "other" | null (anyone); Area: what it fills.
public record AimData(string Pick, int? Count, int? Range, string? Relation, SpellAreaData? Area, int? CountPerSlotLevel = null,
    // It brings the dead back: only then are they its targets.
    bool OfDead = false);

public record ConcentrationRowData(int Dc, bool Waiting);

// What a character carries. Kind: "weapon" | "armor" | "shield" | "gear"; Slot: where it's
// worn ("mainHand", "offHand", "armor", "shield", "accessory"; null in the pack).
// ItemId: what actions name the row by — a tracked item's instance (I-03), else the catalog item.
public record InventoryRowData(
    Guid ItemId, string Name, string Kind, int Quantity, string? Slot, bool Light, bool TwoHanded, bool Wearable,
    Guid? InstanceId = null, Guid? CatalogItemId = null, bool Attuned = false,
    // I-04: false when the item requires attunement the character lacks — its magic doesn't work.
    bool Unresolved = false, bool EffectsActive = true,
    // Every slot the row is in: a pair of one stack (two daggers) in both hands.
    List<string>? Slots = null,
    // I-08: its charges (null: it has none).
    ChargesData? Charges = null,
    // F-02: a Spellcasting Focus for the focus slot — "held" | "worn"; null: not one.
    string? Focus = null,
    // Stage 9 (clarification 19): its activated capabilities as usable features; the light it sheds lit (clarification 16;
    // Light is the weapon property); ThrowRangeFeet: how far ThrowItem takes it (a thrown weapon's long range, else 20).
    List<ItemFeatureData>? Features = null, LightSourceData? LightSource = null, int? ThrowRangeFeet = null,
    string? CatalogKey = null, bool Unidentified = false, bool TakenOff = false, string? ImagePath = null);

// Stage 9: a capability of an item, a usable feature with Attunement "none" | "required" | "attuned"; Why: the server's
// reason it can't be used now. Charges are a resource { type: "charges", sourceId: the instance }.
// Spell: the spell it stores, the row the character's spells carry (aimed as a cast of it); SpellLevel: the level it is
// cast at (null without a spell).
public record ItemFeatureData(Guid Id, string Name, string Cost, List<ResourceKeyData> Resources, int? Left, AimData Aim,
    CastChoiceData[] Choices, string Attunement, bool CanUseNow, string? Why, EntitySpecData? Entity = null,
    List<string>? Manual = null, SessionSpellData? Spell = null, ItemSpellLevelData? SpellLevel = null,
    string? CatalogKey = null,
    MessageData? WhyMessage = null);
// Base + PerCharge × the number the decision keyed Charges takes (Charges null: Base); the server keeps it within the
// spell's level and 9.
public record ItemSpellLevelData(int Base, int PerCharge, Guid? Charges);
public record LightSourceData(int BrightFeet, int DimFeet);

// I-03: a bond, also to an item no longer carried (a Short Rest ends it); Pending: a claim waiting for
// another creature's bond to end.
public record BondRowData(Guid InstanceId, string Name, bool InInventory, bool Cursed, bool Pending, string? CatalogKey = null);
public record HitElementsData(string Label, List<string> Types, string? CatalogKey = null);

// Rule: "all" (change any), "one" (replace one this rest), "levelUp" (changes on a level up).
public record PrepClassData(Guid ClassId, string ClassName, string Rule, int Max, int Prepared, List<PrepSpellData> Spells, string? ClassCatalogKey = null);

public record PrepSpellData(Guid Id, string Name, int Level, string School, bool Prepared, bool Concentration, bool Ritual, string? CatalogKey = null);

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
    // A Strength attack.
    bool UsesStrength = false,
    // I-10: the weapon thrown (Ranged: the attack is a ranged one; a melee weapon with Thrown has both).
    bool Thrown = false,
    bool Pact = false, bool MagicAction = false, string? Hand = null,
    // Tactical Master: the mastery properties it may use in place of the weapon's own (Mastery): "Push" | "Sap" | "Slow".
    string? Mastery = null, List<string>? Masteries = null,
    string? CatalogKey = null, QualifiedNameData? Qualified = null,
    // The rest of the damage's formula, with the signs ("+3d4+2").
    string? MoreDice = null,
    // Feet farther its owner reaches with it on its own turn.
    int ReachOnTurn = 0);

public record SessionSpellRef(Guid Id, string Name, string? CatalogKey = null);

public record SessionSlotData(int Level, int Total, int Used, bool Pact);

// 5c: Label ready to show; Pool — spent in any part; Recovers' Amount null and no Dice — all of it. Stage 9: an item's
// charges are a row of Type "charges", SourceId its instance. ByHand: its owner spends it when they like; off, only what brings it on does.
public record SessionResourceData(string Type, Guid? SourceId, string Label, int Current, int Max, bool Pool,
    List<ResourceRecoveryData> Recovers,
    string? CatalogKey = null, bool ByHand = false);

// Stage 9: Dice — what it regains, rolled ("1d6+1" at dawn).
public record ResourceRecoveryData(string On, int? Amount, string? Dice = null);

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
    List<SpellSourceData>? Sources = null,
    // The ways it is cast: Cost "action" | "bonusAction" | "reaction" | "minute" | "hour";
    // Triggered: only through the table's offer on its event.
    List<SpellWayData>? Activations = null,
    // Contract 15: the character's CastModifiers that fit this spell, by Id (the server decides).
    List<Guid>? CastModifiers = null,
    string? CatalogKey = null,
    string? ImagePath = null);

public record SpellWayData(string Cost, bool Triggered);

// Label: what to show for the source (its class, or the feature that grants it). AtWill: cast without a slot, as often as it likes; NoSlot: never with one.
public record SpellSourceData(string Source, string Ability, int? FreeUsesLeft,
    Guid? ClassId = null, int? SaveDc = null, int? AttackBonus = null, string? ClassName = null, string? Label = null, bool AtWill = false, bool NoSlot = false,
    string? ClassCatalogKey = null, string? LabelCatalogKey = null, QualifiedNameData? LabelQualified = null);

// A spell's mechanics at its own level for the character (a cantrip grown with its level):
// Attack "melee" | "ranged"; Save: the ability; Damage / Healing in dice notation (+ the
// spellcasting modifier when AddsModifier); DamageChoices: types the caster picks from
// when DamageType is null; Projectiles: darts, rays or beams, each picking a target
// (ProjectilePerSlot more per higher slot); Upcast: added per higher slot.
public record CastPointData(double Col, double Row);
// Text: what the caster asks of a choice the GM makes (CastChoiceData.AsksText).
public record CastDecisionData(Guid Key, Guid? TargetId = null, Guid? OptionId = null, int? Value = null,
    Guid? EntityId = null, CastPointData? Point = null, string? Text = null);
// Aim: the option's own targeting; null: the use's.
// Instruction: the rule text a GM plays when the option carries no automation of its own.
// Cost: the ActionCost this option takes instead of the use's; Blocked: why its user can't pick it now.
public record ChoiceOptionData(Guid Id, string Label, AimData? Aim = null, string? Instruction = null, int? Cost = null, string? Blocked = null,
    // Offered only when cast from a slot of this level or higher.
    int? MinSlot = null,
    // The spell picking it casts (Greater Divine Intervention: Wish).
    Guid? CastsSpell = null,
    MessageData? LabelMessage = null, MessageData? BlockedMessage = null);
public record ChoiceValueData(int Value, string Label);
public record CastChoiceData(Guid Key, int Kind, int When, bool PerTarget, bool Required, int? Min, int? Max,
    ChoiceOptionData[] Options, ChoiceValueData[] Values, int? Budget, int? CapPerTarget, string? Label = null,
    // Kind 10 (Template): the list is open, asked for with ListTemplates; false — Options is the list.
    bool Templates = false,
    // AsksText: the caster sends only CastDecisionData.Text (Planar Ally: the creature asked for).
    bool AsksText = false,
    // The GM makes it: the caster isn't asked, unless AsksText.
    bool Gm = false,
    // Asked only when one of these options of another choice is picked.
    Guid[]? OfOptions = null,
    // Kind 9 (SpellRef): any spell of the catalog up to this level, cast in the same request (Wish).
    int? AnySpellMax = null,
    // Of these classes' lists only (their ids); NoReactionSpell: none cast as a Reaction (Divine Intervention).
    Guid[]? SpellLists = null, bool NoReactionSpell = false,
    MessageData? LabelMessage = null,
    // A side of the wall the cast raises: how many feet beside it burn (0: only where who stands in its way is pushed).
    int? Side = null,
    // Its points are the centres of the area's other copies (Meteor Swarm): placed as the area itself is.
    bool AreaCopies = false);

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
    int? TargetLimit = null, int ExtraTargetsPerSlot = 0, CastChoiceData[]? Choices = null,
    AimData? Aim = null, EntitySpecData? Entity = null,
    // Its record dispels: aimed at a creature, the weapon in a hand or a magical area (the choice).
    bool Dispels = false,
    // Its reaction is declared by hand (Feather Fall's fall), out of turn too: no offer comes for it.
    bool Declared = false,
    // Feet its area grows by for each slot level above the spell's (Fog Cloud: 20), to draw the template.
    int AreaFeetPerSlot = 0,
    // It heals or gives Temporary Hit Points; the damage types its record fixes ("fire").
    bool Heals = false, List<string>? DamageTypes = null);

// The area a spell fills: Shape "sphere" | "cylinder" | "cone" | "cube" | "line" |
// "emanation" | "wall"; Size: radius, length or side in feet; Width: a line's; FromCaster: it
// starts at the caster (otherwise it's placed at a point in range); Origin "caster" | "point" |
// "target" | "entity"; Selection "all" | "chosen" | "exceptCaster" | "exceptChosen": who in it is affected.
public record SpellAreaData(string Shape, int Size, int Width, string Origin = "point", string Selection = "all",
    int? Height = null, bool SolidWall = false,
    // zone-on-object (Darkness, Daylight): aimed at an object on the ground instead of a point; OnHeld: or at one it holds.
    bool OnObject = false, bool OnHeld = false);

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
    bool Carried = false,
    // The GM's: tokens placed and moved by the GM anywhere (always false to the players).
    bool FreePlacement = false,
    // Pictures the GM laid on the table, the later over the earlier.
    List<ScenePictureData>? Pictures = null,
    // The campaign's scene without a map it was made from (only who may change the scene gets it).
    Guid? CardId = null,
    // Its own id, of a scene made at the table (only who may change the scene gets it).
    Guid? OwnId = null,
    // What decks it out: columns, torches, trees...
    List<SceneDecorData>? Decor = null,
    // A player's, in a scene that isn't lit by itself: the squares their characters make out with no light there, as in Dim Light and
    // without colours (Darkvision, Blindsight), and as by day (Truesight, Devil's Sight).
    List<int>? SeenFaintly = null,
    List<int>? SeenClearly = null);

// Its place and size in squares, as decimals (it may lie beyond the map's edge); Hidden: the players don't get it.
// Rotation: in degrees, clockwise about its middle; Locked: the GM's hand goes past it.
public record ScenePictureData(Guid Id, string ImageUrl, double X, double Y, double Width, double Height, bool Hidden, double Rotation = 0, bool Locked = false);

// Look: what it is, and by it whether it bars the way, covers and sheds light; Size: its longer side in squares; Col, Row: the first
// square it takes, turned by Rotation (degrees, clockwise); Lit: it sheds light now; Hidden: the players don't get it.
// Text: the GM's own words of it (null: the look's); Contents: what lies in it, for players once someone searched it and while they see it.
// Tried: the characters whose search failed. Only the GM gets Check, and Settled: it was passed.
public record SceneDecorData(Guid Id, string Look, int Col, int Row, int Size, int Rotation, bool Lit, bool Hidden,
    string? Text = null, bool Searched = false, List<ContainedItemData>? Contents = null, DecorCheckData? Check = null, bool Settled = false, List<Guid>? Tried = null);

// What searching a decoration takes ("skill:Investigation", "ability:Strength", "tool:ThievesTools", as a check is rolled), and what comes of it.
public record DecorCheckData(string Check, int Dc, DecorOutcomeData? Success = null, DecorOutcomeData? Failure = null);

// Text: told to the table, Secret: to whoever rolled and the GM. Shows: what is hidden on the map and is seen from then on; Opens: doors;
// Light: the decoration itself lights or goes out (null: as it is).
public record DecorOutcomeData(string? Text = null, bool Secret = false, DecorHarmData? Harm = null, List<Guid>? Shows = null, List<Guid>? Opens = null, bool? Light = null);

// As a zone's (ZoneEffectData). WithinFeet: 5, 10, 15 or 20, everyone so near to it; null: whoever rolled.
public record DecorHarmData(
    string? Save = null, int? Dc = null, string? Damage = null, string? DamageType = null, bool HalfOnSave = false, string? Condition = null, int? WithinFeet = null);

// What is drawn on the table. Points: x, y, x, y... in squares, as decimals; Hidden: the players don't get it.
public record DrawingData(List<StrokeData> Strokes);
public record StrokeData(Guid Id, Guid UserId, string Color, double Width, List<double> Points, bool Hidden);

public record SceneSourceData(Guid MapId, string MapName, Guid LevelId, string LevelName);

// A breakable wall square: Ac only for the GM; Hidden: the players don't know of it; Broken: a gap now.
public record SceneWallPieceData(Guid Id, int Col, int Row, int? Ac, int Hp, int MaxHp, bool Hidden, bool Broken, int? Threshold = null);

// A lock: its DCs (pick, force) and key only for the GM.
public record SceneLockData(bool Locked, int? Dc, int? BreakDc, Guid? KeyItemId, string? KeyName, string? KeyCatalogKey = null);

// As an object: Ac (the GM's to know), Hp of MaxHp (what it takes to break).
// Side: set in that side of its square ("n", "e", "s", "w" — a thin door); Material: its look.
public record SceneDoorData(Guid Id, int Col, int Row, bool Open, bool Broken, SceneLockData? Lock, int? Ac = null, int Hp = 0, int MaxHp = 0,
    string? Side = null, string Material = "wood",
    // "double" | "portcullis" (barred, seen through) | "secret"; Hidden: a secret door only the GM knows of.
    string? Kind = null, bool Hidden = false, int? Threshold = null);

// A container (a chest, a pile): what's in it (for players once someone opened it).
// Guarded: in a decoration, found only by its check; till then the GM alone gets it.
public record ContainedItemData(Guid ItemId, string Name, int Quantity, Guid? InstanceId = null, string? CatalogKey = null, bool Guarded = false);

public record SceneContainerData(List<ContainedItemData>? Contents, bool Opened, bool Pile, SceneLockData? Lock, bool Broken = false, int? Ac = null, int Hp = 0, int MaxHp = 0,
    // "chest" | "barrel" | "crate" | "sack" | "urn" | "coffin" | "wardrobe" | "safe" (null: a chest). Rotation: in degrees, clockwise.
    string? Look = null, int? Threshold = null, int Rotation = 0);

// Contents: for the players once someone searched the body.
public record TokenLootData(List<ContainedItemData>? Contents, bool Searched);

// What the GM sets on a lock, and in a container (or on an NPC).
public record LockSettingsData(bool Locked, int Dc, int? BreakDc, Guid? KeyItemId);

public record ContentRowData(Guid ItemId, int Quantity, bool Guarded = false);

// Terrain the GM painted or something spilled: squares as [col, row]; Hidden: a trap (the
// GM only); FromItem: spilled (Caltrops, Ball Bearings).
// Fuel: poured oil, not lit; Gatherable: spilled Caltrops or Ball Bearings; BurnsOut: it
// burns for a few rounds.
public record SceneTerrainData(
    Guid Id, string Name, string Color, List<int[]> Cells, ZoneEffectData Effect, bool Hidden, bool FromItem, bool Fuel, bool Gatherable, bool BurnsOut,
    // "water" | "ice" | "brush" | "fire" | "lava" | "swamp" | "rubble": what fire, cold and water do to it.
    string? Material = null,
    // Water that runs (a river).
    bool Running = false,
    string? CatalogKey = null,
    // Water one swims in, and may go under (SubmergeSceneToken).
    bool Deep = false);

// What a zone does to a creature in it: when (entering, the start or the end of its turn
// there), its save and DC, damage (dice and type; half on a save if HalfOnSave), a
// condition on a failure, Difficult Terrain, Stops (a failure ends its move), damage for
// every 5 feet moved through it. Abilities, damage types, conditions lower-case.
public record ZoneEffectData(
    bool OnEnter = false, bool OnStartTurn = false, bool OnEndTurn = false, string? Save = null, int? Dc = null, string? Damage = null,
    string? DamageType = null, bool HalfOnSave = false, string? Condition = null, bool Difficult = false, bool Stops = false,
    bool PerFiveFeet = false, bool Silence = false, int? MovementCost = null, bool? MagicalDarkness = null,
    // A zone that is an object (Wall of Ice, Prismatic Wall): its AC and its layers, destroyed in order.
    ZoneObjectData? Object = null,
    // "ice" | "web": what it is made of, for whom that doesn't hinder.
    string? Material = null,
    // "hand" | "weapon" | "flame" | "lights" | "eye" | "hound" | "guardian": a thing conjured, drawn as one.
    string? Figure = null,
    // The water within it is gone while it lasts (Part Water).
    bool PartsWater = false);

public record ZoneObjectData(int Ac, List<ZoneLayerData> Layers);
public record ZoneLayerData(string Name);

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
    ZoneEffectData? Effect, bool Silence = false, bool SolidWall = false, bool MagicalDarkness = false, bool Dispellable = false,
    // 1.17: a fog or a cloud (Fog Cloud, Stinking Cloud), foliage or dim haze.
    bool HeavilyObscured = false, bool LightlyObscured = false,
    // zone-holes (Plant Growth): the squares [col, row] inside it it leaves out.
    List<int[]>? Excluded = null,
    // zone-object: its standing sections, each a target; the layers already destroyed.
    List<ZoneSectionData>? Sections = null, int LayersGone = 0, Guid? CastId = null,
    string? CatalogKey = null);

public record ZoneSectionData(Guid Id, int Col, int Row, int Hp, int MaxHp);

public record SpellStoreData(Guid Id, string Name, int Most, int Space, string? CatalogKey = null, int? NameNumber = null);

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
    Guid? SummonerCharacterId = null, int MagicalSightFeet = 0,
    Guid? CarriedTokenId = null, string? CarriedName = null, string? RevealInvisible = null,
    List<CompelledData>? Compelled = null, SceneEntityData? Entity = null, CreatureFormData? Form = null,
    // Stage 7: what another creature can do for this one; whether it is drawn unseen; how it moves (null: a service before it).
    List<AidData>? Aid = null, bool? Invisible = null, TokenMovementData? Movement = null,
    // Stage 8: its legendary actions this round (null: it has none).
    LegendaryData? Legendary = null,
    // Legendary Resistance: left today, a day's.
    LegendaryData? LegendaryResistance = null,
    // FreePlacement: the GM's, as the scene's for this one alone; Corpse: dead, it takes up no space (anyone may stand on it).
    bool FreePlacement = false, bool Corpse = false,
    // Step 12: who commands it (the summoner, or whom the GM gave it to) — what the client reads for rights; whether it is in
    // the air (moved in Fly).
    Guid? ControllerCharacterId = null, bool Airborne = false,
    // Step 12 (SetPlane): "material", "ethereal", "elsewhere" — off the Material Plane only its owner and the GM get it;
    // back from there, where its owner may still put it (PlaceReturn).
    string? Plane = null, PlaneReturnOfferData? ReturnOffer = null,
    // Feet it is held above the ground (Levitate, Reverse Gravity).
    int AloftFeet = 0,
    // bead-touch (Delayed Blast Fireball): a marker a creature may touch (POST .../tokens/{id}/touch); ThrowFeet: how far it is
    // thrown on a success, null when it isn't.
    bool Touchable = false, int? ThrowFeet = null, TokenDefensesData? Defenses = null,
    // The creature from whose space it may cast now (CastInputCommand.FromLinked: Gaze of Two Minds).
    Guid? CastsFrom = null,
    // The creature it rides, whose space it takes up; Reined: it carries a rider on whose turn it moves.
    Guid? Riding = null, int? Space = null, bool Reined = false,
    // What of its a spell can be cast into by whoever touches it (CastSpellCommand.StoreIn).
    List<SpellStoreData>? Stores = null,
    // The GM's alone: what the statblock leaves to them once (Draconic Origin); Value null: not picked yet.
    List<TokenChoiceData>? Choices = null,
    string? CatalogKey = null, int? NameNumber = null, string? CarriedCatalogKey = null, int? CarriedNameNumber = null,
    // Under deep water; AirSeconds: how long its breath lasts yet (null: it needs none, or it isn't the viewer's).
    bool Submerged = false, int? AirSeconds = null,
    // The GM's alone: the campaign card an NPC was placed from, to mark its defeat on.
    Guid? CardId = null,
    // What an NPC has on it: the GM's always, everyone's of its dead body.
    TokenLootData? Loot = null,
    // An NPC's levels of Exhaustion.
    int Exhaustion = 0);

public record TokenChoiceData(Guid Key, string Label, List<TokenChoiceAnswerData> Answers, int? Value = null);
public record TokenChoiceAnswerData(int Value, string Name);

public record PlaneReturnOfferData(int Col, int Row, int Feet);

// An NPC's sheet: saving throw bonuses, damage resistances / immunities /
// vulnerabilities, condition immunities, and what lasts on it (spells, the GM's notes).
public record TokenSheetData(
    Dictionary<string, int> Saves,
    List<string> Resistances,
    List<string> Immunities,
    List<string> Vulnerabilities,
    List<string> ConditionImmunities,
    List<EffectRowData> Effects,
    List<NpcAttackData> Attacks,
    // How many of its attacks one Attack action makes (Multiattack).
    int AttacksPerAction,
    // At 0 Hit Points it makes death saves (else it dies), and where they stand.
    bool DeathSaves,
    int DeathSaveSuccesses,
    int DeathSaveFailures,
    // "Undead", "Fiend"... (Turn Undead, Divine Smite, Protection from Evil and Good).
    string? CreatureType = null,
    // Stage 7: why it can't do each kind of thing, and what it can do about its own state.
    ActionLimitsData? Limits = null, List<RemedyData>? Remedies = null,
    // Stage 8: its stat block's actions, and its Multiattack as steps (null: a service before it).
    List<NpcActionData>? Actions = null, MultiattackData? Multiattack = null,
    // 1.17: its speeds besides walking by mode, its actions' numbers that aren't an attack's by the action's key.
    Dictionary<string, int>? Speeds = null, Dictionary<string, ActionNumbersData>? ActionNumbers = null,
    // The spell it concentrates on (null: none).
    string? Concentration = null,
    string? ConcentrationCatalogKey = null);

// 1.17: Amount as dice ("2d8+3"), DamageType by name.
public record ActionNumbersData(string Name, int? SaveDc = null, string? Amount = null, string? DamageType = null, string? CatalogKey = null);

// Stage 8: an action of a stat block. Kind: "action" | "bonusAction" | "reaction" | "legendary" | "lair"; Why: the
// server's reason it can't be used now.
public record NpcActionData(Guid Id, string Name, string Description, string Kind, string Cost, AimData Aim,
    CastChoiceData[] Choices, NpcActionAttackData? Attack, NpcRechargeData? Recharge, NpcUsesData? Uses,
    int? LegendaryCost, bool CanUseNow, string? Why, List<string> Manual, NpcSpellData? Spell = null,
    bool GmPlays = false, bool Moves = false, SpellEffectData? Effect = null, Guid? Steers = null,
    string? CatalogKey = null,
    MessageData? DescriptionMessage = null, MessageData? WhyMessage = null, List<MessageData?>? ManualMessage = null);
// The spell an action casts, with its stat block's numbers; Problem: why the GM plays it (null: the table casts it).
public record NpcSpellData(Guid SpellId, int Level, int Dc, int Attack, bool Concentration, string? Problem,
    SpellEffectData? Effect = null,
    string? CatalogKey = null,
    MessageData? ProblemMessage = null);
// Extra: its damage of other types ("1d8+3" piercing plus "2d8" poison). ReachFeet: a melee attack's; RangeFeet and
// RangeLongFeet: a ranged one's (one range alone: both the same); a "melee or ranged" one has all three.
public record NpcActionAttackData(int Bonus, string Damage, string DamageType, int? ReachFeet, int? RangeFeet,
    List<NpcDamagePartViewData>? Extra = null, int? RangeLongFeet = null, Guid? Id = null);
public record NpcDamagePartData(string Dice, string Type);
// When: under what circumstances it is dealt (null: always); Replaces: then in place of the attack's Damage, not on top of it.
public record NpcDamagePartViewData(string Dice, string Type, string? When = null, bool Replaces = false, MessageData? WhenMessage = null);
// "Recharge 5–6": From 5; Ready when the last roll recharged it.
public record NpcRechargeData(int From, bool Ready);
// Per: "day" | "shortRest" | "longRest".
public record NpcUsesData(int Left, int Max, string Per);
// Uses: of them left this round; InLair: the GM's word that it fights in its lair (its uses there).
public record LegendaryData(int Uses, int Max, bool InLair);
// Options: Choose of these alternatives (Steps then empty), or any combination of them; Left: the steps still to make
// while it goes (null: not begun); ChoosesLeft: how many options (attacks, AnyCombination) are still to choose (null: not
// begun).
public record MultiattackData(string Label, List<MultiattackStepData> Steps, int Choose,
    List<List<MultiattackStepData>> Options, bool AnyCombination, List<MultiattackStepData>? Left = null, int? ChoosesLeft = null);
// One of the two: an action of its stat block, or a spell it casts (by the spell's key).
public record MultiattackStepData(Guid? ActionId, Guid? SpellKey, int Count, string? Name = null, string? CatalogKey = null);

// An NPC's attack the GM keeps on it: to hit, damage dice ("1d6+2"), type, reach and range as NpcActionAttackData's.
// Instead: the damage types it may deal in place of its own (AttackCommand.Element).
public record NpcAttackData(Guid Id, string Name, int Bonus, string Damage, string DamageType, int? ReachFeet, int? RangeFeet,
    int? RangeLongFeet, List<string>? Instead = null,
    string? CatalogKey = null);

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
    string? Outcome,
    MessageData? LabelMessage = null, MessageData? OutcomeMessage = null);

public record DiceTermData(string Text, int Sign, List<int> Rolls, List<int> Dropped, int Value);

public record DiceRollsData(List<DiceRollData> Rolls);

// The fight (Encounter is null when there's none).
public record SessionEncounterData(EncounterData? Encounter);

// Offers: the reactions on offer to this user (their character's; the NPCs' to the GM).
// Id: this fight; TurnId: the turn going on, which ending the turn names (EndTurnCommand.TurnId).
// WaitingMoverId: whose move waits on reactions to it (StopMoveCommand gives up the rest of it).
public record EncounterData(
    Guid Id, Guid TurnId, int Round, Guid? CurrentTokenId, List<CombatantData> Order, List<ReactionOfferData> Offers,
    Guid? WaitingMoverId = null, DateTime? ServerNowUtc = null, bool AwaitingReaction = false,
    // Thief's Reflexes: the current one takes the second of its two turns.
    bool SecondTurn = false);

// A reaction its trigger put on offer: Kind "opportunity" (a blow at an enemy leaving
// reach) | "spell" (SpellId, cast back at whoever hurt the reactor) | "feature" (FeatureId; Cost "reaction" |
// "free", Resources spent on yes, Choices it asks); Options: how it may be taken.
public record ReactionOfferData(
    Guid Id, Guid ReactorTokenId, string ReactorName, string Kind, Guid TriggerTokenId, Guid? SpellId, string Text, List<ReactionOptionData> Options,
    DateTime? ExpiresAtUtc = null, Guid? HeldSpellId = null,
    Guid? FeatureId = null, string? FeatureName = null, string? Cost = null, List<ResourceKeyData>? Resources = null,
    CastChoiceData[]? Choices = null,
    // Stage 7: what is offered; Moment "beforeHit" | "afterHit" | "onDamage" | "onCast" | "onMove" | "afterRoll" | "other".
    string? Label = null, string? Moment = null,
    // Stage 8: an NPC's reaction from its stat block (Kind "feature"), in place of FeatureId.
    Guid? ActionId = null,
    // What it spends comes back if the roll still fails (Tactical Mind).
    bool Refunds = false,
    string? ReactorCatalogKey = null, int? ReactorNameNumber = null, string? FeatureCatalogKey = null,
    MessageData? TextMessage = null, MessageData? LabelMessage = null);

// Stage 7: Asks — taking it asks the decisions of what it uses first; Aim — it is aimed or placed first.
public record ReactionOptionData(string Id, string Label, bool? Asks = null, AimData? Aim = null, MessageData? LabelMessage = null);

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
    // Action Surge taken this turn.
    bool ActionSurged,
    // Unarmed Strikes left from Flurry of Blows.
    int FlurryLeft = 0,
    // Ready: what it readied ("attack" | "move" | "other" | "spell") and its trigger — the GM's and its player's.
    string? ReadiedKind = null,
    string? ReadiedTrigger = null,
    // A readied move under way: the feet left of its one move (the GM's and its player's).
    int? ReadyMoveLeft = null,
    // The action that gave that move; null: it was readied.
    string? ReadyMoveName = null,
    // I-06, on its own turn: what handling a weapon, an object and a shield costs now — the service's word.
    GearCostData? Gear = null,
    // Pact of the Blade: attacks left this turn with the pact weapon.
    int PactAttacksLeft = 0, Guid? ServantInteraction = null,
        List<Guid>? InitiativeAllies = null, Guid? InitiativeOfferedTo = null, bool HasteAvailable = false,
    // Thief's Reflexes, in the first round: the initiative of its second turn.
    int? SecondTurnAt = null,
    string? CatalogKey = null, int? NameNumber = null, string? ReadyMoveCatalogKey = null,
    // This turn: the main hand struck in the Attack action; the extra attack of the Light property is made.
    bool MainHandAttacked = false, bool LightAttackMade = false,
    // Its melee attacks knock out instead of bringing to 0 Hit Points.
    bool Spares = false);

// "attack" (a handling of the Attack action under way) | "free" (the turn's free interaction) | "utilize" | "none".
public record GearCostData(string Weapon, string Object, string Shield, bool AttackCanBegin, int WeaponHandlingsLeft);

// An NPC's attack made up by the GM: Damage in dice notation ("1d6+2").
public record CustomAttackData(string Name, int Bonus, string Damage, string DamageType, int? RangeFeet = null,
    List<NpcDamagePartData>? Extra = null, int? ReachFeet = null, int? RangeLongFeet = null);

// What an attack or a spell did, as the user may read it (the same goes to the log).
public record CombatResultData(List<string> Log, List<MessageData>? LogEvents = null);

// A spell's details: the SRD text and what it does at the table (Effect: for the character
// asked about — its cantrip damage; SaveDc / AttackBonus its own); Classes: whose lists have
// it; From: how the character has it (prepared as a Wizard, granted by a feat...).
public record SpellInfoData(
    Guid Id, string Name, int Level, string School, string CastingTime, string Range, string Components, string Duration,
    bool Concentration, bool Ritual, string Description, string AtHigherLevels, string Source, List<string> Classes,
    List<string> From, SpellEffectData? Effect, int? SaveDc, int? AttackBonus,
    string? CatalogKey = null,
    MessageData? ComponentsMessage = null, List<MessageData>? FromMessage = null, List<CatalogNameRef>? ClassRefs = null, string? ImagePath = null);

// An item's details: Kind "weapon" | "armor" | "shield" | "gear"; Damage, Range,
// Properties, Mastery for a weapon; ArmorClass, StrengthNeeded, StealthDisadvantage for
// armor; Magic: what makes it more than mundane (its capabilities among it); Throw: what throwing it does.
public record ItemInfoData(
    Guid Id, string Name, string Kind, string? Category, string Rarity, double Weight, string Value, string Description, string Source,
    string? Damage, string? Range, List<string> Properties, string? Mastery, string? ArmorClass, int? StrengthNeeded, bool StealthDisadvantage,
    List<string> Magic, string? Throw,
    // Stage 7: the mastery's name and rule text, as the server words them.
    string? MasteryLabel = null, string? MasteryDescription = null,
    // The rule text of each weapon property that has one.
    List<WeaponPropertyData>? PropertyTexts = null,
    string? CatalogKey = null,
    MessageData? ThrowMessage = null, MessageData? CategoryMessage = null, MessageData? ValueMessage = null,
    MessageData? DamageMessage = null, MessageData? RangeMessage = null, MessageData? ArmorClassMessage = null, List<MessageData>? MagicMessage = null, bool Unidentified = false, string? ImagePath = null);

public record WeaponPropertyData(string Label, string Description);

// Stage 7 (11-stages-7-9-contract): the conditions catalog; Icon a key of the frontend's closed set (null: the common one).
// Id: what GiveCondition names; Condition null and OwnerId set: a GM's own.
public record ConditionInfoData(Guid Id, string? Condition, string Label, string Description, string? Icon, bool NeedsSource, Guid? OwnerId = null);

// Why it can't act, take a bonus action, react, move or cast now (null: it can).
public record ActionLimitsData(string? Act, string? BonusAct, string? React, string? Move, string? Cast,
    MessageData? ActMessage = null, MessageData? BonusActMessage = null, MessageData? ReactMessage = null, MessageData? MoveMessage = null, MessageData? CastMessage = null);

// Cost "action" | "bonusAction" | "movement" | "free"; Why: why not now (null: it can).
public record RemedyData(string Id, string Label, string Cost, string? Why, MessageData? LabelMessage = null, MessageData? WhyMessage = null);

public record AidData(string Id, string Label, string Cost, int ReachFeet, string? Why, Guid? By = null, MessageData? LabelMessage = null);

// Closed, Slow: applied in a fight, to whoever moves it — the tokens whose spaces it can't enter, and those whose spaces are Difficult Terrain to it.
// Shares: whose space it may stop in; Passage: how its own body goes (null: as any does).
public record TokenMovementData(bool IgnoresDifficultTerrain, List<Guid>? Closed = null, List<Guid>? Slow = null, List<Guid>? Shares = null, TokenPassageData? Passage = null,
    // Water costs it no foot more (a Swim Speed, walking on water).
    bool Swims = false);
public record TokenPassageData(bool Narrow, bool Objects, bool Climbs, bool Rock, int RockCost, bool OnIce, bool InWebs, bool Straight = false);

// An NPC's defenses a feature of the viewer's tells (Hunter's Lore), while its sheet isn't shown.
public record TokenDefensesData(List<string> Resistances, List<string> Immunities, List<string> Vulnerabilities, List<string> ConditionImmunities);

// Mode "normal" | "advantage" | "disadvantage", both ways cancelled; Cover "none" | "half" | "threeQuarters" | "total".
// Why: why it can't be attacked at all (Reasons then empty).
public record TargetOddsData(Guid TargetTokenId, string Mode, List<string> Reasons, string Cover, string? Why = null,
    List<MessageData?>? ReasonsMessage = null, MessageData? WhyMessage = null);

public record OddsCustomData(int Bonus, string Damage, string DamageType, int? RangeFeet = null, int? ReachFeet = null,
    int? RangeLongFeet = null);
