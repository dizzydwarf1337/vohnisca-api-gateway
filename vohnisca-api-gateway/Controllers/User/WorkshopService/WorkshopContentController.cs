using Application.Commands.User.Workshop.ClassBuilder;
using Application.Commands.User.Workshop.CreateMap;
using Application.Commands.User.Workshop.UpdateMap;
using Application.Commands.User.Workshop.SetMapVisibility;
using Application.Commands.User.Workshop.DeleteMap;
using Application.Commands.User.Workshop.RenameMapLevel;
using Application.Commands.User.Workshop.MoveMapLevel;
using Application.Commands.User.Workshop.RemoveMapLevel;
using Application.Commands.User.Workshop.AddMapPicture;
using Application.Commands.User.Workshop.SaveMapLevel;
using Application.Commands.User.Workshop.CreateNpc;
using Application.Commands.User.Workshop.UpdateNpcDetails;
using Application.Commands.User.Workshop.SetNpcAbilityScores;
using Application.Commands.User.Workshop.SetNpcProfile;
using Application.Commands.User.Workshop.SetNpcImage;
using Application.Commands.User.Workshop.AddNpcAction;
using Application.Commands.User.Workshop.RemoveNpcAction;
using Application.Commands.User.Workshop.AddNpcTrait;
using Application.Commands.User.Workshop.RemoveNpcTrait;
using Application.Commands.User.Workshop.SetNpcVisibility;
using Application.Commands.User.Workshop.DeleteNpc;
using Application.Queries.User.Workshop.ListWorkshopMaps;
using Application.Queries.User.Workshop.GetWorkshopMap;
using Application.Queries.User.Workshop.GetWorkshopMapLevel;
using Application.Queries.User.Workshop.ListWorkshopNpcs;
using Application.Queries.User.Workshop.GetWorkshopNpc;
using Application.Queries.User.Workshop.RollNpcDraft;
using Application.Queries.User.Workshop.NpcSheetDraft;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Mvc;

namespace vohnisca_api_gateway.Controllers.User.WorkshopService;

// Workshop maps for the table: their levels are saved from a session (sessions/{id}/scene/save-to-map)
// and loaded there (sessions/{id}/scene/map-level). A campaign builds its table scenes on the same maps
// through the gateway (/workshop/maps, /workshop/maps/{id}/levels) — no second map model.
[Route("maps")]
public class MapController : BaseController
{
    [HttpGet("")]
    [HttpGet("/workshop/maps")]
    public Task<IActionResult> ListMaps([FromQuery] int page = 1, [FromQuery] int pageSize = 50,
        [FromQuery] bool mine = false, [FromQuery] string? scope = null, [FromQuery] string? search = null,
        [FromQuery] string[]? labels = null)
        => HandleResponse(new ListWorkshopMapsQuery
        {
            Page = page,
            PageSize = pageSize,
            Mine = mine,
            Scope = scope,
            Search = search,
            Locale = Locale,
            Labels = labels,
        });

    [HttpGet("{id:guid}")]
    [HttpGet("/workshop/maps/{id:guid}")]
    public Task<IActionResult> GetMap(Guid id) => HandleResponse(new GetWorkshopMapQuery { Id = id });

    [HttpPost("")]
    [HttpPost("/workshop/maps")]
    public Task<IActionResult> CreateMap(CreateMapCommand command) => HandleResponse(command);

    // A level saved into one of the caller's own maps: the same save the table does over the bus.
    [HttpPost("/workshop/maps/{id:guid}/levels")]
    public Task<IActionResult> SaveMapLevel(Guid id, SaveMapLevelCommand command)
    {
        command.MapId = id;
        return HandleResponse(command);
    }

    // Multipart: "file" or "imageId" - the background of a level being drawn. The answer is its address, for the scene.
    [HttpPost("/workshop/maps/{id:guid}/picture")]
    public async Task<IActionResult> AddPicture(Guid id, [FromForm] IFormFile? file)
    {
        var (bytes, contentType, url) = await PictureAsync(file, "reference");
        return await HandleResponse(new AddMapPictureCommand { MapId = id, Image = bytes, ImageContentType = contentType, LibraryImageUrl = url });
    }

