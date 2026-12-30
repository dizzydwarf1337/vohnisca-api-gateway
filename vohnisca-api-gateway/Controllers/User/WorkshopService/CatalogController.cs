using Application.Commands.User.Workshop.ClassBuilder;
using Application.Queries.User.Catalog.GetBackgroundById;
using Application.Queries.User.Catalog.GetCatalogNames;
using Application.Queries.User.Catalog.GetCatalogTexts;
using Application.Queries.User.Catalog.GetClassById;
using Application.Queries.User.Catalog.GetFeatureById;
using Application.Queries.User.Catalog.GetItemById;
using Application.Queries.User.Catalog.GetItemInfo;
using Application.Queries.User.Catalog.GetRaceById;
using Application.Queries.User.Catalog.GetSpellAutomationSchema;
using Application.Queries.User.Catalog.GetSpellById;
using Application.Queries.User.Catalog.GetSpellInfo;
using Application.Queries.User.Catalog.ListBackgrounds;
using Application.Queries.User.Catalog.ListClasses;
using Application.Queries.User.Catalog.ListFeatures;
using Application.Queries.User.Catalog.ListItems;
using Application.Queries.User.Catalog.ListRaces;
using Application.Queries.User.Catalog.ListSpells;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Application.Commands.User.Workshop.CreateItem;
using Application.Commands.User.Workshop.CreateSpell;
using Application.Commands.User.Workshop.DeleteItem;
using Application.Commands.User.Workshop.DeleteSpell;
using Application.Commands.User.Workshop.SetItemVisibility;
using Application.Commands.User.Workshop.SetSpellVisibility;
using Application.Commands.User.Workshop.UpdateItem;
using Application.Commands.User.Workshop.UpdateSpell;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Net.Http.Headers;

namespace vohnisca_api_gateway.Controllers.User.WorkshopService;

// The rules catalog, served by the workshop service: read by the character creator and the
// management screens; the users' own spells and items are made and changed here too.
// Spell and item details windows (/info) come from the character service (how a character
// has the spell).

[Route("workshop/catalog")]
public class CatalogNamesController : BaseController
{
    // The names change only with the workshop's release: the client keeps them and asks each time whether they are still the
    // same (a release may come any day), which costs it a 304. Kept nowhere here: only the workshop checks the token.
    [HttpGet("names")]
    public async Task<IActionResult> GetNames()
    {
        var result = await Send(new GetCatalogNamesQuery { Locale = Locale });
        if (!result.IsSuccess) return StatusCode(result.StatusCode, result);

        var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        foreach (var (key, name) in result.Value.Names.OrderBy(n => n.Key, StringComparer.Ordinal))
            hash.AppendData(Encoding.UTF8.GetBytes($"{key}\n{name}\n"));
        // Weak: compressed or not, it is the same answer.
        var tag = new EntityTagHeaderValue($"\"{result.Value.Locale}-{Convert.ToHexString(hash.GetHashAndReset(), 0, 16)}\"", isWeak: true);
        var headers = Response.GetTypedHeaders();
        headers.ETag = tag;
        headers.CacheControl = new CacheControlHeaderValue { Private = true, NoCache = true };
        return Request.GetTypedHeaders().IfNoneMatch.Any(t => t.Compare(tag, useStrongComparison: false))
            ? StatusCode(StatusCodes.Status304NotModified)
            : Ok(result);
    }

    // The translated descriptions of the records named by their catalogKey; the workshop takes 50 keys at most.
    [HttpGet("texts")]
    public Task<IActionResult> GetTexts([FromQuery] List<string> keys)
        => HandleResponse(new GetCatalogTextsQuery { Locale = Locale, Keys = keys });
}

[Route("races")]
public class RaceController : BaseController
{
    [HttpGet("")]
    public Task<IActionResult> ListRaces([FromQuery] int page = 1, [FromQuery] int pageSize = 100)
        => HandleResponse(new ListRacesQuery { Page = page, PageSize = pageSize });

    [HttpGet("{id:guid}")]
    public Task<IActionResult> GetRace(Guid id)
        => HandleResponse(new GetRaceByIdQuery { Id = id });
}

[Route("classes")]
public class ClassController : BaseController
{
    [HttpGet("")]
    public Task<IActionResult> ListClasses([FromQuery] int page = 1, [FromQuery] int pageSize = 100)
        => HandleResponse(new ListClassesQuery { Page = page, PageSize = pageSize });

    [HttpGet("{id:guid}")]
    public Task<IActionResult> GetClass(Guid id)
        => HandleResponse(new GetClassByIdQuery { Id = id });
}

[Route("backgrounds")]
public class BackgroundController : BaseController
{
    [HttpGet("")]
    public Task<IActionResult> ListBackgrounds([FromQuery] int page = 1, [FromQuery] int pageSize = 100)
        => HandleResponse(new ListBackgroundsQuery { Page = page, PageSize = pageSize });

