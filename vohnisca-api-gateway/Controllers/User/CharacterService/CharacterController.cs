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
using Application.Commands.User.Character.Community;
using Application.Commands.User.Character.CreateCharacter;
using Application.Commands.User.Character.DeleteCharacter;
using Application.Commands.User.Character.DeleteCharacterDraft;
using Application.Commands.User.Character.SaveCharacterDraft;
using Application.Commands.User.Character.EquipItem;
using Application.Commands.User.Character.LearnSpell;
using Application.Commands.User.Character.LevelUpCharacter;
using Application.Commands.User.Character.UndoLevel;
using Application.Commands.User.Character.PrepareSpell;
using Application.Commands.User.Character.RemoveItemFromCharacter;
using Application.Commands.User.Character.RevokeCharacterShare;
using Application.Commands.User.Character.SetCharacterAbilityScores;
using Application.Commands.User.Character.ShareCharacter;
using Application.Commands.User.Character.UnequipItem;
using Application.Commands.User.Character.UnlearnSpell;
using Application.Commands.User.Character.UnprepareSpell;
using Application.Commands.User.Character.UpdateCharacter;
using Application.Queries.User.Character.GetCharacterById;
using Application.Queries.User.Character.GetCharacterShares;
using Application.Commands.User.Character.AddCharacterMoney;
using Application.Commands.User.Character.SpendCharacterMoney;
using Application.Commands.User.Character.ReleaseCharacterSession;
using Application.Commands.User.Character.RestCharacter;
using Application.Queries.User.Character.GetCreationOptions;
using Application.Queries.User.Character.GetLevelUpOptions;
using Application.Queries.User.Character.GetLearnableSpells;
using Application.Queries.User.Character.GetRestSwaps;
using Application.Queries.User.Character.GetSharedCharactersList;
using Application.Queries.User.Character.ListCharacterDrafts;
using Application.Queries.User.Character.ListCharacters;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;

namespace vohnisca_api_gateway.Controllers.User.CharacterService;

[Route("characters")]
public class CharacterController : BaseController
{
    private static readonly JsonSerializerOptions PayloadJson = new()
    {
        PropertyNameCaseInsensitive = true,
    };

    [HttpGet("")]
    public Task<IActionResult> ListCharacters([FromQuery] int page = 1, [FromQuery] int pageSize = 50, [FromQuery] string? search = null)
        => HandleResponse(new ListCharactersQuery { Page = page, PageSize = pageSize, Search = search });

    [HttpGet("shared")]
    public Task<IActionResult> GetSharedCharacters()
        => HandleResponse(new GetSharedCharactersListQuery());

    // Characters begun in the creator and not created yet; the client gives a new one its id.
    [HttpGet("drafts")]
    public Task<IActionResult> ListDrafts()
        => HandleResponse(new ListCharacterDraftsQuery());

    [HttpPut("drafts/{id:guid}")]
    public Task<IActionResult> SaveDraft(Guid id, SaveCharacterDraftCommand command)
    {
        command.DraftId = id;
        return HandleResponse(command);
    }

    [HttpDelete("drafts/{id:guid}")]
    public Task<IActionResult> DeleteDraft(Guid id)
        => HandleResponse(new DeleteCharacterDraftCommand { DraftId = id });

    // published=true: the version the community has, also to those who may see the hero itself.
    [HttpGet("{id:guid}")]
    public Task<IActionResult> GetCharacter(Guid id, [FromQuery] bool? published = null)
        => id == Guid.Empty
            ? Task.FromResult<IActionResult>(BadRequest())
            : HandleResponse(new GetCharacterByIdQuery { Id = id, Published = published });

    [HttpPost("{id:guid}/rest")]
    public Task<IActionResult> RestCharacter(Guid id, RestCharacterCommand command)
    {
        command.CharacterId = id;
        return HandleResponse(command);
    }

    // What a rest away from a table lets the character change, sent back with the rest.
    [HttpGet("{id:guid}/rest/swaps")]
    public Task<IActionResult> GetRestSwaps(Guid id, [FromQuery] bool longRest, [FromQuery] Guid? campaignId = null)
        => HandleResponse(new GetRestSwapsQuery { CharacterId = id, LongRest = longRest, CampaignId = campaignId });

    [HttpGet("{id:guid}/progression")]
    public Task<IActionResult> GetCharacterProgression(Guid id)
        => id == Guid.Empty
            ? Task.FromResult<IActionResult>(BadRequest())
            : HandleResponse(new GetCharacterProgressionQuery { Id = id });

    // Level 1 creation choices for the current picks; the creator re-asks as choices change.
    [HttpPost("creation-options")]
    public Task<IActionResult> GetCreationOptions(GetCreationOptionsQuery query)
        => HandleResponse(query);