    [HttpPut("{id:guid}")]
    public Task<IActionResult> UpdateMap(Guid id, UpdateMapCommand command)
    {
        command.MapId = id;
        return HandleResponse(command);
    }

    [HttpPut("{id:guid}/visibility")]
    public Task<IActionResult> SetMapVisibility(Guid id, SetMapVisibilityCommand command)
    {
        command.MapId = id;
        return HandleResponse(command);
    }

    [HttpDelete("{id:guid}")]
    public Task<IActionResult> DeleteMap(Guid id) => HandleResponse(new DeleteMapCommand { MapId = id });

    // A level with its scene, for the map editor (the list of maps leaves the scenes out).
    [HttpGet("{id:guid}/levels/{levelId:guid}")]
    [HttpGet("/workshop/maps/{id:guid}/levels/{levelId:guid}")]
    public Task<IActionResult> GetLevel(Guid id, Guid levelId)
        => HandleResponse(new GetWorkshopMapLevelQuery { MapId = id, LevelId = levelId });

    [HttpPut("{id:guid}/levels/{levelId:guid}")]
    public Task<IActionResult> RenameLevel(Guid id, Guid levelId, RenameMapLevelCommand command)
    {
        command.MapId = id;
        command.LevelId = levelId;
        return HandleResponse(command);
    }

    [HttpPut("{id:guid}/levels/{levelId:guid}/position")]
    public Task<IActionResult> MoveLevel(Guid id, Guid levelId, MoveMapLevelCommand command)
    {
        command.MapId = id;
        command.LevelId = levelId;
        return HandleResponse(command);
    }

    [HttpDelete("{id:guid}/levels/{levelId:guid}")]
    public Task<IActionResult> RemoveLevel(Guid id, Guid levelId)
        => HandleResponse(new RemoveMapLevelCommand { MapId = id, LevelId = levelId });
}

// Workshop NPCs: stat blocks the table places (sessions/{id}/scene/workshop-npcs); the campaign fills its
// NPC tab from here (/workshop/npcs?scope=&search=&page= — stage 01).
[Route("npcs")]
public class NpcController : BaseController
{
    // Both prefixes reach the same list: the workshop's own (/npcs) and the one the campaign reads
    // (/workshop/npcs), so the campaign's picker is not a second implementation.
    [HttpGet("")]
    [HttpGet("/workshop/npcs")]
    public Task<IActionResult> ListNpcs([FromQuery] int page = 1, [FromQuery] int pageSize = 50,
        [FromQuery] bool mine = false, [FromQuery] string? scope = null, [FromQuery] string? search = null,
        [FromQuery] string? role = null, [FromQuery] string? creatureType = null, [FromQuery] double? challengeRating = null,
        [FromQuery] string[]? roles = null, [FromQuery] string[]? creatureTypes = null,
        [FromQuery] double[]? challengeRatings = null, [FromQuery] string[]? labels = null)
        => HandleResponse(new ListWorkshopNpcsQuery
        { Page = page, PageSize = pageSize, Mine = mine, Scope = scope, Search = search, Locale = Locale,
            Role = role, CreatureType = creatureType, ChallengeRating = challengeRating,
            Roles = roles, CreatureTypes = creatureTypes, ChallengeRatings = challengeRatings, Labels = labels });

    [HttpPost("{id:guid}/copy")]
    public Task<IActionResult> CopyNpc(Guid id)
        => HandleResponse(new WorkshopBuilderRequest
        { Method = "CopyNpc", Body = JsonSerializer.SerializeToElement(new { npcId = id, locale = Locale }) });

    // ---- The whole stat block as one document (the workshop's NpcStatBlockDocument): the workshop reads and checks it ----

    [HttpGet("{id:guid}/stat-block")]
    public Task<IActionResult> GetStatBlock(Guid id) => StatBlock("GetNpcStatBlock", null, ("npcId", id));

