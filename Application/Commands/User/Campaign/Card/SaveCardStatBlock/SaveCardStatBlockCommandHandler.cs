using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.Commands.User.Campaign.Card.SaveCardStatBlock;

// № 7, 8: a creature of one's own is changed in place, anybody else's becomes a copy the card moves to. The creature and the card are in
// two services: the copy is made first, and one that no card took is deleted.
public class SaveCardStatBlockCommandHandler(
    ICampaignRpcClient campaign, IWorkshopRpcClient workshop, ILogger<SaveCardStatBlockCommandHandler> log)
    : IRequestHandler<SaveCardStatBlockCommand, ApiResponse<SavedCardStatBlock>>
{
    public async Task<ApiResponse<SavedCardStatBlock>> Handle(SaveCardStatBlockCommand request, CancellationToken cancellationToken)
    {
        var token = request.Token!;
        if (request.StatBlock.ValueKind != JsonValueKind.Object || request.Scope is not (null or "all" or "this"))
            return Refused(Errors.InvalidRequest, 422);

        var key = KeyOf(request);
        var asked = await campaign.GetNpcCardSource(request.CardId, true, false, key, token);
        if (!asked.IsSuccess) return ApiResponse<SavedCardStatBlock>.From(asked);
        var source = asked.Data!.Source;
        if (source.NpcId != request.NpcId)
            return source.Applied ? await Current(request) : Refused(Errors.NpcChanged, 409);

        NpcView? seen = null;
        if (source.NpcId is { } npcId)
        {
            var view = await workshop.Npc(npcId, request.Locale, token, request.CardId);
            if (!view.IsSuccess && !view.Is("npc.not-found")) return ApiResponse<SavedCardStatBlock>.From(view);
            seen = view.Data;
        }

        if (seen is { IsMine: true })
        {
            if (source.Cards > 1 && request.Scope is null) return Refused(Errors.SourceShared(source.Cards), 409);
            if (source.Cards <= 1 || request.Scope == "all") return await InPlace(request);
        }
        // The workshop doesn't compare the revision of what is copied.
        if (request.ExpectedRevision is { } expected && (seen is null ? source.Revision : seen.Revision) is { } revision && revision != expected)
            return Refused(Errors.NpcChanged, 409);
        return await Copied(request, source, seen, key);
    }

    private async Task<ApiResponse<SavedCardStatBlock>> InPlace(SaveCardStatBlockCommand request)
    {
        var saved = await workshop.Npc("SaveNpcStatBlock",
            new { npcId = request.NpcId, statBlock = request.StatBlock, expectedRevision = request.ExpectedRevision, locale = request.Locale }, request.Token!);
        if (saved.Data is not { } npc) return ApiResponse<SavedCardStatBlock>.From(saved);
        await campaign.Tell(npc, request.Token!);
        var card = await campaign.GetCampaignCard(request.CardId, request.Token!);
        return card.ToApiResponse(x => Saved(x.Card, npc, false), "Error saving the stat block");
    }

    private async Task<ApiResponse<SavedCardStatBlock>> Copied(SaveCardStatBlockCommand request, NpcCardSourceData source, NpcView? seen, string key)
    {
        var token = request.Token!;
        // Another author's that the workshop has no more: fromNpcId can't name it, and it is never to be published all the same.
        var isTaken = seen is null && source.OwnerId is { } author && author != request.UserId;
        var made = await workshop.Npc("SaveNpcStatBlock", new { fromNpcId = seen?.NpcId, isTaken, cardId = request.CardId, statBlock = request.StatBlock, locale = request.Locale }, token);
        if (made.Data is not { } copy) return ApiResponse<SavedCardStatBlock>.From(made);

        var (copyId, revision) = (copy.NpcId!.Value, copy.Revision ?? 0);
        Task<RpcResult<CardResponse>> Link() => campaign.LinkNpcCardSource(
            new(request.CardId, source.NpcId, key, seen?.CatalogKey is null ? null : seen.Name, copyId, revision, copy.StatBlock, copy.Computed), token);

        var linked = await Link();
        if (!linked.IsSuccess && !linked.Declined()) linked = await Link();
        if (linked.IsSuccess)
        {
            if (linked.Data!.Card.RefId == copyId.ToString()) return ApiResponse<SavedCardStatBlock>.Success(Saved(linked.Data.Card, copy, true));
            // The same request, sent twice at once, has been here before.
            await Discard(request, copyId);
            return await Current(request);
        }

        // Linked or not, the answer was lost: deleted is only a copy the card can't take any more.
        var free = linked.Declined() ? true : await campaign.Abandoned(request.CardId, copyId, revision, token);
        if (free == false) return await Current(request);
        if (free is null) log.LogError("NPC {Npc} copied for card {Card} is left in the workshop: the campaign service doesn't answer", copyId, request.CardId);
        else await Discard(request, copyId);
        return ApiResponse<SavedCardStatBlock>.From(linked);
    }

    private async Task Discard(SaveCardStatBlockCommand request, Guid copyId)
    {
        if (!await workshop.Discard(copyId, request.Token!))
            log.LogError("NPC {Npc} copied for card {Card} is left in the workshop: it could not be deleted", copyId, request.CardId);
    }

    // What the card is by now, whoever made it so.
    private async Task<ApiResponse<SavedCardStatBlock>> Current(SaveCardStatBlockCommand request)
    {
        var card = await campaign.GetCampaignCard(request.CardId, request.Token!);
        if (!card.IsSuccess) return ApiResponse<SavedCardStatBlock>.From(card);
        var npc = Guid.TryParse(card.Data!.Card.RefId, out var id) ? (await workshop.Npc(id, request.Locale, request.Token!, request.CardId)).Data : null;
        return ApiResponse<SavedCardStatBlock>.Success(npc is null
            ? new(card.Data.Card, null, true, null, null, null)
            : Saved(card.Data.Card, npc, true));
    }

    private static SavedCardStatBlock Saved(CampaignCardData card, NpcView npc, bool copied)
        => new(card, npc.NpcId, copied, npc.StatBlock, npc.Computed, npc.Revision);

    // The same save sent again is known by what it says: its answer was lost, not its work.
    private static string KeyOf(SaveCardStatBlockCommand request) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(
        $"{request.UserId}|{request.NpcId}|{request.Scope}|{request.ExpectedRevision}|{request.StatBlock.GetRawText()}")));

    private static ApiResponse<SavedCardStatBlock> Refused(ApiError error, int status) => ApiResponse<SavedCardStatBlock>.Failure(error, status);
}
