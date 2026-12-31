using System.Text.Json;
using Application.Commands.User.Campaign.Card.CreateMapCard;
using Application.Core.ApiResponse;
using Microsoft.AspNetCore.Mvc;
using vohnisca_api_gateway.Core.Requests;

namespace vohnisca_api_gateway.Controllers.User.CampaignService;

// A campaign's world map (workspace/2026-12-31-map/05-contract.md §5.3, §8): the campaign service projects the world and its own
// layer for each reader, so every read is a GET and a preview (X-Preview-As) reads what the player would.
[Route("campaign-map-cards/{cardId:guid}")]
public class CampaignMapController : CampaignPassController
{
    public record ApplyBody(JsonElement? Ops, string? EditorSession);
    public record SeenBody(List<Guid>? ObjectIds);

    [HttpPost("/campaigns/{campaignId:guid}/map-cards")]
    public Task<IActionResult> Create(Guid campaignId, CreateMapCardCommand command)
    {
        command.CampaignId = campaignId;
        return HandleResponse(command);
    }

    [HttpGet("")]
    public Task<IActionResult> Map(Guid cardId) => Send("GetCampaignMap", null, null, ("cardId", cardId));

    [HttpGet("revision")]
    public Task<IActionResult> Revision(Guid cardId, [FromQuery] string? editorSession)
        => Send("GetCampaignMapRevision", null, null, ("cardId", cardId), ("editorSession", editorSession));

    [HttpGet("changes")]
    public Task<IActionResult> Changes(Guid cardId, [FromQuery] long? world, [FromQuery] long? layer, [FromQuery] string? visibleKey)
        => Send("GetCampaignMapChanges", null, null, ("cardId", cardId), ("since", new { world, layer }), ("visibleKey", visibleKey));

    // layerId: a layer of the world, or "fog" for the card's own fog.
    [HttpGet("chunks")]
    public Task<IActionResult> Chunks(Guid cardId, [FromQuery] string? layerId, [FromQuery] string? rect, [FromQuery] long? since)
        => WorldMapInput.TryRect(rect, out var chunks)
            ? Send("GetCampaignMapChunks", null, null, ("cardId", cardId), ("layerId", layerId), ("rect", chunks), ("since", since))
            : Task.FromResult(Refused(Errors.MapRect));

    [HttpPost("changes")]
    public Task<IActionResult> Apply(Guid cardId, ApplyBody body)
        => Send("ApplyCampaignMapChanges", null, null, ("cardId", cardId), ("ops", body.Ops), ("editorSession", body.EditorSession));

    [HttpPost("seen")]
    public Task<IActionResult> Seen(Guid cardId, SeenBody body)
        => Send("MarkMapObjectsSeen", null, null, ("cardId", cardId), ("objectIds", body.ObjectIds));

    [HttpGet("/campaigns/{campaignId:guid}/map-places")]
    public Task<IActionResult> Places(Guid campaignId, [FromQuery] string? targetType, [FromQuery] Guid? targetId)
        => Send("FindOnMap", null, null, ("campaignId", campaignId), ("targetType", targetType), ("targetId", targetId));

    [HttpGet("/campaigns/{campaignId:guid}/map-objects")]
    public Task<IActionResult> Objects(Guid campaignId, [FromQuery] string? query, [FromQuery] int? limit)
        => Send("SearchMapObjects", null, null, ("campaignId", campaignId), ("query", query), ("limit", limit));

    // refs: "cardId:objectId,…". The RPC client keeps property names as written, hence camelCase here.
    [HttpGet("/campaigns/{campaignId:guid}/map-objects/resolve")]
    public Task<IActionResult> Resolve(Guid campaignId, [FromQuery] string? refs)
        => WorldMapInput.TryRefs(refs, out var pairs)
            ? Send("ResolveMapObjects", null, null, ("campaignId", campaignId), ("refs", pairs?.Select(r => new { cardId = r.CardId, objectId = r.ObjectId }).ToList()))
            : Task.FromResult(Refused(Errors.MapObjectRefs));

    // Only to the world's author: in how many campaigns it is, and which of its objects a campaign has tied to something.
    [HttpGet("/workshop/world-maps/{worldId:guid}/usage")]
    public Task<IActionResult> Usage(Guid worldId) => Send("GetWorldMapUsage", null, null, ("worldId", worldId));

    [HttpGet("/workshop/world-maps/{worldId:guid}/pinned")]
    public Task<IActionResult> Pinned(Guid worldId) => Send("GetWorldMapPinnedObjects", null, null, ("worldId", worldId));
}