    // Multipart: "payload" carries the creation JSON, "file" an optional portrait
    // (same shape as user profile updates). The image travels to the character
    // service as bytes and lands in blob storage as the character's avatar.
    [HttpPost("")]
    public async Task<IActionResult> CreateCharacter([FromForm] string payload, [FromForm] IFormFile? file)
    {
        CreateCharacterCommand? command;
        try
        {
            command = JsonSerializer.Deserialize<CreateCharacterCommand>(payload, PayloadJson);
        }
        catch (JsonException)
        {
            return BadRequest();
        }

        if (command is null)
            return BadRequest();

        var (bytes, contentType, url) = await PictureAsync(file, "character");

        command.LibraryImageUrl = url;
        command.Image = bytes;
        command.ImageContentType = contentType;

        return await HandleResponse(command);
    }

    public record PublishedBody([property: JsonRequired] bool IsPublished);

    // Shown to the community, to be read and copied by anyone, or taken back from it.
    [HttpPut("{id:guid}/published")]
    public Task<IActionResult> SetPublished(Guid id, PublishedBody body)
        => HandleResponse(new CharacterCommunityRequest { Method = "PublishCharacter", Parameters = new() { ["characterId"] = id, ["isPublished"] = body.IsPublished } });

    [HttpDelete("{id:guid}")]
    public Task<IActionResult> DeleteCharacter(Guid id)
        => HandleResponse(new DeleteCharacterCommand { CharacterId = id });

    // Multipart: "name" and/or "file" (portrait); whichever is sent is applied.
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateCharacter(Guid id, [FromForm] string? name, [FromForm] IFormFile? file)
    {
        var (bytes, contentType, url) = await PictureAsync(file, "character");

        return await HandleResponse(new UpdateCharacterCommand
        {
            CharacterId = id,
            // Form binding turns an empty field into null; keep "sent but empty" as ""
            // so the service rejects it instead of leaving the name unchanged.
            Name = Request.Form.ContainsKey("name") ? name ?? string.Empty : null,
            LibraryImageUrl = url,
            Image = bytes,
            ImageContentType = contentType,
        });
    }

    [HttpPut("{id:guid}/subrace")]
    public Task<IActionResult> ChangeSubRace(Guid id, ChangeCharacterSubRaceCommand command)
    {
        command.CharacterId = id;
        return HandleResponse(command);
    }

    [HttpPut("{id:guid}/ability-scores")]
    public Task<IActionResult> SetAbilityScores(Guid id, SetCharacterAbilityScoresCommand command)
    {
        command.CharacterId = id;
        return HandleResponse(command);
    }

    // Progression
    [HttpPost("{id:guid}/classes")]
    public Task<IActionResult> AddClass(Guid id, AddClassToCharacterCommand command)
    {
        command.CharacterId = id;
        return HandleResponse(command);
    }

    [HttpPost("{id:guid}/classes/subclass")]
    public Task<IActionResult> ChooseSubclass(Guid id, ChooseSubclassCommand command)
    {
        command.CharacterId = id;
        return HandleResponse(command);
    }

    // Choices for the next level of a class; the dialog re-asks as choices change.
    [HttpPost("{id:guid}/level-up-options")]
    public Task<IActionResult> GetLevelUpOptions(Guid id, GetLevelUpOptionsQuery query)
    {
        query.CharacterId = id;
        return HandleResponse(query);
    }

    // What the next level would give with the choices so far.
    [HttpPost("{id:guid}/level-up-preview")]
    public Task<IActionResult> GetLevelUpPreview(Guid id, GetLevelUpPreviewQuery query)
    {
        query.CharacterId = id;
        return HandleResponse(query);
    }

    [HttpPost("{id:guid}/level-up")]
    public Task<IActionResult> LevelUp(Guid id, LevelUpCharacterCommand command)
    {
        command.CharacterId = id;
        return HandleResponse(command);
    }

    [HttpPost("{id:guid}/undo-level")]
    public Task<IActionResult> UndoLevel(Guid id, UndoLevelCommand command)
    {
        command.CharacterId = id;
        return HandleResponse(command);
    }

    [HttpPost("{id:guid}/ability-score-improvement")]
    public Task<IActionResult> ApplyAsi(Guid id, ApplyAbilityScoreImprovementCommand command)
    {
        command.CharacterId = id;
        return HandleResponse(command);
    }

    [HttpPost("{id:guid}/features")]
    public Task<IActionResult> AddFeature(Guid id, AddFeatureToCharacterCommand command)
    {
        command.CharacterId = id;
        return HandleResponse(command);
    }

