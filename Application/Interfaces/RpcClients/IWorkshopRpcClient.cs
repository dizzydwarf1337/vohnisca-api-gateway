using Application.Queries.User.Catalog.ListItems;
using Application.Queries.User.Catalog.ListSpells;
using Application.Queries.User.Workshop;
using Application.Commands.User.Workshop.AddNpcAction;
using Application.Commands.User.Workshop.AddNpcTrait;
using Application.Commands.User.Workshop.CreateMap;
using Application.Commands.User.Workshop.CreateNpc;
using Application.Commands.User.Workshop.AddMapPicture;
using Application.Commands.User.Workshop.SaveMapLevel;
using Application.Commands.User.Workshop.DeleteMap;
using Application.Commands.User.Workshop.DeleteNpc;
using Application.Commands.User.Workshop.MoveMapLevel;
using Application.Commands.User.Workshop.RemoveMapLevel;
using Application.Commands.User.Workshop.RemoveNpcAction;
using Application.Commands.User.Workshop.RemoveNpcTrait;
using Application.Commands.User.Workshop.RenameMapLevel;
using Application.Commands.User.Workshop.SetMapVisibility;
using Application.Commands.User.Workshop.SetNpcAbilityScores;
using Application.Commands.User.Workshop.SetNpcImage;
using Application.Commands.User.Workshop.SetNpcProfile;
using Application.Commands.User.Workshop.SetNpcVisibility;
using Application.Commands.User.Workshop.UpdateMap;
using Application.Commands.User.Workshop.UpdateNpcDetails;
using Application.Queries.User.Workshop.GetWorkshopMap;
using Application.Queries.User.Workshop.GetWorkshopMapLevel;
using Application.Queries.User.Workshop.GetWorkshopNpc;
using Application.Queries.User.Workshop.ListWorkshopMaps;
using Application.Queries.User.Workshop.ListWorkshopNpcs;
using Application.Queries.User.Workshop.RollNpcDraft;
using Application.Commands.User.Workshop.CreateItem;
using Application.Commands.User.Workshop.CreateSpell;
using Application.Commands.User.Workshop.DeleteItem;
using Application.Commands.User.Workshop.DeleteSpell;
using Application.Commands.User.Workshop.SetItemVisibility;
using Application.Commands.User.Workshop.SetSpellVisibility;
using Application.Commands.User.Workshop.UpdateItem;
using Application.Commands.User.Workshop.UpdateSpell;
using Application.Core.Responses;

namespace Application.Interfaces.RpcClients;

// The workshop service: the rules catalog (races, classes, backgrounds, features, items,
// spells) and the users' own spells and items.
public interface IWorkshopRpcClient
{
    Task<RpcResult<ImagePage>> ListImages(ListImages request, string token);
    Task<RpcResult<ImageContent>> ResolveImage(ResolveImage request, string token);
    Task<RpcResult<Guid>> SetImageTags(SetImageTags request, string token);
    Task<RpcResult<Guid>> RenameImage(RenameImage request, string token);
    Task<RpcResult<Guid>> DeleteImage(DeleteImage request, string token);
    Task<RpcResult<Guid>> AddImage(AddImage request, string token);

    // Catalog reads (the character creator, the management screens)
    Task<RpcResult<PaginationResponse<RaceListRow>>> ListRaces(int page, int pageSize, string token);
    Task<RpcResult<RaceDetail>> GetRaceById(Guid id, string token);
    Task<RpcResult<PaginationResponse<ClassListRow>>> ListClasses(int page, int pageSize, string token);
    Task<RpcResult<ClassDetail>> GetClassById(Guid id, string token);
    Task<RpcResult<PaginationResponse<BackgroundListRow>>> ListBackgrounds(int page, int pageSize, string token);
    Task<RpcResult<BackgroundDetail>> GetBackgroundById(Guid id, string token);
    Task<RpcResult<PaginationResponse<FeatureListRow>>> ListFeatures(int page, int pageSize, bool onlySelectableAsFeat, string token);
    Task<RpcResult<FeatureDetail>> GetFeatureById(Guid id, string token);
    Task<RpcResult<ItemListPage>> ListItems(ListItemsQuery query, string token);
    Task<RpcResult<ItemDetail>> GetItemById(Guid id, string token);
    Task<RpcResult<PaginationResponse<SpellListRow>>> ListSpells(ListSpellsQuery query, string token);
    Task<RpcResult<SpellDetail>> GetSpellById(Guid id, string token);
    Task<RpcResult<System.Text.Json.JsonElement?>> GetSpellAutomationSchema(string token);

    // The catalog's names in a language, by CatalogKey (none in English), and the entries a search by them finds.
    Task<RpcResult<CatalogNamesData>> GetCatalogNames(string? locale, string token);
    Task<RpcResult<CatalogTextsData>> GetCatalogTexts(string? locale, List<string> keys, string token, CancellationToken ct = default);
    Task<RpcResult<CatalogNameMatches>> MatchCatalogNames(string? locale, string search, string token, CancellationToken ct);

