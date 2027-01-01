using System.Text.Json;
using System.Text.Json.Nodes;
using Application.Commands.User.Campaign.Card.SaveCardStatBlock;
using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.Commands.User.Campaign.Card.CreateMapCard;

public class CreateMapCardCommandHandler(ICampaignRpcClient campaign, IWorkshopRpcClient workshop, ILogger<CreateMapCardCommandHandler> log)
    : IRequestHandler<CreateMapCardCommand, ApiResponse<JsonElement?>>
{
    private const int Tries = 3;

    // What the workshop's ledger tells of a world (its WorldMap entry's data): the campaign service reads nothing else of it.
    private static readonly string[] Passport = ["id", "ownerId", "name", "visibility", "minCol", "minRow", "cols", "rows", "state", "catalogKey"];

    public async Task<ApiResponse<JsonElement?>> Handle(CreateMapCardCommand request, CancellationToken cancellationToken)
    {
        var token = request.Token!;
        var isNew = request.NewWorld is { ValueKind: not (JsonValueKind.Null or JsonValueKind.Undefined) };
        if (isNew == request.WorldId.HasValue || isNew && request.NewWorld!.Value.ValueKind != JsonValueKind.Object)
            return ApiResponse<JsonElement?>.Failure(Errors.MapCardWorld, 422);
        if (!isNew) return Card(await Existing(request, request.WorldId!.Value, token));

        var made = await workshop.Builder("CreateWorldMap", request.NewWorld!.Value, token);
        if (!made.IsSuccess)
        {
            if (!made.Declined()) log.LogError("A world map for campaign {Campaign} may be left in the workshop: its answer was lost", request.CampaignId);
            return ApiResponse<JsonElement?>.From(made);
        }
        var map = made.Data.GetProperty("map");
        var worldId = map.GetProperty("id").GetGuid();

        var card = await Create(request, worldId, Entry(map), token);
        if (card.IsSuccess) return Card(card);
        // Refused, the card isn't there and the world is nobody's use; lost on the way, the card may well have it.
        if (card.Declined()) await Discard(worldId, token);
        else log.LogError("World map {World} made for campaign {Campaign} is left in the workshop: the campaign service doesn't answer", worldId, request.CampaignId);
        return ApiResponse<JsonElement?>.From(card);
    }

    // A world the campaign service hasn't heard of from the feed yet: its passport is sent along, as NpcSources.WithSource does
    // for an NPC. Only for the caller's own world: the campaign service takes the caller for the owner of the passport it keeps.
    private async Task<RpcResult<JsonElement>> Existing(CreateMapCardCommand request, Guid worldId, string token)
    {
        var card = await Create(request, worldId, null, token);
        if (!card.Is("card.source-not-synced")) return card;
        var world = await workshop.Builder("GetWorldMap", JsonSerializer.SerializeToElement(new { id = worldId }), token);
        if (!world.IsSuccess || !world.Data.TryGetProperty("isMine", out var mine) || mine.ValueKind != JsonValueKind.True) return card;
        return await Create(request, worldId, Entry(world.Data.GetProperty("map")), token);
    }

    private Task<RpcResult<JsonElement>> Create(CreateMapCardCommand request, Guid worldId, JsonElement? entry, string token)
    {
        var parameters = new Dictionary<string, object> { ["campaignId"] = request.CampaignId, ["worldId"] = worldId };
        if (request.Title is not null) parameters["title"] = request.Title;
        if (entry is not null) parameters["entry"] = entry.Value;
        return campaign.Item("CreateMapCard", parameters, token);
    }

    private static ApiResponse<JsonElement?> Card(RpcResult<JsonElement> result)
        => result.ToApiResponse(said => (JsonElement?)said.GetProperty("card"), "Error in CreateMapCard");

    // The workshop writes its enums in camelCase, the ledger (and the campaign service's check of the entry) in PascalCase.
    private static JsonElement Entry(JsonElement map)
    {
        var name = map.GetProperty("name").GetString();
        var visibility = map.GetProperty("visibility").GetString() is { Length: > 0 } v ? char.ToUpperInvariant(v[0]) + v[1..] : null;
        var data = new JsonObject();
        foreach (var field in Passport)
            data[field] = map.TryGetProperty(field, out var value) ? JsonNode.Parse(value.GetRawText()) : null;
        data["visibility"] = visibility;
        return JsonSerializer.SerializeToElement(new JsonObject { ["name"] = name, ["visibility"] = visibility, ["data"] = data });
    }

    private async Task Discard(Guid worldId, string token)
    {
        var body = JsonSerializer.SerializeToElement(new { id = worldId });
        for (var i = 0; i < Tries; i++)
        {
            var deleted = await workshop.Builder("DeleteWorldMap", body, token);
            if (deleted.IsSuccess || deleted.Is("world-map.not-found")) return;
        }
        log.LogError("World map {World} made for a card is left in the workshop: it could not be deleted", worldId);
    }
}
