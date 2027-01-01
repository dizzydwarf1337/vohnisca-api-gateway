using Application.Queries.User.Character.GetLevelUpPreview;
using Application.Commands.User.Character.AddClassToCharacter;
using Application.Commands.User.Character.AddFeatureToCharacter;
using Application.Commands.User.Character.AddItemToCharacter;
using Application.Commands.User.Character.ApplyAbilityScoreImprovement;
using Application.Commands.User.Character.AttuneItem;
using Application.Commands.User.Character.DestroyItem;
using Application.Commands.User.Character.ExpendCharges;
using Application.Commands.User.Character.ResolveItemStack;
using Application.Commands.User.Character.ChangeCharacterSubRace;
using Application.Commands.User.Character.ChooseSubclass;
using Application.Commands.User.Character.CreateCharacter;
using Application.Commands.User.Character.DeleteCharacter;
using Application.Commands.User.Character.EquipItem;
using Application.Commands.User.Character.LearnSpell;
using Application.Commands.User.Character.LevelUpCharacter;
using Application.Commands.User.Character.PrepareSpell;
using Application.Commands.User.Character.RemoveItemFromCharacter;
using Application.Commands.User.Character.ReleaseCharacterSession;
using Application.Commands.User.Character.RestCharacter;
using Application.Commands.User.Character.AddCharacterMoney;
using Application.Commands.User.Character.SpendCharacterMoney;
using Application.Commands.User.Character.RevokeCharacterShare;
using Application.Commands.User.Character.SetCharacterAbilityScores;
using Application.Commands.User.Character.ShareCharacter;
using Application.Commands.User.Character.UndoLevel;
using Application.Commands.User.Character.UnequipItem;
using Application.Commands.User.Character.UnlearnSpell;
using Application.Commands.User.Character.UnprepareSpell;
using Application.Commands.User.Character.UpdateCharacter;
using Application.Core.Responses;

using Application.Queries.User.Character.GetCreationOptions;
using Application.Queries.User.Character.GetLevelUpOptions;
using Application.Queries.User.Workshop.NpcSheetDraft;

namespace Application.Interfaces.RpcClients;

// Talks to the (.NET / JSON-RPC) character service. Methods are addressed by name on
// the service's root route, mirroring how IUserRpcClient talks to the user service.
public interface ICharacterRpcClient
{
    // Characters
    Task<RpcResult<CreateCharacterData>> CreateCharacter(CreateCharacterCommand request, string token);
    Task<RpcResult<List<CharacterDraftRow>>> ListCharacterDrafts(string token);
    Task<RpcResult<bool>> SaveCharacterDraft(Guid draftId, string data, string token);
    Task<RpcResult<bool>> DeleteCharacterDraft(Guid draftId, string token);
    Task<RpcResult<bool>> DeleteCharacter(DeleteCharacterCommand request, string token);
    Task<RpcResult<bool>> UpdateCharacter(UpdateCharacterCommand request, string token);
    Task<RpcResult<CharacterCampaignMembership>> RequestCharacterCampaignMembership(Guid characterId, Guid campaignId,
        Guid operationId, int expectedEpoch, string token);
    Task<RpcResult<bool>> RestCharacter(RestCharacterCommand request, Guid operationId, string token);
    // published: the version the community has, whoever asks; null: the hero itself to whoever may see it.
    Task<RpcResult<CharacterSheetData>> GetCharacterById(Guid id, string token, bool? published = null);
    Task<RpcResult<CharacterProgressionData>> GetCharacterProgression(Guid id, string token);
    Task<RpcResult<PaginationResponse<CharacterListRow>>> ListCharacters(int page, int pageSize, string? search, string token);
    Task<RpcResult<List<SharedCharacterRow>>> GetSharedCharactersList(string token);
    Task<RpcResult<List<CharacterShareRow>>> GetCharacterShares(Guid characterId, string token);
    Task<RpcResult<List<CreationChoiceRow>>> GetCreationOptions(GetCreationOptionsQuery request, string token);
    Task<RpcResult<LevelUpPreviewData>> GetLevelUpPreview(GetLevelUpPreviewQuery request, string token);
    Task<RpcResult<List<CreationChoiceRow>>> GetLevelUpOptions(GetLevelUpOptionsQuery request, string token);
    Task<RpcResult<List<CreationChoiceRow>>> GetNpcSheetLevelOptions(GetNpcSheetLevelOptionsQuery request, List<Guid> madeOf, string token);
    Task<RpcResult<NpcSheetData>> GetNpcSheet(System.Text.Json.JsonElement draft, List<Guid> madeOf, string token);

