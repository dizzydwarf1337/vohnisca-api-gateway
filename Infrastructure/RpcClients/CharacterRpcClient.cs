using Application.Queries.User.Character.GetLevelUpPreview;
using Application.Queries.User.Character.GetCreationOptions;
using Application.Queries.User.Character.GetLevelUpOptions;
using Application.Queries.User.Workshop.NpcSheetDraft;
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
using Application.Interfaces.RpcClients;
using Microsoft.Extensions.Configuration;

namespace Infrastructure.RpcClients;

// The character service is a .NET JSON-RPC service: all of its controllers share the
// root route and methods are addressed by name. Parameters are wrapped under "request"
// (DotnetRpcClient), matching how the service's controllers bind their command argument.
public class CharacterRpcClient : DotnetRpcClient, ICharacterRpcClient
{
    public CharacterRpcClient(IConfiguration configuration)
        : base(configuration["RpcServices:CharacterService"] ?? throw new Exception("CharacterService URI not set")) { }

    // --- Commands (return Unit on the service; we surface a simple success flag) ---
    public Task<RpcResult<CreateCharacterData>> CreateCharacter(CreateCharacterCommand request, string token)
        => SendData<CreateCharacterData>("CreateCharacter", request, token);

    public Task<RpcResult<List<CharacterDraftRow>>> ListCharacterDrafts(string token)
        => SendData<List<CharacterDraftRow>>("ListCharacterDrafts", new { }, token);

    public Task<RpcResult<bool>> SaveCharacterDraft(Guid draftId, string data, string token)
        => SendCommand("SaveCharacterDraft", new { DraftId = draftId, Data = data }, token);

    public Task<RpcResult<bool>> DeleteCharacterDraft(Guid draftId, string token)
        => SendCommand("DeleteCharacterDraft", new { DraftId = draftId }, token);

    public Task<RpcResult<bool>> DeleteCharacter(DeleteCharacterCommand request, string token)
        => SendCommand("DeleteCharacter", request, token);

    public Task<RpcResult<bool>> UpdateCharacter(UpdateCharacterCommand request, string token)
        => SendCommand("UpdateCharacter", request, token);

    public Task<RpcResult<bool>> RestCharacter(RestCharacterCommand request, Guid operationId, string token)
        => SendCommand("RestCharacter", new
        {
            request.CharacterId, request.LongRest, request.HitDice, request.Swaps, request.ExpectedVersion, request.VerifiedMasterCampaignId, OperationId = operationId
        }, token, request.IdempotencyKey);

    public Task<RpcResult<bool>> AddClassToCharacter(AddClassToCharacterCommand request, string token)
        => SendCommand("AddClassToCharacter", request, token);

    public Task<RpcResult<CheckBonusData>> GetHaggleBonus(Guid characterId, string token)
        => SendData<CheckBonusData>("GetHaggleBonus", new { characterId }, token);

    // The character service binds `skill` to its Skill enum alone: an ability named there is refused, so it goes as `ability`.
    private static readonly HashSet<string> Abilities = new(StringComparer.OrdinalIgnoreCase)
        { "Strength", "Dexterity", "Constitution", "Intelligence", "Wisdom", "Charisma" };

    public Task<RpcResult<CheckBonusData>> GetCheckBonus(Guid characterId, string check, string token)
        => Abilities.Contains(check)
            ? SendData<CheckBonusData>("GetCheckBonus", new { characterId, ability = check }, token)
            : SendData<CheckBonusData>("GetCheckBonus", new { characterId, skill = check }, token);

    public Task<RpcResult<Application.Commands.User.Campaign.Item.TransferToHero.HeroTransferData>> TransferToHero(Application.Commands.User.Campaign.Item.TransferToHero.TransferToHeroCommand request, string token)
        => SendData<Application.Commands.User.Campaign.Item.TransferToHero.HeroTransferData>("TransferToHero", new
        {
            request.CampaignId, request.FromCharacterId, request.ToCharacterId, request.ItemId, request.Quantity, request.Coins, request.IdempotencyKey
        }, token, request.IdempotencyKey);

    public Task<RpcResult<bool>> ChooseSubclass(ChooseSubclassCommand request, string token)
        => SendCommand("ChooseSubclass", request, token);