    // { statBlock, expectedRevision? }
    [HttpPut("{id:guid}/stat-block")]
    public Task<IActionResult> SaveStatBlock(Guid id, [FromBody] JsonObject body) => StatBlock("SaveNpcStatBlock", body, ("npcId", id));

    // { statBlock, fromNpcId? }: a new NPC, or a copy of one with what was changed in it.
    [HttpPost("stat-block")]
    public Task<IActionResult> CreateStatBlock([FromBody] JsonObject body) => StatBlock("SaveNpcStatBlock", body, ("npcId", null));

    // { statBlock, npcId?, fromNpcId? }: the numbers and the mistakes while the form is being filled.
    [HttpPost("stat-block/preview")]
    public Task<IActionResult> PreviewStatBlock([FromBody] JsonObject body) => StatBlock("PreviewNpcStatBlock", body);

    [HttpGet("cr-guide")]
    public Task<IActionResult> CrGuide([FromQuery] double cr) => StatBlock("CrGuide", null, ("cr", cr));

    // { classId, level, subclassId?, raceId?, abilityScores? }
    [HttpPost("drafts/class")]
    public Task<IActionResult> DraftByClass([FromBody] JsonObject body) => StatBlock("DraftNpcByClass", body);

    // { draft, npcId?, cardId? }: an NPC made as a character: what a new character is made of (POST /characters) and levels: [{ classId, choices }].
    // npcId: the NPC it is another level of, which keeps the class it has, hidden or deleted by its author since.
    [HttpPost("drafts/character")]
    public Task<IActionResult> DraftSheet([FromBody] DraftNpcSheetQuery query)
    {
        query.Locale = Locale;
        return HandleResponse(query);
    }

    // { draft, classId, choices, npcId?, cardId? }: what its next level asks.
    [HttpPost("drafts/character/level-options")]
    public Task<IActionResult> DraftSheetLevel([FromBody] GetNpcSheetLevelOptionsQuery query) => HandleResponse(query);

    // { cr?, role?, creatureType?, filled? }
    [HttpPost("drafts/random")]
    public Task<IActionResult> RollRandom([FromBody] JsonObject body) => StatBlock("RollRandomNpc", body);

    // { kind, source, search?, page?, pageSize?, forNpc? }: a list, but one read for the numbers of the NPC in the body.
    [HttpPost("parts")]
    public Task<IActionResult> ListParts([FromBody] JsonObject body) => StatBlock("ListNpcParts", body);

    [HttpGet("{id:guid}/similar")]
    public Task<IActionResult> Similar(Guid id) => StatBlock("SimilarNpc", null, ("npcId", id));

    // What the route says goes over what the body does.
    private Task<IActionResult> StatBlock(string method, JsonObject? body, params (string Name, JsonNode? Value)[] route)
    {
        body ??= new JsonObject();
        foreach (var (name, value) in route) body[name] = value;
        body["locale"] = Locale;
        return HandleResponse(new WorkshopBuilderRequest { Method = method, Body = JsonSerializer.SerializeToElement(body) });
    }

    // The NPC builder, two halves of one record: the bestiary stat block, or "as a character"
    // (race + class + level). The payload is the workshop's draft and the workshop validates it.
    [HttpPost("/workshop/npcs/bestiary")]
    public Task<IActionResult> CreateNpcBestiary([FromBody] JsonElement body)
        => HandleResponse(new WorkshopBuilderRequest { Method = "CreateNpcBestiary", Body = body });

    [HttpPost("/workshop/npcs/character")]
    public Task<IActionResult> CreateNpcCharacter([FromBody] JsonElement body)
        => HandleResponse(new WorkshopBuilderRequest { Method = "CreateNpcCharacter", Body = body });

    // A rolled draft for the same form: nothing is saved until the master sends it to one of the
    // two create routes above.
    [HttpPost("/workshop/npcs/draft")]
    public Task<IActionResult> RollNpcDraft(RollNpcDraftQuery query) => HandleResponse(query);