    [HttpGet("{id:guid}")]
    public Task<IActionResult> GetBackground(Guid id)
        => HandleResponse(new GetBackgroundByIdQuery { Id = id });
}

[Route("features")]
public class FeatureController : BaseController
{
    [HttpGet("")]
    public Task<IActionResult> ListFeatures(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 100,
        [FromQuery] bool onlySelectableAsFeat = false)
        => HandleResponse(new ListFeaturesQuery
        { Page = page, PageSize = pageSize, OnlySelectableAsFeat = onlySelectableAsFeat });

    [HttpGet("{id:guid}")]
    public Task<IActionResult> GetFeature(Guid id)
        => HandleResponse(new GetFeatureByIdQuery { Id = id });
}

// User item types: the campaign's item card points at one of these (refId), and the "create a type"
// dialog on a campaign page is this same constructor. The prefix the campaign uses (/workshop/items) and
// the workshop screens' own (/items) are two templates of the same actions — no second implementation.
[Route("items")]
public class ItemController : BaseController
{
    // Multipart: "payload" carries the item JSON, "file" an optional icon.
    [HttpPost("")]
    [HttpPost("/workshop/items")]
    public async Task<IActionResult> CreateItem([FromForm] string payload, [FromForm] IFormFile? file)
    {
        if (WorkshopPayload.Read<CreateWorkshopItemCommand>(payload) is not { } command) return BadRequest();
        (command.Image, command.ImageContentType, command.LibraryImageUrl) = await PictureAsync(file, "item");
        return await HandleResponse(command);
    }

    [HttpPut("{id:guid}")]
    [HttpPut("/workshop/items/{id:guid}")]
    public async Task<IActionResult> UpdateItem(Guid id, [FromForm] string payload, [FromForm] IFormFile? file)
    {
        if (WorkshopPayload.Read<UpdateWorkshopItemCommand>(payload) is not { } command) return BadRequest();
        command.ItemId = id;
        (command.Image, command.ImageContentType, command.LibraryImageUrl) = await PictureAsync(file, "item");
        return await HandleResponse(command);
    }

    [HttpPut("{id:guid}/visibility")]
    public Task<IActionResult> SetItemVisibility(Guid id, SetWorkshopItemVisibilityCommand command)
    {
        command.ItemId = id;
        return HandleResponse(command);
    }

    [HttpDelete("{id:guid}")]
    public Task<IActionResult> DeleteItem(Guid id)
        => HandleResponse(new DeleteWorkshopItemCommand { ItemId = id });

    [HttpGet("")]
    [HttpGet("/workshop/items")]
    public Task<IActionResult> ListItems([FromQuery] int page = 1, [FromQuery] int pageSize = 100,
        [FromQuery] string? scope = null, [FromQuery] string? search = null,
        [FromQuery] string? match = null, [FromQuery] bool grouped = false, [FromQuery] string? familyKey = null,
        [FromQuery] string[]? categories = null, [FromQuery] string[]? rarities = null, [FromQuery] bool? requiresAttunement = null,
        [FromQuery] int? minValueInCopper = null, [FromQuery] int? maxValueInCopper = null, [FromQuery] string[]? labels = null)
        => HandleResponse(new ListItemsQuery
        {
            Page = page, PageSize = pageSize, Scope = scope, Search = search, Locale = Locale,
            Match = match, Grouped = grouped, FamilyKey = familyKey, Categories = categories, Rarities = rarities,
            RequiresAttunement = requiresAttunement, MinValueInCopper = minValueInCopper, MaxValueInCopper = maxValueInCopper, Labels = labels,
        });

    [HttpGet("{id:guid}")]
    [HttpGet("/workshop/items/{id:guid}")]
    public Task<IActionResult> GetItem(Guid id)
        => HandleResponse(new GetItemByIdQuery { Id = id });

    // What the item's form may offer; itemId: the one that is edited or copied.
    [HttpGet("options")]
    [HttpGet("/workshop/items/options")]
    public Task<IActionResult> GetItemOptions([FromQuery] Guid? itemId = null)
        => HandleResponse(new WorkshopBuilderRequest { Method = "GetItemOptions", Body = JsonSerializer.SerializeToElement(new { itemId }) });

    // What a party finds: rolled, not saved. The body is the workshop's (RollLoot).
    [HttpPost("loot")]
    [HttpPost("/workshop/items/loot")]
    public Task<IActionResult> RollLoot([FromBody] JsonElement body)
        => HandleResponse(new WorkshopBuilderRequest { Method = "RollLoot", Body = body });