    // What the hero adds to a d20 when they haggle; the caller's own hero only.
    Task<RpcResult<CheckBonusData>> GetHaggleBonus(Guid characterId, string token);
    // The same for a check of any skill or ability, in the words of a chapter's check (a dialogue's reply, a check rolled from a text).
    Task<RpcResult<CheckBonusData>> GetCheckBonus(Guid characterId, string check, string token);
    Task<RpcResult<Application.Commands.User.Campaign.Item.TransferToHero.HeroTransferData>> TransferToHero(Application.Commands.User.Campaign.Item.TransferToHero.TransferToHeroCommand request, string token);

    // Progression
    Task<RpcResult<bool>> AddClassToCharacter(AddClassToCharacterCommand request, string token);
    Task<RpcResult<bool>> ChooseSubclass(ChooseSubclassCommand request, string token);
    Task<RpcResult<bool>> LevelUpCharacter(LevelUpCharacterCommand request, string token);
    Task<RpcResult<bool>> UndoLevel(UndoLevelCommand request, string token);
    Task<RpcResult<bool>> ApplyAbilityScoreImprovement(ApplyAbilityScoreImprovementCommand request, string token);
    Task<RpcResult<bool>> AddFeatureToCharacter(AddFeatureToCharacterCommand request, string token);
    Task<RpcResult<bool>> ChangeCharacterSubRace(ChangeCharacterSubRaceCommand request, string token);
    Task<RpcResult<bool>> SetCharacterAbilityScores(SetCharacterAbilityScoresCommand request, string token);

    // Inventory
    Task<RpcResult<bool>> AddItemToCharacter(AddItemToCharacterCommand request, string token);
    Task<RpcResult<bool>> RemoveItemFromCharacter(RemoveItemFromCharacterCommand request, string token);
    Task<RpcResult<bool>> ReleaseCharacterSession(ReleaseCharacterSessionCommand request, string token);
    Task<RpcResult<bool>> AddCharacterMoney(AddCharacterMoneyCommand request, string token);
    Task<RpcResult<bool>> SpendCharacterMoney(SpendCharacterMoneyCommand request, string token);
    Task<RpcResult<bool>> EquipItem(EquipItemCommand request, string token);
    Task<RpcResult<bool>> UnequipItem(UnequipItemCommand request, string token);
    Task<RpcResult<bool>> AttuneItem(AttuneItemCommand request, string token);
    Task<RpcResult<bool>> DestroyItem(DestroyItemCommand request, string token);
    Task<RpcResult<bool>> ExpendCharges(ExpendChargesCommand request, string token);
    Task<RpcResult<bool>> ResolveItemStack(ResolveItemStackCommand request, string token);

    // Spells
    Task<RpcResult<bool>> LearnSpell(LearnSpellCommand request, string token);
    Task<RpcResult<bool>> UnlearnSpell(UnlearnSpellCommand request, string token);
    Task<RpcResult<bool>> PrepareSpell(PrepareSpellCommand request, string token);
    Task<RpcResult<bool>> UnprepareSpell(UnprepareSpellCommand request, string token);
    Task<RpcResult<List<RestSwapRow>>> GetRestSwaps(Guid characterId, bool longRest, Guid? verifiedMasterCampaignId, string token);
    Task<RpcResult<List<LearnableSpellClassRow>>> GetLearnableSpells(Guid characterId, string token);

    // The community: rows and votes as the service says them.
    Task<RpcResult<System.Text.Json.JsonElement>> Community(string method, Dictionary<string, object> parameters, string token);

    // Sharing
    Task<RpcResult<bool>> ShareCharacter(ShareCharacterCommand request, string token);
    Task<RpcResult<bool>> RevokeCharacterShare(RevokeCharacterShareCommand request, string token);

    // Spell and item details (how a character has a spell); the rest of the catalog is the
    // workshop service's (IWorkshopRpcClient).
    Task<RpcResult<CatalogSpellInfo>> GetSpellInfo(Guid spellId, Guid? characterId, string token);
    Task<RpcResult<CatalogItemInfo>> GetItemInfo(Guid itemId, Guid? characterId, string token);
    Task<RpcResult<InstanceChargesData>> GetInstanceCharges(Guid instanceId, Guid itemId, string token);
}

// Wraps the character service's RpcResponse<T> envelope ({ IsSuccess, Data, Error, StatusCode }).
public record RpcDataResponse<T>(T Data, bool IsSuccess = true, string? Error = null, int StatusCode = 200)
    : DefaultRpcResponse(IsSuccess, Error, StatusCode);