    // The users' own spells and items
    Task<RpcResult<CreatedContent>> CreateSpell(CreateWorkshopSpellCommand request, string token);
    Task<RpcResult<bool>> UpdateSpell(UpdateWorkshopSpellCommand request, string token);
    Task<RpcResult<bool>> SetSpellVisibility(SetWorkshopSpellVisibilityCommand request, string token);
    Task<RpcResult<bool>> DeleteSpell(DeleteWorkshopSpellCommand request, string token);
    Task<RpcResult<CreatedContent>> CreateItem(CreateWorkshopItemCommand request, string token);
    Task<RpcResult<bool>> UpdateItem(UpdateWorkshopItemCommand request, string token);
    Task<RpcResult<bool>> SetItemVisibility(SetWorkshopItemVisibilityCommand request, string token);
    Task<RpcResult<bool>> DeleteItem(DeleteWorkshopItemCommand request, string token);

    // Maps and NPCs
    Task<RpcResult<CreatedContent>> CreateMap(CreateMapCommand request, string token);
    Task<RpcResult<bool>> UpdateMap(UpdateMapCommand request, string token);
    Task<RpcResult<bool>> SetMapVisibility(SetMapVisibilityCommand request, string token);
    Task<RpcResult<bool>> DeleteMap(DeleteMapCommand request, string token);
    Task<RpcResult<bool>> RenameMapLevel(RenameMapLevelCommand request, string token);
    Task<RpcResult<bool>> MoveMapLevel(MoveMapLevelCommand request, string token);
    Task<RpcResult<bool>> RemoveMapLevel(RemoveMapLevelCommand request, string token);
    Task<RpcResult<WorkshopMapLevelSaved>> SaveMapLevel(SaveMapLevelCommand request, string token);
    Task<RpcResult<string>> AddMapPicture(AddMapPictureCommand request, string token);
    Task<RpcResult<CreatedContent>> CreateNpc(CreateNpcCommand request, string token);
    Task<RpcResult<bool>> UpdateNpcDetails(UpdateNpcDetailsCommand request, string token);
    Task<RpcResult<bool>> SetNpcAbilityScores(SetNpcAbilityScoresCommand request, string token);
    Task<RpcResult<bool>> SetNpcProfile(SetNpcProfileCommand request, string token);
    Task<RpcResult<bool>> SetNpcImage(SetNpcImageCommand request, string token);
    Task<RpcResult<NpcActionAdded>> AddNpcAction(AddNpcActionCommand request, string token);
    Task<RpcResult<bool>> RemoveNpcAction(RemoveNpcActionCommand request, string token);
    Task<RpcResult<NpcTraitAdded>> AddNpcTrait(AddNpcTraitCommand request, string token);
    Task<RpcResult<bool>> RemoveNpcTrait(RemoveNpcTraitCommand request, string token);
    Task<RpcResult<bool>> SetNpcVisibility(SetNpcVisibilityCommand request, string token);
    Task<RpcResult<bool>> DeleteNpc(DeleteNpcCommand request, string token);
    Task<RpcResult<PaginationResponse<WorkshopMapRow>>> ListWorkshopMaps(ListWorkshopMapsQuery request, string token);
    Task<RpcResult<WorkshopMapRow>> GetWorkshopMap(GetWorkshopMapQuery request, string token);
    Task<RpcResult<WorkshopMapLevelScene>> GetWorkshopMapLevel(GetWorkshopMapLevelQuery request, string token);
    Task<RpcResult<PaginationResponse<WorkshopNpcRow>>> ListWorkshopNpcs(ListWorkshopNpcsQuery request, string token);
    Task<RpcResult<WorkshopNpcDetail>> GetWorkshopNpc(GetWorkshopNpcQuery request, string token);
    Task<RpcResult<WorkshopNpcDraft>> RollNpcDraft(RollNpcDraftQuery request, string token);

    // The ids an NPC stands on already: the character service builds its next level with them. Of no NPC (a new one), none.
    Task<RpcResult<List<Guid>>> NpcMadeOf(Guid? npcId, Guid? cardId, string token);

    // The class builder (WorkshopBuilderRequest): JSON in, JSON out.
    Task<RpcResult<System.Text.Json.JsonElement>> Builder(string method, System.Text.Json.JsonElement request, string token);
}

public record CatalogNamesData(string Locale, Dictionary<string, string> Names);

// By CatalogKey: an English paragraph of the record to its translation. The paragraph is the field's name in the JSON and is
// found by it letter for letter: nothing on the way may change its case.
public record CatalogTextsData(string Locale, Dictionary<string, Dictionary<string, string>> Texts);

public record CatalogNameMatches(List<Guid> EntryIds);

public record CreatedContent(Guid Id);

public record NpcActionAdded(Guid ActionId);

public record NpcTraitAdded(Guid TraitId);

