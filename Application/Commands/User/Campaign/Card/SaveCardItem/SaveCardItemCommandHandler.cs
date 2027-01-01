using System.Security.Cryptography;
using System.Text.Json;
using Application.Commands.User.Campaign.Card.SaveCardStatBlock;
using Application.Commands.User.Workshop.CreateItem;
using Application.Commands.User.Workshop.DeleteItem;
using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.Commands.User.Campaign.Card.SaveCardItem;

// An item of one's own is changed in place, anybody else's becomes a copy the card moves to: the steps of SaveCardStatBlock, in the same order.
public class SaveCardItemCommandHandler(ICampaignRpcClient campaign, IWorkshopRpcClient workshop, ILogger<SaveCardItemCommandHandler> log)
    : IRequestHandler<SaveCardItemCommand, ApiResponse<SavedCardItem>>
{
    private const int Tries = 3;

    public async Task<ApiResponse<SavedCardItem>> Handle(SaveCardItemCommand request, CancellationToken cancellationToken)
    {
        var token = request.Token!;
        if (request.Item is null || request.Scope is not (null or "all" or "this")) return Refused(Errors.InvalidRequest, 422);

        var key = KeyOf(request);
        var asked = await campaign.GetItemCardSource(request.CardId, key, token);
        if (!asked.IsSuccess) return ApiResponse<SavedCardItem>.From(asked);
        var source = asked.Data!.Source;
        if (source.ItemId != request.ItemId) return source.Applied ? await Current(request) : Refused(Errors.ItemChanged, 409);

        ItemDetail? seen = null;
        if (source.ItemId is { } itemId)
        {
            var view = await workshop.GetItemById(itemId, token);
            if (!view.IsSuccess && !view.Is("item.not-found")) return ApiResponse<SavedCardItem>.From(view);
            seen = view.Data;
        }

        if (seen is { IsMine: true })
        {
            if (source.Cards > 1 && request.Scope is null) return Refused(Errors.ItemShared(source.Cards), 409);
            if (source.Cards <= 1 || request.Scope == "all") return await InPlace(request, seen.Id);
        }
        // The workshop doesn't compare the revision of what is copied.
        if (request.ExpectedRevision is { } expected && (seen is null ? source.Revision : seen.Revision) is { } revision && revision != expected)
            return Refused(Errors.ItemChanged, 409);
        return await Copied(request, source, seen, key);
    }

    private async Task<ApiResponse<SavedCardItem>> InPlace(SaveCardItemCommand request, Guid itemId)
    {
        request.Item.ItemId = itemId;
        request.Item.ExpectedRevision = request.ExpectedRevision;
        var saved = await workshop.UpdateItem(request.Item, request.Token!);
        return saved.IsSuccess ? await Current(request, false) : ApiResponse<SavedCardItem>.From(saved);
    }

    private async Task<ApiResponse<SavedCardItem>> Copied(SaveCardItemCommand request, ItemCardSourceData source, ItemDetail? seen, string key)
    {
        var token = request.Token!;
        // The two forms are one, but for what only a new item or only an old one has.
        var form = JsonSerializer.SerializeToElement(request.Item).Deserialize<CreateWorkshopItemCommand>()!;
        form.FromItemId = seen?.Id;
        form.IsTaken = seen is null && source.OwnerId is { } author && author != request.UserId;
        var made = await workshop.CreateItem(form, token);
        if (!made.IsSuccess) return ApiResponse<SavedCardItem>.From(made);
        var copyId = made.Data!.Id;

        // A copy is made with its source's picture.
        if (request.Item.RemoveImage && seen?.ImagePath is not null)
        {
            (request.Item.ItemId, request.Item.ExpectedRevision) = (copyId, null);
            var bared = await workshop.UpdateItem(request.Item, token);
            if (!bared.IsSuccess) return await Dropped(ApiResponse<SavedCardItem>.From(bared));
        }
        var read = await workshop.GetItemById(copyId, token);
        if (read.Data is not { } copy) return await Dropped(ApiResponse<SavedCardItem>.From(read));

        var revision = copy.Revision ?? 0;
        Task<RpcResult<CardResponse>> Link() => campaign.LinkItemCardSource(
            new(request.CardId, source.ItemId, key, seen?.CatalogKey is null ? null : seen.Name, copyId, revision, copy.Name), token);

        var linked = await Link();
        if (!linked.IsSuccess && !linked.Declined()) linked = await Link();
        if (linked.IsSuccess)
        {
            if (linked.Data!.Card.RefId == copyId.ToString()) return ApiResponse<SavedCardItem>.Success(new(linked.Data.Card, copyId, true, copy));
            // The same request, sent twice at once, has been here before.
            await Discard(request, copyId);
            return await Current(request);
        }

        // Linked or not, the answer was lost: deleted is only a copy the card can't take any more.
        var free = linked.Declined() ? true : await Abandoned(request.CardId, copyId, revision, token);
        if (free == false) return await Current(request);
        if (free is null) log.LogError("Item {Item} copied for card {Card} is left in the workshop: the campaign service doesn't answer", copyId, request.CardId);
        else await Discard(request, copyId);
        return ApiResponse<SavedCardItem>.From(linked);

        async Task<ApiResponse<SavedCardItem>> Dropped(ApiResponse<SavedCardItem> why)
        {
            await Discard(request, copyId);
            return why;
        }
    }

    private async Task Discard(SaveCardItemCommand request, Guid copyId)
    {
        for (var i = 0; i < Tries; i++)
        {
            var deleted = await workshop.DeleteItem(new DeleteWorkshopItemCommand { ItemId = copyId }, request.Token!);
            if (deleted.IsSuccess || deleted.Is("item.not-found")) return;
        }
        log.LogError("Item {Item} copied for card {Card} is left in the workshop: it could not be deleted", copyId, request.CardId);
    }

    // Null: the campaign service doesn't answer, so whether the card has the copy isn't known.
    private async Task<bool?> Abandoned(Guid cardId, Guid itemId, long revision, string token)
    {
        for (var i = 0; i < Tries; i++)
        {
            var said = await campaign.AbandonItemCopy(cardId, itemId, revision, token);
            if (said.IsSuccess) return !said.Data!.Linked;
        }
        return null;
    }

    // What the card is by now, whoever made it so.
    private async Task<ApiResponse<SavedCardItem>> Current(SaveCardItemCommand request, bool copied = true)
    {
        var card = await campaign.GetCampaignCard(request.CardId, request.Token!);
        if (!card.IsSuccess) return ApiResponse<SavedCardItem>.From(card);
        var item = Guid.TryParse(card.Data!.Card.RefId, out var id) ? (await workshop.GetItemById(id, request.Token!)).Data : null;
        return ApiResponse<SavedCardItem>.Success(new(card.Data.Card, item?.Id, copied, item));
    }

    // The same save sent again is known by what it says: its answer was lost, not its work.
    private static string KeyOf(SaveCardItemCommand request) => Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(
        new { request.UserId, request.ItemId, request.Scope, request.ExpectedRevision, request.Item })));

    private static ApiResponse<SavedCardItem> Refused(ApiError error, int status) => ApiResponse<SavedCardItem>.Failure(error, status);
}