// ---- Shared catalog DTOs ----
// CatalogKey ("spell.fireball"), beside a name here and in the other services' records: the catalog entry whose name it is,
// to look its translation up by (GetCatalogNames). Null: the name isn't the catalog's, or its source isn't the reader's to know.
public record CatalogNameRef(string Name, string? CatalogKey = null);
// What a service says in a string, as data: beside "X" stands "XMessage" (beside a line of the log, Event) — a code the client has a
// phrase for, the phrase's args and the same English text. Null: the service has no words of its own there. Args are the service's
// ({ name, catalogKey }, { term }, messages, lists): handed on as they are, and who may see them is decided there too.
public record MessageData(string? Code, string Text, System.Text.Json.JsonElement? Args);
// A name made of others, "Magic Initiate (Cleric)": what it starts with, and what stands in the parentheses.
public record QualifiedNameData(string Name, string? CatalogKey, List<CatalogNameRef> Of);
public record EquipmentItemRef(Guid ItemId, string Name, string? CatalogKey, int Quantity, bool ToChoose = false);
public record OwnerRef(Guid Id, string UserName, string ProfilePicturePath);
public record WorkshopMapLevelSaved(Guid MapId, string MapName, Guid LevelId, string LevelName);
public record CatalogFeatureRef(Guid Id, string Name, string Description, string? CatalogKey = null);
public record CatalogItemDto(Guid Id, string Name, string Description, double Weight, int ValueInCopper, string Rarity, string? ImagePath, string? CatalogKey = null);

// ---- Characters ----
public record CreateCharacterData(Guid Id);
public record CharacterDraftRow(Guid Id, string Data);

public record CharRaceRef(Guid Id, string Name, string? CatalogKey = null);
public record CharBackgroundRef(Guid Id, string Name, string? CatalogKey = null);

public record CharacterListRow(Guid Id, string Name, CharRaceRef Race, CharBackgroundRef Background, int TotalLevel, string AvatarUrl = "");

public record SharedCharacterRow(
    Guid CharacterId,
    string CharacterName,
    int TotalLevel,
    string Access,
    Guid OwnerId,
    string OwnerUserName,
    string OwnerProfilePicturePath);

public record CharacterShareRow(Guid UserId, string UserName, string ProfilePicturePath, string Access);

// ---- Character sheet ----
public record SheetSubClassRef(Guid Id, string Name, string? CatalogKey = null);
// Contract 15, step 10: a weapon proficiency — a category, one weapon by its catalog key (the item's Id), or a category
// with properties, any of them (Martial weapons with Finesse or Light); the client builds its label.
public record WeaponProficiencyData(string? Category, WeaponRefData? Weapon, List<string>? Properties);
public record WeaponRefData(string Key, string Name, string? CatalogKey = null);

public record SheetClassRow(Guid ClassId, string Name, string IconUrl, int Level, SheetSubClassRef? SubClass, string? CatalogKey = null);
public record SheetHitDiceRow(string DiceType, int Total, int Used);
public record SheetSkillRow(string Skill, string Proficiency, int Modifier);
public record SheetAbilityRow(
    string Ability,
    int Value,
    int BaseValue,
    int Modifier,
    bool SavingThrowProficient,
    int SavingThrowModifier,
    SheetSkillRow[] Skills);
public record SheetFeatureRow(Guid Id, string Name, string Type, string Source = "", string Description = "",
    string? CatalogKey = null, string? SourceCatalogKey = null, int? SourceLevel = null, QualifiedNameData? Qualified = null,
    // The feature that gave this feat (the class's Fighting Style).
    Guid? GivenBy = null);

// A class feature's uses or numbers (Rage 3 / 3 each long rest; the Martial Arts die).
public record SheetResourceRow(string Type, string Name, int Current, int Max, string Recharge, string? Die, string? Back = null,
    MessageData? BackMessage = null, Guid? SourceId = null, string? CatalogKey = null);
public record SheetSpellRow(Guid Id, string Name, int Level, string School, string? ImagePath, string? CatalogKey = null);
public record SheetSpellcastingRow(
    Guid ClassId,
    string ClassName,
    string Type,
    bool IsPreparedCaster,
    string Kind,
    string Ability,
    int SaveDC,
    int AttackBonus,
    int KnownCantrips,
    int MaxPreparedSpells,
    int MaxKnownSpells,
    Dictionary<int, int> TotalSlots,
    SheetSpellRow[] KnownSpells,
    SheetSpellRow[] PreparedSpells,
    SheetSpellRow[] AlwaysPreparedSpells,
    string? ClassCatalogKey = null);