    [HttpGet("{id:guid}")]
    public Task<IActionResult> GetNpc(Guid id) => HandleResponse(new GetWorkshopNpcQuery { Id = id });

    [HttpPost("")]
    public Task<IActionResult> CreateNpc(CreateNpcCommand command) => HandleResponse(command);

    [HttpPut("{id:guid}")]
    public Task<IActionResult> UpdateNpc(Guid id, UpdateNpcDetailsCommand command)
    {
        command.NpcId = id;
        return HandleResponse(command);
    }

    [HttpPut("{id:guid}/abilities")]
    public Task<IActionResult> SetAbilityScores(Guid id, SetNpcAbilityScoresCommand command)
    {
        command.NpcId = id;
        return HandleResponse(command);
    }

    [HttpPut("{id:guid}/profile")]
    public Task<IActionResult> SetProfile(Guid id, SetNpcProfileCommand command)
    {
        command.NpcId = id;
        return HandleResponse(command);
    }

    // Multipart: "file" — the portrait; without one, "remove" = true takes it off.
    [HttpPut("{id:guid}/image")]
    public async Task<IActionResult> SetImage(Guid id, [FromForm] IFormFile? file, [FromForm] bool remove = false)
    {
        var (bytes, contentType, url) = await PictureAsync(file, "npc");
        if (remove && (bytes != null || url != null)) return BadRequest();
        return await HandleResponse(new SetNpcImageCommand { LibraryImageUrl = url, NpcId = id, Image = bytes, ImageContentType = contentType, RemoveImage = remove });
    }

    [HttpPost("{id:guid}/actions")]
    public Task<IActionResult> AddAction(Guid id, AddNpcActionCommand command)
    {
        command.NpcId = id;
        return HandleResponse(command);
    }

    [HttpPut("{id:guid}/actions/{actionId:guid}")]
    public Task<IActionResult> UpdateAction(Guid id, Guid actionId, AddNpcActionCommand command)
        => HandleResponse(new WorkshopBuilderRequest
        {
            Method = "UpdateNpcAction",
            Body = JsonSerializer.SerializeToElement(new
            {
                npcId = id, actionId, name = command.Name, description = command.Description,
                attackBonus = command.AttackBonus, damageDiceCount = command.DamageDiceCount,
                damageDiceType = command.DamageDiceType, damageType = command.DamageType,
                damageBonus = command.DamageBonus, reachFeet = command.ReachFeet, rangeFeet = command.RangeFeet,
                rangeLongFeet = command.RangeLongFeet,
            }),
        });

    [HttpDelete("{id:guid}/actions/{actionId:guid}")]
    public Task<IActionResult> RemoveAction(Guid id, Guid actionId)
        => HandleResponse(new RemoveNpcActionCommand { NpcId = id, ActionId = actionId });

    [HttpPost("{id:guid}/traits")]
    public Task<IActionResult> AddTrait(Guid id, AddNpcTraitCommand command)
    {
        command.NpcId = id;
        return HandleResponse(command);
    }

    [HttpPut("{id:guid}/traits/{traitId:guid}")]
    public Task<IActionResult> UpdateTrait(Guid id, Guid traitId, AddNpcTraitCommand command)
        => HandleResponse(new WorkshopBuilderRequest
        {
            Method = "UpdateNpcTrait",
            Body = JsonSerializer.SerializeToElement(new
            { npcId = id, traitId, name = command.Name, description = command.Description }),
        });

    [HttpDelete("{id:guid}/traits/{traitId:guid}")]
    public Task<IActionResult> RemoveTrait(Guid id, Guid traitId)
        => HandleResponse(new RemoveNpcTraitCommand { NpcId = id, TraitId = traitId });

    [HttpPut("{id:guid}/visibility")]
    public Task<IActionResult> SetVisibility(Guid id, SetNpcVisibilityCommand command)
    {
        command.NpcId = id;
        return HandleResponse(command);
    }

    [HttpDelete("{id:guid}")]
    public Task<IActionResult> DeleteNpc(Guid id) => HandleResponse(new DeleteNpcCommand { NpcId = id });
}