    public Task<RpcResult<bool>> LevelUpCharacter(LevelUpCharacterCommand request, string token)
        => SendCommand("LevelUpCharacter", request, token);

    public Task<RpcResult<bool>> UndoLevel(UndoLevelCommand request, string token)
        => SendCommand("UndoLevel", request, token);

    public Task<RpcResult<bool>> ApplyAbilityScoreImprovement(ApplyAbilityScoreImprovementCommand request, string token)
        => SendCommand("ApplyAbilityScoreImprovement", request, token);

    public Task<RpcResult<bool>> AddFeatureToCharacter(AddFeatureToCharacterCommand request, string token)
        => SendCommand("AddFeatureToCharacter", request, token);

    public Task<RpcResult<bool>> ChangeCharacterSubRace(ChangeCharacterSubRaceCommand request, string token)
        => SendCommand("ChangeCharacterSubRace", request, token);

    public Task<RpcResult<bool>> SetCharacterAbilityScores(SetCharacterAbilityScoresCommand request, string token)
        => SendCommand("SetCharacterAbilityScores", request, token);

    public Task<RpcResult<bool>> AddItemToCharacter(AddItemToCharacterCommand request, string token)
        => SendCommand("AddItemToCharacter", request, token);

    public Task<RpcResult<bool>> RemoveItemFromCharacter(RemoveItemFromCharacterCommand request, string token)
        => SendCommand("RemoveItemFromCharacter", request, token);

    public Task<RpcResult<bool>> ReleaseCharacterSession(ReleaseCharacterSessionCommand request, string token)
        => SendCommand("ReleaseCharacterSession", request, token);

    public Task<RpcResult<bool>> AddCharacterMoney(AddCharacterMoneyCommand request, string token)
        => SendCommand("AddCharacterMoney", request, token);

    public Task<RpcResult<bool>> SpendCharacterMoney(SpendCharacterMoneyCommand request, string token)
        => SendCommand("SpendCharacterMoney", request, token);

    public Task<RpcResult<bool>> EquipItem(EquipItemCommand request, string token)
        => SendCommand("EquipItem", request, token);

    public Task<RpcResult<bool>> UnequipItem(UnequipItemCommand request, string token)
        => SendCommand("UnequipItem", request, token);

    public Task<RpcResult<bool>> AttuneItem(AttuneItemCommand request, string token)
        => SendCommand("AttuneItem", request, token);

    public Task<RpcResult<bool>> DestroyItem(DestroyItemCommand request, string token)
        => SendCommand("DestroyItem", request, token);

    public Task<RpcResult<bool>> ExpendCharges(ExpendChargesCommand request, string token)
        => SendCommand("ExpendCharges", request, token);

    public Task<RpcResult<bool>> ResolveItemStack(ResolveItemStackCommand request, string token)
        => SendCommand("ResolveItemStack", request, token);

    public Task<RpcResult<bool>> LearnSpell(LearnSpellCommand request, string token)
        => SendCommand("LearnSpell", request, token);

    public Task<RpcResult<bool>> UnlearnSpell(UnlearnSpellCommand request, string token)
        => SendCommand("UnlearnSpell", request, token);

    public Task<RpcResult<bool>> PrepareSpell(PrepareSpellCommand request, string token)
        => SendCommand("PrepareSpell", request, token);

    public Task<RpcResult<bool>> UnprepareSpell(UnprepareSpellCommand request, string token)
        => SendCommand("UnprepareSpell", request, token);

    public Task<RpcResult<List<RestSwapRow>>> GetRestSwaps(Guid characterId, bool longRest, Guid? verifiedMasterCampaignId, string token)
        => SendData<List<RestSwapRow>>("GetRestSwaps", new { CharacterId = characterId, LongRest = longRest, VerifiedMasterCampaignId = verifiedMasterCampaignId }, token);

    public Task<RpcResult<List<LearnableSpellClassRow>>> GetLearnableSpells(Guid characterId, string token)
        => SendData<List<LearnableSpellClassRow>>("GetLearnableSpells", new { CharacterId = characterId }, token);

    public Task<RpcResult<bool>> ShareCharacter(ShareCharacterCommand request, string token)
        => SendCommand("ShareCharacter", request, token);