// A map with its levels (Visibility by name; IsMine: the viewer's own; IsTaken: a copy of another author's, never to be published).
// Where the viewer stands with a spell, item, NPC or map: theirs, in their library, on or off.
public record LibraryStateRef(bool IsMine, bool InLibrary, bool Enabled);

public record WorkshopMapRow(Guid Id, string Name, string Description, string Visibility, OwnerRef? Owner, bool IsMine, List<WorkshopMapLevel> Levels,
    LibraryStateRef? Library = null, List<string>? Labels = null, bool IsTaken = false);

public record WorkshopMapLevel(Guid Id, string Name, int Order, int Cols, int Rows, string ImageUrl, DateTime SavedAt);

// A level with its scene (the session's own scene JSON, as saved). IsMine: the caller may save it back.
public record WorkshopMapLevelScene(Guid MapId, string MapName, Guid LevelId, string Name, string Scene, int Cols, int Rows, string ImageUrl, bool IsMine);

public record WorkshopNpcRow(Guid Id, string Name, string CreatureType, double? ChallengeRating, string Visibility, OwnerRef? Owner, string? ImagePath, string? Role = null, bool? IsOwner = null,
    LibraryStateRef? Library = null,
    string? CatalogKey = null, List<string>? Labels = null,
    // What a spell's rules name it by.
    Guid? Identity = null,
    bool IsTaken = false);

public record WorkshopNpcTrait(Guid Id, string Name, string Description, string? CatalogKey = null);

public record WorkshopNpcAction(Guid Id, string Name, string Description, int? AttackBonus, int? DamageDiceCount, string? DamageDiceType,
    string? DamageType, int? DamageBonus, int? ReachFeet, int? RangeFeet, int? RangeLongFeet,
    string? CatalogKey = null);

public record WorkshopNpcDetail(
    Guid Id, string Name, string Description, string Source, string CreatureType, string Size, string Alignment,
    int ArmorClass, int MaxHitPoints, string HitDiceFormula, int Speed, Dictionary<string, int> SpecialSpeeds,
    double ChallengeRating, int ProficiencyBonus, Dictionary<string, int> AbilityScores, List<string> SavingThrowProficiencies,
    Dictionary<string, int> SkillBonuses, List<string> DamageResistances, List<string> DamageImmunities,
    List<string> DamageVulnerabilities, List<string> ConditionImmunities, Dictionary<string, int> Senses,
    List<string> Languages, List<WorkshopNpcTrait> Traits, List<WorkshopNpcAction> Actions, OwnerRef? Owner,
    string Visibility, string? ImagePath, string? Role = null, string? HpFormula = null, bool RollHpOnSpawn = false,
    Guid? RaceId = null, Guid? ClassId = null, int? Level = null, Guid? SubclassId = null, bool? IsOwner = null,
    string? CatalogKey = null, Guid? Identity = null, bool IsTaken = false);

// A rolled NPC draft (RollNpcDraft): the two halves of the constructor filled at random and what
// neither half holds. Nothing is saved — the form sends back what the master leaves in it.
// Enums cross as their names (creatureType, size, alignment, damage types, ability scores).
public record WorkshopNpcDraft(
    string Name, string Role, WorkshopNpcDraftBestiary? Bestiary, WorkshopNpcDraftCharacter? Character,
    WorkshopNpcDraftProfile Profile);

public class WorkshopNpcDraftBestiary
{
    public string? CreatureType { get; set; }
    public string? Size { get; set; }
    public string? Alignment { get; set; }
    public int? ArmorClass { get; set; }
    public int? MaxHitPoints { get; set; }
    public string? HpFormula { get; set; }
    public bool RollHpOnSpawn { get; set; }
    public int? Speed { get; set; }
    public double ChallengeRating { get; set; }
    public Dictionary<string, int> AbilityScores { get; set; } = new();
    public List<string> SavingThrowProficiencies { get; set; } = new();
    public Dictionary<string, int> Senses { get; set; } = new();
    public List<WorkshopNpcAttack> Attacks { get; set; } = new();
    public string? ImagePath { get; set; }
}

public class WorkshopNpcDraftCharacter
{
    public Guid? RaceId { get; set; }
    public Guid? ClassId { get; set; }
    public int? Level { get; set; }
    public Guid? SubclassId { get; set; }
    public string? ImagePath { get; set; }
}

public record WorkshopNpcDraftProfile(
    List<string> Resistances, List<string> Immunities, int? ArmorClass = null, int? HitPoints = null,
    string? HitPointsFormula = null, string? Size = null, Dictionary<string, int>? AbilityScores = null,
    List<WorkshopNpcAttack>? Actions = null);

public record WorkshopNpcAttack(string Name, string? Description, int? AttackBonus, int? DamageDiceCount,
    string? DamageDiceType, string? DamageType, int? DamageBonus, int? ReachFeet = null, int? RangeFeet = null,
    int? RangeLongFeet = null);