public record SheetSpellGrantRow(
    SheetSpellRow Spell,
    string Source,
    int MinCharacterLevel,
    bool Available,
    string Ability,
    string Uses,
    int SaveDC,
    int AttackBonus,
    string? SourceCatalogKey = null, QualifiedNameData? SourceQualified = null,
    MessageData? UsesMessage = null);
public record SheetMoneyRow(int Copper, int Silver, int Electrum, int Gold, int Platinum);
public record CheckBonusData(int Bonus, bool Proficient = false);

public record SheetItemRow(
    Guid ItemId,
    string Name,
    string Description,
    double Weight,
    int ValueInCopper,
    string Rarity,
    string? ImagePath,
    int Quantity,
    bool IsEquipped,
    bool IsAttuned,
    // A tracked item's own instance (I-03); Unresolved: a stack from before instances, made into them first.
    Guid? InstanceId = null,
    bool Unresolved = false,
    bool RequiresAttunement = false,
    bool Cursed = false,
    // I-04: false when the item requires attunement the character lacks — its magic doesn't work.
    bool EffectsActive = true,
    // I-08: its charges (null: it has none).
    ChargesData? Charges = null,
    string? ItemType = null,
    string? CatalogKey = null,
    // What it is isn't known yet; TakenOff: it left its slot, being another kind of thing now.
    bool Unidentified = false, bool TakenOff = false,
    // What it is to whoever puts it on ("weapon", "armor", "shield", "gear"), where it is worn now and what it asks of the hands;
    // Focus: "held" or "worn" when it is a spellcasting focus.
    string? Kind = null, List<string>? Slots = null, bool Light = false, bool TwoHanded = false, bool Wearable = false, string? Focus = null);
// More worn on a part of the body ("neck", "ring") than it usually takes: a warning.
public record CrowdedPlaceData(string Place, int Worn, int Usual);
// I-08: an instance's charges and its item's rule. Inert: its magic is gone; Uses: what they're spent on and what that
// costs ("magic" | "bonus" | "reaction" | "free"); Limitations: what the server doesn't do, in the SRD's words.
// Awaiting: a last charge whose outcome waits for the GM's decision (what is to be decided).
public record ChargesData(int Current, int Max, bool Inert, string RechargeOn, string? RechargeDice, List<ChargeUseData> Uses, List<string> Limitations,
    string? Awaiting = null,
    MessageData? AwaitingMessage = null);
public record ChargeUseData(string Name, int Charges, int? MaxCharges, string Activation);
// I-08: an item's charge rule as the workshop keeps it. Face 0 of LastCharge with LastChargeDie 0: always.
public record ItemChargesData(int Max, string? MaxDice, string RechargeOn, string? RechargeDice, int LastChargeDie,
    List<LastChargeOutcomeData> LastCharge, List<ChargeUseData> Uses, List<string> Limitations);
// I-08: one instance's charges as the registry has them (the card shows its rule from refData).
public record InstanceChargesData(int Current, int Max, bool Inert, string? Awaiting, MessageData? AwaitingMessage = null);
public record LastChargeOutcomeData(int Face, string Effect, string? Dice, string? Note);
public record SheetItemSpellRow(SheetSpellRow Spell, Guid ItemId, string ItemName, string? ItemCatalogKey = null);
public record SheetPendingAsiRow(Guid ClassId, string ClassName, int Level, string? ClassCatalogKey = null);

