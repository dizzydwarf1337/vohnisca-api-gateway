using System.Text.Json;
using System.Text.Json.Nodes;
using Application.Commands.User.Campaign.Card.SaveCardStatBlock;
using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Session.PlaceWorkshopNpc;

public class PlaceWorkshopNpcCommandHandler : IRequestHandler<PlaceWorkshopNpcCommand, ApiResponse<SessionSceneData>>
{
    private readonly ISessionRpcClient _client;
    private readonly ICampaignRpcClient _campaign;
    private readonly IWorkshopRpcClient _workshop;

    public PlaceWorkshopNpcCommandHandler(ISessionRpcClient client, ICampaignRpcClient campaign, IWorkshopRpcClient workshop)
        => (_client, _campaign, _workshop) = (client, campaign, workshop);

    public async Task<ApiResponse<SessionSceneData>> Handle(PlaceWorkshopNpcCommand request, CancellationToken cancellationToken)
    {
        if (request.Fill is { Save: true } fill && await Kept(request, fill) is { } refused) return refused;
        var result = await _client.PlaceWorkshopNpc(request, request.Token!);
        return result.ToApiResponse(x => x, "Error placing the NPC");
    }

    // The numbers written into the user's own stat block, where it has none. Null: done, or it isn't theirs to change.
    private async Task<ApiResponse<SessionSceneData>?> Kept(PlaceWorkshopNpcCommand request, NpcFill fill)
    {
        var (token, npcId) = (request.Token!, request.NpcId);
        if (request.CardId is { } cardId)
        {
            var asked = await _campaign.GetNpcCardSource(cardId, false, false, null, token);
            if (!asked.IsSuccess) return ApiResponse<SessionSceneData>.From(asked);
            if (asked.Data!.Source.NpcId is not { } source) return null;
            npcId = source;
        }

        for (var again = false; ; again = true)
        {
            var view = await _workshop.Npc(npcId, null, token);
            // The table asks for a co-master's creature as its owner, and tells if there is none.
            if (view.Is("npc.not-found")) return null;
            if (view.Data is not { } npc) return ApiResponse<SessionSceneData>.From(view);
            if (!npc.IsMine) return null;

            var document = JsonNode.Parse(npc.StatBlock.GetRawText())!.AsObject();
            var given = new (string Field, int? Value)[] { ("maxHitPoints", fill.MaxHitPoints), ("armorClass", fill.ArmorClass) }
                .Where(n => n.Value is not null && npc.Missing.Contains(n.Field)).ToList();
            if (given.Count == 0) return null;
            foreach (var (field, value) in given) document[field] = value;

            var saved = await _workshop.Npc("SaveNpcStatBlock", new { npcId, statBlock = document, expectedRevision = npc.Revision }, token);
            if (saved.Data is { } kept)
            {
                await _campaign.Tell(kept, token);
                return null;
            }
            if (again || !saved.Is("npc.changed")) return ApiResponse<SessionSceneData>.From(saved);
        }
    }
}