    // The workshop's own shops, ready to be taken into a campaign. A filter that is not set is not sent: an empty one is refused.
    [HttpGet("/workshop/ready-shops")]
    public Task<IActionResult> ListReadyShops([FromQuery] string? kind, [FromQuery] string? settlement, [FromQuery] string? search, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        => HandleResponse(new WorkshopBuilderRequest
        {
            Method = "ListReadyShops",
            Body = JsonSerializer.SerializeToElement(new Dictionary<string, object?>
            {
                ["kind"] = kind, ["settlement"] = settlement, ["search"] = search, ["locale"] = Locale, ["page"] = page, ["pageSize"] = pageSize,
            }.Where(p => p.Value is not (null or "")).ToDictionary()),
        });

    [HttpGet("/workshop/ready-shops/{key}")]
    public Task<IActionResult> GetReadyShop(string key)
        => HandleResponse(new WorkshopBuilderRequest { Method = "GetReadyShop", Body = JsonSerializer.SerializeToElement(new { key, locale = Locale ?? "en" }) });

    // characterId: whose sheet it's opened from (what the character holds may be another user's own).
    [HttpGet("{id:guid}/info")]
    public Task<IActionResult> GetItemInfo(Guid id, [FromQuery] Guid? characterId = null)
        => HandleResponse(new GetItemInfoQuery { ItemId = id, CharacterId = characterId });

    // I-08: one instance's charges (a campaign card's), the registry's state.
    [HttpGet("/item-instances/{instanceId:guid}/charges")]
    public Task<IActionResult> GetInstanceCharges(Guid instanceId, [FromQuery] Guid itemId)
        => HandleResponse(new Application.Queries.User.Catalog.GetInstanceCharges.GetInstanceChargesQuery { InstanceId = instanceId, ItemId = itemId });
}

[Route("spells")]
public class SpellController : BaseController
{
    // Multipart: "payload" carries the spell JSON, "file" an optional icon.
    [HttpPost("")]
    public async Task<IActionResult> CreateSpell([FromForm] string payload, [FromForm] IFormFile? file)
    {
        if (WorkshopPayload.Read<CreateWorkshopSpellCommand>(payload) is not { } command) return BadRequest();
        (command.Image, command.ImageContentType, command.LibraryImageUrl) = await PictureAsync(file, "reference");
        return await HandleResponse(command);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateSpell(Guid id, [FromForm] string payload, [FromForm] IFormFile? file)
    {
        if (WorkshopPayload.Read<UpdateWorkshopSpellCommand>(payload) is not { } command) return BadRequest();
        command.SpellId = id;
        (command.Image, command.ImageContentType, command.LibraryImageUrl) = await PictureAsync(file, "reference");
        return await HandleResponse(command);
    }

    [HttpPut("{id:guid}/visibility")]
    public Task<IActionResult> SetSpellVisibility(Guid id, SetWorkshopSpellVisibilityCommand command)
    {
        command.SpellId = id;
        return HandleResponse(command);
    }

    [HttpDelete("{id:guid}")]
    public Task<IActionResult> DeleteSpell(Guid id)
        => HandleResponse(new DeleteWorkshopSpellCommand { SpellId = id });

    [HttpGet("")]
    public Task<IActionResult> ListSpells(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 100,
        [FromQuery] int? level = null,
        [FromQuery] int? maxLevel = null,
        [FromQuery] List<Guid>? classIds = null,
        [FromQuery] bool noReaction = false,
        [FromQuery] string? search = null,
        [FromQuery] string? scope = null)
        => HandleResponse(new ListSpellsQuery
        {
            Page = page, PageSize = pageSize, Level = level, MaxLevel = maxLevel, ClassIds = classIds, NoReaction = noReaction,
            Search = search, Scope = scope, Locale = Locale
        });

    // What a spell's automation and teleport are made of: the editor is built from it.
    [HttpGet("automation-schema")]
    public Task<IActionResult> GetSpellAutomationSchema() => HandleResponse(new GetSpellAutomationSchemaQuery());

    [HttpGet("{id:guid}")]
    public Task<IActionResult> GetSpell(Guid id)
        => HandleResponse(new GetSpellByIdQuery { Id = id });

    // characterId: whose sheet it's opened from (how the character has the spell).
    [HttpGet("{id:guid}/info")]
    public Task<IActionResult> GetSpellInfo(Guid id, [FromQuery] Guid? characterId = null)
        => HandleResponse(new GetSpellInfoQuery { SpellId = id, CharacterId = characterId });
}

// The JSON part of a multipart workshop request, and its optional icon.
internal static class WorkshopPayload
{
    // The services read a request of 64 levels, and this one goes inside it: deeper is refused here, not broken there.
    private static readonly JsonSerializerOptions Json = new() { PropertyNameCaseInsensitive = true, MaxDepth = 60 };

    public static T? Read<T>(string payload) where T : class
    {
        try
        {
            return JsonSerializer.Deserialize<T>(payload, Json);
        }
        catch (JsonException)
        {
            return null;
        }
    }
}