    public Task<RpcResult<bool>> RevokeCharacterShare(RevokeCharacterShareCommand request, string token)
        => SendCommand("RevokeCharacterShare", request, token);

    // --- Character reads ---
    public Task<RpcResult<CharacterCampaignMembership>> RequestCharacterCampaignMembership(Guid characterId, Guid campaignId,
        Guid operationId, int expectedEpoch, string token)
        => SendData<CharacterCampaignMembership>("RequestCharacterCampaignMembership",
            new { CharacterId = characterId, CampaignId = campaignId, OperationId = operationId, ExpectedEpoch = expectedEpoch }, token);

    public Task<RpcResult<System.Text.Json.JsonElement>> Community(string method, Dictionary<string, object> parameters, string token)
        => SendWhole(method, parameters, token);

    public Task<RpcResult<CharacterSheetData>> GetCharacterById(Guid id, string token, bool? published = null)
        => SendData<CharacterSheetData>("GetCharacterById", new { Id = id, Published = published }, token);

    public Task<RpcResult<CharacterProgressionData>> GetCharacterProgression(Guid id, string token)
        => SendData<CharacterProgressionData>("GetCharacterProgression", new { Id = id }, token);

    public Task<RpcResult<PaginationResponse<CharacterListRow>>> ListCharacters(int page, int pageSize, string? search, string token)
        => SendData<PaginationResponse<CharacterListRow>>("ListCharacters",
            new { Pagination = new { Page = page, PageSize = pageSize }, Search = search }, token);

    public Task<RpcResult<List<SharedCharacterRow>>> GetSharedCharactersList(string token)
        => SendData<List<SharedCharacterRow>>("GetSharedCharactersList", new { }, token);

    public Task<RpcResult<List<CreationChoiceRow>>> GetCreationOptions(GetCreationOptionsQuery request, string token)
        => SendData<List<CreationChoiceRow>>("GetCreationOptions", request, token);

    public Task<RpcResult<LevelUpPreviewData>> GetLevelUpPreview(GetLevelUpPreviewQuery request, string token)
        => SendData<LevelUpPreviewData>("GetLevelUpPreview", request, token);

    public Task<RpcResult<List<CreationChoiceRow>>> GetLevelUpOptions(GetLevelUpOptionsQuery request, string token)
        => SendData<List<CreationChoiceRow>>("GetLevelUpOptions", request, token);

    public Task<RpcResult<List<CreationChoiceRow>>> GetNpcSheetLevelOptions(GetNpcSheetLevelOptionsQuery request, List<Guid> madeOf, string token)
        => SendData<List<CreationChoiceRow>>("GetNpcSheetLevelOptions", new { request.Draft, request.ClassId, request.Choices, MadeOf = madeOf }, token);

    public Task<RpcResult<NpcSheetData>> GetNpcSheet(System.Text.Json.JsonElement draft, List<Guid> madeOf, string token)
        => SendData<NpcSheetData>("GetNpcSheet", new { Draft = draft, MadeOf = madeOf }, token);

    public Task<RpcResult<List<CharacterShareRow>>> GetCharacterShares(Guid characterId, string token)
        => SendData<List<CharacterShareRow>>("GetCharacterShares", new { CharacterId = characterId }, token);

    // --- Spell and item details (the rest of the catalog: WorkshopRpcClient) ---
    public Task<RpcResult<CatalogSpellInfo>> GetSpellInfo(Guid spellId, Guid? characterId, string token)
        => SendData<CatalogSpellInfo>("GetSpellInfo", new { SpellId = spellId, CharacterId = characterId }, token);

    public Task<RpcResult<CatalogItemInfo>> GetItemInfo(Guid itemId, Guid? characterId, string token)
        => SendData<CatalogItemInfo>("GetItemInfo", new { ItemId = itemId, CharacterId = characterId }, token);

    public Task<RpcResult<InstanceChargesData>> GetInstanceCharges(Guid instanceId, Guid itemId, string token)
        => SendData<InstanceChargesData>("GetInstanceCharges", new { InstanceId = instanceId, ItemId = itemId }, token);

    private static object Paged(int page, int pageSize)
        => new { Pagination = new { Page = page, PageSize = pageSize } };
}
