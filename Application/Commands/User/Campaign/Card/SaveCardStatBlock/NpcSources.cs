using System.Text.Json;
using Application.Commands.User.Workshop.DeleteNpc;
using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;

namespace Application.Commands.User.Campaign.Card.SaveCardStatBlock;

// The workshop's answer about a creature: the document a form edits, and what is counted of it.
public sealed record NpcView(Guid? NpcId, bool IsMine, string? CatalogKey, JsonElement StatBlock, JsonElement Computed, long? Revision, JsonElement? Classes = null)
{
    public string Name => StatBlock.GetProperty("name").GetString() ?? "";

    public IReadOnlyList<string> Missing => Computed.TryGetProperty("missing", out var list) && list.ValueKind == JsonValueKind.Array
        ? list.EnumerateArray().Select(m => m.GetString()!).ToList() : [];
}

// The steps of an NPC kept in two services: the workshop has the creature, the campaign its cards and a copy of it for them.
public static class NpcSources
{
    private const int Tries = 3;

    public static bool Is<T>(this RpcResult<T> result, string code) => !result.IsSuccess && result.Error?.Code == code;

    // Refused for a reason, not lost on the way: nothing has been done.
    public static bool Declined<T>(this RpcResult<T> result) => !result.IsSuccess && result.StatusCode < 500;

    // cardId: the card another master's creature is read through; the workshop asks the campaign itself.
    public static Task<RpcResult<NpcView>> Npc(this IWorkshopRpcClient workshop, Guid npcId, string? locale, string token, Guid? cardId = null)
        => workshop.Npc("GetNpcStatBlock", new { npcId, cardId, locale }, token);

    public static async Task<RpcResult<NpcView>> Npc(this IWorkshopRpcClient workshop, string method, object request, string token)
    {
        var said = await workshop.Builder(method, JsonSerializer.SerializeToElement(request, JsonSerializerOptions.Web), token);
        return said.IsSuccess
            ? RpcResult<NpcView>.Success(said.Data.Deserialize<NpcView>(JsonSerializerOptions.Web)!)
            : RpcResult<NpcView>.Failure(said.Error, said.StatusCode);
    }

    // The cards show it now, not once the workshop's message arrives. Failed: the message still comes.
    public static async Task Tell(this ICampaignRpcClient campaign, NpcView npc, string token)
    {
        if (npc is { IsMine: true, NpcId: { } id, Revision: { } revision })
            await campaign.StoreNpcSource(id, revision, npc.StatBlock, npc.Computed, token);
    }

    // A creature just made isn't in the campaign's copy of the workshop yet: it is told of it, and asked again.
    public static async Task<RpcResult<CardResponse>> WithSource(this ICampaignRpcClient campaign, IWorkshopRpcClient workshop,
        Guid? refId, string token, Func<Task<RpcResult<CardResponse>>> ask)
    {
        var result = await ask();
        if (refId is not { } id || !result.Is("card.source-not-synced")) return result;
        var npc = await workshop.Npc(id, null, token);
        if (npc.Data is not { IsMine: true } mine) return result;
        await campaign.Tell(mine, token);
        return await ask();
    }

    public static async Task<bool> Discard(this IWorkshopRpcClient workshop, Guid npcId, string token)
    {
        for (var i = 0; i < Tries; i++)
        {
            var deleted = await workshop.DeleteNpc(new DeleteNpcCommand { NpcId = npcId }, token);
            if (deleted.IsSuccess || deleted.Is("npc.not-found")) return true;
        }
        return false;
    }

    // Null: the campaign service doesn't answer, so whether the card has the copy isn't known.
    public static async Task<bool?> Abandoned(this ICampaignRpcClient campaign, Guid cardId, Guid npcId, long revision, string token)
    {
        for (var i = 0; i < Tries; i++)
        {
            var said = await campaign.AbandonNpcCopy(cardId, npcId, revision, token);
            if (said.IsSuccess) return !said.Data!.Linked;
        }
        return null;
    }
}