public record CharacterSheetData(
    Guid Id,
    string Name,
    CharRaceRef Race,
    CharRaceRef? SubRace,
    CharBackgroundRef Background,
    string Alignment,
    string Size,
    int Age,
    string AvatarUrl,
    int TotalLevel,
    int ProficiencyBonus,
    SheetClassRow[] Classes,
    SheetHitDiceRow[] HitDice,
    SheetAbilityRow[] Abilities,
    List<string> Languages,
    List<string> ToolProficiencies,
    List<WeaponProficiencyData> WeaponProficiencies,
    List<string> ArmorProficiencies,
    Dictionary<string, int> Senses,
    int MaxHitPoints,
    int CurrentHitPoints,
    int ArmorClass,
    string ArmorClassSource,
    int Speed,
    int Initiative,
    int PassivePerception,
    SheetFeatureRow[] Features,
    SheetSpellcastingRow[] Spellcasting,
    SheetMoneyRow Money,
    SheetItemRow[] Items,
    SheetItemSpellRow[] ItemSpells,
    SheetPendingAsiRow[] PendingAbilityScoreImprovements,
    SheetSpellGrantRow[] SpellGrants,
    List<string> WeaponMasteries,
    int AttacksPerAction,
    int? PactWeaponAttacks,
    Guid? ActiveSessionId,
    string Access,
    SheetResourceRow[]? Resources = null,
    // Coins kept aside for deals a master has not decided yet: no longer free to spend.
    int ReservedCopper = 0,
    // Its campaign and the GM's leave for a level (P-06); null out of every campaign.
    SheetCampaignRow? Campaign = null,
    SheetAttunementsRow? Attunement = null,
    // I-12: what it carries, worked out by the character service (the sheet shows it as is).
    SheetLoadRow? Load = null,
    // P-06: its experience (cumulative), its level's threshold and the next one's (null at the highest).
    SheetExperienceRow? Experience = null,
    CharacterCampaignMembership[]? CampaignMemberships = null,
    long Version = 0, int TemporaryHitPoints = 0, bool IncompleteFeatHistory = false,
    List<CatalogNameRef>? WeaponMasteryRefs = null,
    MessageData? ArmorClassSourceMessage = null,
    List<CrowdedPlaceData>? CrowdedPlaces = null,
    TokenDefensesData? Defenses = null,
    // The level that can be undone now, its last (null: none).
    int? UndoableLevel = null,
    // Shown to the community; its votes (null: it isn't).
    bool IsPublished = false,
    RatingData? Rating = null,
    // Taken from another author, so never to be published; when its version in the community was made, and of what level (null: it isn't there).
    bool IsTaken = false,
    DateTimeOffset? PublishedAt = null,
    int? PublishedLevel = null)
{
    public bool IsMemberOf(string campaignId) =>
        Guid.TryParse(campaignId, out var id) && id != Guid.Empty &&
        CampaignMemberships?.Any(m => m.CampaignId == id && m.Status == "member") == true;
}

public record CharacterCampaignMembership(Guid CampaignId, string Status, int Epoch, Guid? RequestId,
    Guid? LastDecisionId, DateTimeOffset? RequestedAt, DateTimeOffset? JoinedAt, int? AdmittedAtLevel);

// The community's votes for a thing, and the reader's own: -1, 0 or 1.
public record RatingData(int Up, int Down, int Score, int MyVote);

public record SheetExperienceRow(int Points, int LevelThreshold, int? NextLevel);

// P-06: the character's progression log, newest first. Kind experience / levelGranted / grantWithdrawn / levelUp /
// joinedCampaign / leftCampaign; Detail: award / correction / baseline for experience, the class for a level.
public record CharacterProgressionData(List<CharacterProgressionEntry> Entries);
public record CharacterProgressionEntry(DateTime At, string Kind, int? Amount, int? ExperienceAfter, int? FromLevel, int? ToLevel,
    string? Detail, Guid? CampaignId, string? Reason,
    string? DetailCatalogKey = null, MessageData? ReasonMessage = null);

public record SheetLoadRow(double Weight, double Capacity, double DragLimit, string State);

// I-03: the bonds — also to items no longer carried (a Short Rest ends them) — and the claims waiting for
// another creature's bond to end; Max: the limit. AwaySince: the campaign time the item went away.
public record SheetAttunementsRow(int Max, SheetBondRow[] Bonds, SheetBondRow[] Pending);
public record SheetBondRow(Guid InstanceId, Guid CatalogItemId, string Name, bool InInventory, bool Cursed, double? AwaySince, string? CatalogKey = null);

public record SheetCampaignRow(Guid? CampaignId, bool NeedsAdmission, SheetLevelGrantRow? Grant);
public record SheetLevelGrantRow(int FromLevel, int ToLevel, string HitPoints, string Source = "milestone");

// ---- Creation options (level 1 choices, SRD 5.2) ----
public record CreationChoiceOption(string Value, string Label, string? Description, string? Group, Guid? SpellId = null, Guid? ItemId = null, int? Most = null,
    // Of an equipment option: what its Label lists; Letter null: the Label is the author's own words.
    string? CatalogKey = null, string? Letter = null, List<EquipmentItemRef>? Items = null, int? Copper = null,
    MessageData? LabelMessage = null, MessageData? DescriptionMessage = null, MessageData? GroupMessage = null);
public record CreationChoiceRow(
    string Key,
    string Step,
    string Label,
    int Count,
    CreationChoiceOption[] Options,
    string Kind,
    string? Hint,
    string[]? Defaults,
    bool Optional,
    // Whose pick it is at creation ("class", "background", "species"): a change there resets it (contract 15).
    string? Owner = null,
    string? ChoiceCatalogKey = null, QualifiedNameData? ChoiceQualified = null,
    MessageData? LabelMessage = null, MessageData? HintMessage = null);

