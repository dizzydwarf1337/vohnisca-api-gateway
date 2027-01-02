using System.Text.Json;
using System.Text.Json.Nodes;
using Application.Commands.User.Workshop.ClassBuilder;
using Application.Core.ApiResponse;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using vohnisca_api_gateway.Core.Requests;

namespace vohnisca_api_gateway.Controllers.User.WorkshopService;

// The drawing of a world map, the workshop's (workspace/2026-12-31-map/05-contract.md §4.2, §8): bodies and answers are its own
// words and pass through. Every read is a GET: a preview may carry X-Preview-As on nothing else. What the campaigns tell its
// author of it (usage, pinned) is the campaign service's: CampaignMapController.
[Route("workshop/world-maps")]
public class WorldMapController : BaseController
{
    [HttpGet("")]
    public Task<IActionResult> List([FromQuery] string? scope, [FromQuery] string? search, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        => World("ListWorldMaps", null, ("scope", scope), ("search", search), ("locale", Locale), ("page", page), ("pageSize", pageSize));

    [HttpPost("")]
    public Task<IActionResult> Create([FromBody] JsonObject body) => World("CreateWorldMap", body);

    [HttpGet("{id:guid}")]
    public Task<IActionResult> Get(Guid id) => World("GetWorldMap", null, ("id", id));

    // What a small picture of the world is painted from.
    [HttpGet("{id:guid}/overview")]
    public Task<IActionResult> Overview(Guid id) => World("GetWorldMapOverview", null, ("id", id));

    [HttpDelete("{id:guid}")]
    public Task<IActionResult> Delete(Guid id) => World("DeleteWorldMap", null, ("id", id));

    [HttpGet("{id:guid}/chunks")]
    public Task<IActionResult> Chunks(Guid id, [FromQuery] Guid? layerId, [FromQuery] string? rect, [FromQuery] long? since)
        => WorldMapInput.TryRect(rect, out var chunks)
            ? World("GetWorldMapChunks", null, ("id", id), ("layerId", layerId), ("rect", chunks is null ? null : WorldMapInput.RectObject(chunks)), ("since", since))
            : Task.FromResult(Refused(Errors.MapRect));

    [HttpGet("{id:guid}/revision")]
    public Task<IActionResult> Revision(Guid id, [FromQuery] string? editorSession)
        => World("GetWorldMapRevision", null, ("id", id), ("editorSession", editorSession));

    [HttpPost("{id:guid}/changes")]
    public Task<IActionResult> Apply(Guid id, [FromBody] JsonObject body) => World("ApplyWorldMapChanges", body, ("id", id));

    // Multipart: "payload" { layerId, tiles: [{ z, x, y }] } and "files", one WebP for each tile and in the same order.
    [HttpPost("{id:guid}/tiles")]
    public async Task<IActionResult> AddTiles(Guid id, [FromForm] string? payload)
    {
        // No IFormFile here, so nothing turns a body of another type away before ReadFormAsync throws on it.
        if (!Request.HasFormContentType) return Refused(Errors.InvalidRequest.Saying("Send the tiles as multipart/form-data"));
        var form = await Request.ReadFormAsync(HttpContext.RequestAborted);
        var (body, refusal) = await WorldMapInput.TilesAsync(payload, form.Files.GetFiles("files"), HttpContext.RequestAborted);
        if (refusal is not null) return Refused(refusal);
        var result = await Send(Call("AddWorldMapTiles", body, ("id", id)));
        // The workshop refuses a tile it reads differently with a 400: the same refusal as here all the same.
        if (result.ErrorCode == Errors.WorldMapTile.Code) result.StatusCode = 422;
        return StatusCode(result.StatusCode, result);
    }

    [HttpPut("{id:guid}/visibility")]
    public Task<IActionResult> SetVisibility(Guid id, [FromBody] JsonObject body) => World("SetWorldMapVisibility", body, ("id", id));

    [HttpPost("{id:guid}/copy")]
    public Task<IActionResult> Copy(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonObject? body)
        => World("CopyWorldMap", body, ("id", id));

    [HttpGet("{id:guid}/versions")]
    public Task<IActionResult> Versions(Guid id) => World("ListWorldMapVersions", null, ("id", id));

    [HttpPost("{id:guid}/versions/{versionId:guid}/restore")]
    public Task<IActionResult> Restore(Guid id, Guid versionId) => World("RestoreWorldMapVersion", null, ("id", id), ("versionId", versionId));

    private Task<IActionResult> World(string method, JsonObject? body, params (string Name, JsonNode? Value)[] route)
        => HandleResponse(Call(method, body, route));

    // What the route says goes over what the body does; what isn't given isn't sent, so the workshop's defaults stand.
    private static WorkshopBuilderRequest Call(string method, JsonObject? body, params (string Name, JsonNode? Value)[] route)
    {
        body ??= new JsonObject();
        foreach (var (name, value) in route)
            if (value is not null) body[name] = value;
        return new WorkshopBuilderRequest { Method = method, Body = JsonSerializer.SerializeToElement(body) };
    }
}