    // Inventory
    [HttpPost("{id:guid}/items")]
    public Task<IActionResult> AddItem(Guid id, AddItemToCharacterCommand command)
    {
        command.CharacterId = id;
        return HandleResponse(command);
    }

    // The owner takes the character back from a game session that never ended.
    [HttpPost("{id:guid}/session/release")]
    public Task<IActionResult> ReleaseSession(Guid id)
        => HandleResponse(new ReleaseCharacterSessionCommand { CharacterId = id });

    // Coins gained (loot, a sale) or spent (a purchase: paid from any coins, change given).
    [HttpPost("{id:guid}/money/add")]
    public Task<IActionResult> AddMoney(Guid id, AddCharacterMoneyCommand command)
    {
        command.CharacterId = id;
        return HandleResponse(command);
    }

    [HttpPost("{id:guid}/money/spend")]
    public Task<IActionResult> SpendMoney(Guid id, SpendCharacterMoneyCommand command)
    {
        command.CharacterId = id;
        return HandleResponse(command);
    }

    [HttpPost("{id:guid}/items/remove")]
    public Task<IActionResult> RemoveItem(Guid id, RemoveItemFromCharacterCommand command)
    {
        command.CharacterId = id;
        return HandleResponse(command);
    }

    [HttpPost("{id:guid}/items/equip")]
    public Task<IActionResult> EquipItem(Guid id, EquipItemCommand command)
    {
        command.CharacterId = id;
        return HandleResponse(command);
    }

    [HttpPost("{id:guid}/items/unequip")]
    public Task<IActionResult> UnequipItem(Guid id, UnequipItemCommand command)
    {
        command.CharacterId = id;
        return HandleResponse(command);
    }

    [HttpPost("{id:guid}/items/attune")]
    public Task<IActionResult> AttuneItem(Guid id, AttuneItemCommand command)
    {
        command.CharacterId = id;
        return HandleResponse(command);
    }

    // I-03: a tracked item the character carries destroyed (an explicit act).
    [HttpPost("{id:guid}/items/destroy")]
    public Task<IActionResult> DestroyItem(Guid id, DestroyItemCommand command)
    {
        command.CharacterId = id;
        return HandleResponse(command);
    }

    // I-08: charges spent from a magic item the character carries, out of a session.
    [HttpPost("{id:guid}/items/charges")]
    public Task<IActionResult> ExpendCharges(Guid id, ExpendChargesCommand command)
    {
        command.CharacterId = id;
        return HandleResponse(command);
    }

    // I-03: an unresolved stack of a tracked item made into its instances.
    [HttpPost("{id:guid}/items/resolve")]
    public Task<IActionResult> ResolveItemStack(Guid id, ResolveItemStackCommand command)
    {
        command.CharacterId = id;
        return HandleResponse(command);
    }

    // Spells
    [HttpGet("{id:guid}/spells/learnable")]
    public Task<IActionResult> GetLearnableSpells(Guid id)
        => HandleResponse(new GetLearnableSpellsQuery { CharacterId = id });

    [HttpPost("{id:guid}/spells/learn")]
    public Task<IActionResult> LearnSpell(Guid id, LearnSpellCommand command)
    {
        command.CharacterId = id;
        return HandleResponse(command);
    }

    [HttpPost("{id:guid}/spells/unlearn")]
    public Task<IActionResult> UnlearnSpell(Guid id, UnlearnSpellCommand command)
    {
        command.CharacterId = id;
        return HandleResponse(command);
    }

    [HttpPost("{id:guid}/spells/prepare")]
    public Task<IActionResult> PrepareSpell(Guid id, PrepareSpellCommand command)
    {
        command.CharacterId = id;
        return HandleResponse(command);
    }

    [HttpPost("{id:guid}/spells/unprepare")]
    public Task<IActionResult> UnprepareSpell(Guid id, UnprepareSpellCommand command)
    {
        command.CharacterId = id;
        return HandleResponse(command);
    }

    // Sharing
    [HttpPost("{id:guid}/share")]
    public Task<IActionResult> ShareCharacter(Guid id, ShareCharacterCommand command)
    {
        command.CharacterId = id;
        return HandleResponse(command);
    }

    [HttpGet("{id:guid}/shares")]
    public Task<IActionResult> GetShares(Guid id)
        => HandleResponse(new GetCharacterSharesQuery { CharacterId = id });

    [HttpPost("{id:guid}/share/revoke")]
    public Task<IActionResult> RevokeShare(Guid id, RevokeCharacterShareCommand command)
    {
        command.CharacterId = id;
        return HandleResponse(command);
    }
}