// ---- What a rest away from a table lets the character change: a spell, or a weapon's mastery (OfWeapons) ----
// Pool: two swaps of one can't name the same spell or weapon on one rest.
public record RestSwapOption(Guid Id, string Name, int Level, string? CatalogKey = null);
public record RestSwapRow(Guid SourceId, Guid Key, string Label, List<RestSwapOption> Now, List<RestSwapOption> Offered, bool SameLevel = false, bool OfWeapons = false,
    string? Pool = null);

// ---- Learnable spells (per spellcasting class; Max* of 0 = no limit) ----
public record LearnableSpellRow(Guid Id, string Name, int Level, string School, string? ImagePath, string? CatalogKey = null);
public record LearnableSpellClassRow(
    Guid ClassId,
    string ClassName,
    bool IsPreparedCaster,
    string Kind,
    int KnownCantrips,
    int MaxCantrips,
    int KnownSpells,
    int MaxKnownSpells,
    int HighestSpellLevel,
    LearnableSpellRow[] Spells,
    LearnableSpellRow[] PreparableSpells,
    string? ClassCatalogKey = null);

// ---- Races ----
public record RaceListRow(Guid Id, string Name, string Source, string Size, int BaseSpeed, int SubRaceCount, string? CatalogKey = null);
public record SubRaceDetail(
    Guid Id,
    string Name,
    string Description,
    string Source,
    Dictionary<string, int> AbilityScoreIncreases,
    int? SpeedOverride,
    List<string> BonusLanguages,
    List<WeaponProficiencyData> BonusWeaponProficiencies,
    List<string> BonusToolProficiencies,
    Dictionary<string, int> BonusSenses,
    List<CatalogFeatureRef> Features,
    string? CatalogKey = null);
public record RaceDetail(
    Guid Id,
    string Name,
    string Description,
    string Source,
    string Size,
    int BaseSpeed,
    List<string> Languages,
    Dictionary<string, int> AbilityScoreIncreases,
    Dictionary<string, int> Senses,
    List<CatalogFeatureRef> RacialFeatures,
    List<SubRaceDetail> SubRaces,
    string? CatalogKey = null);

// ---- Classes ----
// IsSystem: the SRD's; otherwise a user's class (Owner: its author), offered from the library.
public record ClassListRow(Guid Id, string Name, string Source, string HitDie, string PrimaryStat, bool IsSpellcaster,
    bool IsSystem = true, OwnerRef? Owner = null,
    string? CatalogKey = null);
public record StartingEquipmentDto(CatalogItemDto Item, int Quantity);
// Letter null: the Label is the author's own words, not a list of Items and Copper.
public record EquipmentOptionDto(string Label, List<StartingEquipmentDto> Items, string? Letter = null, int Copper = 0);
public record EquipmentChoiceDto(string Name, List<EquipmentOptionDto> Options);
public record LevelProgressionDto(int Level, bool GrantsASI, List<CatalogFeatureRef> Features);
public record SubclassDto(
    Guid Id,
    string Name,
    string Description,
    string Source,
    bool IsSpellcaster,
    string? SpellcastingType,
    string? SpellcastingAbility,
    string? CatalogKey = null);
public record ClassDetail(
    Guid Id,
    string Name,
    string Description,
    string Source,
    string IconUrl,
    string HitDie,
    string PrimaryStat,
    List<string> SavingThrowProficiencies,
    List<string> StartingArmorProficiencies,
    List<WeaponProficiencyData> StartingWeaponProficiencies,
    List<string> StartingToolProficiencies,
    int SkillChoiceCount,
    List<string> AvailableSkills,
    bool IsSpellcaster,
    string? SpellcastingType,
    string? SpellcastingAbility,
    bool IsPreparedCaster,
    int SubclassLevel,
    List<StartingEquipmentDto> StartingEquipment,
    List<EquipmentChoiceDto> EquipmentChoices,
    Dictionary<string, int>? MulticlassPrerequisites,
    Dictionary<string, int>? MulticlassPrerequisiteAlternatives,
    int? MulticlassSkillChoiceCount,
    List<LevelProgressionDto> LevelProgressions,
    List<SubclassDto> Subclasses,
    string? CatalogKey = null);

// ---- Backgrounds ----
public record BackgroundListRow(
    Guid Id,
    string Name,
    string Source,
    string? CatalogKey = null,
    List<string>? AbilityScoreOptions = null,
    List<string>? SkillProficiencies = null);
public record CurrencyDto(int Copper, int Silver, int Electrum, int Gold, int Platinum);
public record BackgroundDetail(
    Guid Id,
    string Name,
    string Description,
    string Source,
    List<string> SkillProficiencies,
    List<string> ToolProficiencies,
    int AvailableLanguages,
    List<string> GrantedLanguages,
    CurrencyDto StartingMoney,
    CatalogFeatureRef? BackgroundFeature,
    List<CatalogItemDto> StartingEquipment,
    string? CatalogKey = null);

// ---- Features ----
public record FeatureListRow(Guid Id, string Name, string Source, string Type, bool IsSelectableAsFeat, string? CatalogKey = null);
public record FeatureDetail(
    Guid Id,
    string Name,
    string Description,
    string Source,
    string SourceType,
    string Type,
    bool GrantsHalfASI,
    List<string> AllowedAbilitiesForHalfASI,
    Dictionary<string, int>? AbilityIncreases,
    bool IsSelectableAsFeat,
    string? CatalogKey = null);

// ---- Items ----
public record ItemListRow(
    Guid Id,
    string Name,
    string Rarity,
    double Weight,
    int ValueInCopper,
    string Visibility,
    OwnerRef? Owner,
    string? ImagePath,
    // "weapon" | "armor" | "shield" | "gear": what the type is, counted by the workshop from what it was
    // made as (stage 02 adds it to the row, the character service leaves it null).
    string? ItemType = null,
    // Pieces a pack of ammunition holds (its price and weight are the pack's); 1 otherwise.
    int PackSize = 1,
    LibraryStateRef? Library = null,
    string? CatalogKey = null,
    // "weapon" | "armor" | "shield" | "potion" | "ring" | "rod" | "scroll" | "wondrous" | "gear".
    string? CatalogCategory = null,
    string? FamilyKey = null,
    bool RequiresAttunement = false,
    // The viewer's own.
    List<string>? Labels = null,
    // Not an item but a family of its forms (Grouped): open it by FamilyKey; it can't be taken.
    ItemFamilyRef? Family = null,
    // A copy of another author's: never to be published.
    bool IsTaken = false);
public record ItemFamilyRef(
    string Key, string Name, string CatalogKey, int Count, int Matched, List<string> Rarities, int MinValueInCopper, int MaxValueInCopper);
// Total: the rows of all the pages. Corrected: nothing has the name asked for, these are the closest.
public class ItemListPage(int page, int pageSize, bool hasNextPage, int pagesCount, ItemListRow[] items, int total, bool corrected)
    : PaginationResponse<ItemListRow>(page, pageSize, hasNextPage, pagesCount, items)
{
    public int Total { get; init; } = total;
    public bool Corrected { get; init; } = corrected;
}
public record ItemSpellRef(Guid Id, string Name, int Level, string School, string? ImagePath, string? CatalogKey = null);
public record ItemDetail(
    Guid Id,
    string Name,
    string Description,
    string Source,
    double Weight,
    int ValueInCopper,
    string Rarity,
    OwnerRef? Owner,
    string Visibility,
    string? ImagePath,
    List<ItemSpellRef> GrantedSpells,
    Dictionary<string, int> AbilityScoreBonuses,
    int ArmorClassBonus,
    // Raw enum names ("Consumable", "Glowing") — the edit form ticks them; and the type, as in a list row.
    List<string>? Properties = null,
    string? ItemType = null,
    // I-03: it needs attunement; cursed: a bond to it can't be ended at will.
    bool RequiresAttunement = false,
    bool Cursed = false,
    ItemChargesData? Charges = null,
    // I-09: its capabilities as the workshop keeps them (passed on as they are; the workshop checks them).
    System.Text.Json.JsonElement? Capabilities = null,
    // F-02: what it is to a spellcaster, as the workshop keeps it.
    System.Text.Json.JsonElement? Spellcasting = null,
    string? CatalogKey = null,
    // As in a list row; a template is a family's head, no item to take.
    string? CatalogCategory = null,
    string? FamilyKey = null,
    bool IsTemplate = false,
    // The numbers of a weapon or armor and whoever may attune, as an edit sends them back.
    ItemWeaponData? Weapon = null,
    ItemArmorData? Armor = null,
    ItemRequirementsData? Requirements = null,
    // The classes and species Requirements names.
    List<ItemNamedRef>? RequirementNames = null,
    // The plain weapon or armor of the rules it is made of.
    ItemNamedRef? Base = null,
    string? AmmunitionType = null,
    int PackSize = 1,
    bool IsMine = false,
    // For ExpectedRevision of an edit.
    long? Revision = null,
    // Pints of drinking water it holds.
    int? WaterPints = null,
    // The light it sheds while lit.
    ItemLightData? Light = null,
    bool IsTaken = false);
public record ItemLightData(int BrightFeet, int DimFeet);
public record ItemNamedRef(Guid Id, string Name, string? CatalogKey = null);
public record ItemWeaponData(
    string DamageDice, string DamageType, string? VersatileDice, List<string> Properties, int? RangeNormal, int? RangeLong,
    string Category, bool IsMelee, string? Mastery, string? Ammunition);
public record ItemArmorData(string ArmorType, int BaseArmorClass, int? StrengthRequirement, bool StealthDisadvantage);
public record ItemRequirementsData(int? MinLevel, Dictionary<string, int> MinAbilityScores, List<Guid> ClassIds, List<Guid> RaceIds);

// ---- Spells ----
public record MaterialRequirementData(
    string Tag, string Description, int Quantity = 1, int? CostCp = null, bool PerTarget = false, bool Consumed = false);

public record SpellListRow(
    Guid Id,
    string Name,
    int Level,
    string School,
    string Visibility,
    OwnerRef? Owner,
    string? ImagePath,
    LibraryStateRef? Library = null,
    string? CatalogKey = null,
    // What another spell's rules name it by.
    Guid? Identity = null,
    bool IsTaken = false);
public record SpellClassRef(Guid Id, string Name, string? CatalogKey = null, bool IsEditable = false);
public record SpellDetail(
    Guid Id,
    string Name,
    string Source,
    int Level,
    string School,
    string CastingTime,
    string Range,
    string Duration,
    string Description,
    OwnerRef? Owner,
    string Visibility,
    string? ImagePath,
    string AtHigherLevels,
    bool HasVerbalComponent,
    bool HasSomaticComponent,
    bool HasMaterialComponent,
    string MaterialComponents,
    List<MaterialRequirementData> Materials,
    bool IsRitual,
    bool IsConcentration,
    System.Text.Json.JsonElement? Automation = null,
    string? CatalogKey = null,
    System.Text.Json.JsonElement? Teleport = null,
    // The classes whose lists it is on, of those the viewer sees.
    List<SpellClassRef>? Classes = null,
    Guid? Identity = null,
    bool IsTaken = false);

// What a level would give: each number before and after; features gained (with what they
// do); spellcasting and class resources that change. Error: it couldn't be tried.
public record LevelChange(int Before, int After);
public record LevelFeatureGain(string Name, string Description, string? CatalogKey = null);
public record LevelCastingChange(string ClassName, LevelChange Cantrips, LevelChange Prepared, Dictionary<int, LevelChange> Slots, string? ClassCatalogKey = null);
public record LevelResourceChange(string Name, LevelChange Max, string? Die, string? Type = null);
// The level's Hit Point Die and Constitution modifier; Roll: the die is to be rolled, and the maximum comes to between these.
public record LevelHitPointGain(string Die, int ConstitutionModifier, LevelRollRange? Roll = null);
public record LevelRollRange(int Least, int Most);
public record LevelUpPreviewData(
    string ClassName, LevelChange ClassLevel, LevelChange HitPoints, LevelChange ProficiencyBonus, LevelChange AttacksPerAction,
    LevelChange WeaponMasteries, List<LevelFeatureGain> Features, List<LevelCastingChange> Spellcasting, List<LevelResourceChange> Resources, string? Error,
    string? ClassCatalogKey = null,
    // Error with its code and args.
    System.Text.Json.JsonElement? ErrorData = null,
    LevelHitPointGain? HitPointGain = null);

// A spell's and an item's details for a window (the sheet, choosing spells, creation).
public record CatalogSpellInfo(
    Guid Id, string Name, int Level, string School, string CastingTime, string Range, string Components, string Duration,
    bool Concentration, bool Ritual, string Description, string AtHigherLevels, string Source, List<string> Classes, List<string> From,
    string? CatalogKey = null,
    MessageData? ComponentsMessage = null, List<MessageData>? FromMessage = null, List<CatalogNameRef>? ClassRefs = null, string? ImagePath = null);
public record CatalogItemInfo(
    Guid Id, string Name, string Kind, string? Category, string Rarity, double Weight, string Value, string Description, string Source,
    string? Damage, string? Range, List<string> Properties, string? Mastery, string? ArmorClass, int? StrengthNeeded, bool StealthDisadvantage,
    List<string> Magic,
    string? CatalogKey = null,
    MessageData? CategoryMessage = null, MessageData? ValueMessage = null, MessageData? DamageMessage = null,
    MessageData? RangeMessage = null, MessageData? ArmorClassMessage = null, List<MessageData>? MagicMessage = null, bool Unidentified = false, string? ImagePath = null);
