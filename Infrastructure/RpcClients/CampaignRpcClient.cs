using System.Text.Json;
using Application.Core.Localization;
using Application.Core.Requests;
using Application.Core.Responses;
using Application.Interfaces.RpcClients;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

namespace Infrastructure.RpcClients;

public class CampaignRpcClient : LaravelRpcClient, ICampaignRpcClient
{
    private readonly IHttpContextAccessor _http;
    private readonly IWorkshopRpcClient _workshop;

    // A person's words are handed on as they came: an option of a poll may well be a date.
    protected override Newtonsoft.Json.DateParseHandling Dates => Newtonsoft.Json.DateParseHandling.None;

    public CampaignRpcClient(IConfiguration configuration, IHttpContextAccessor http, IWorkshopRpcClient workshop)
        : base(configuration["RpcServices:CampaignService"] ?? throw new Exception("CampaignService URI not set"))
    {
        _http = http;
        _workshop = workshop;
    }

    // Here and not in the handlers: a card is in the answers of actions too, and one forgotten would tell a player what is hidden.
    protected override async Task Received(Newtonsoft.Json.Linq.JToken result, string? token)
    {
        var described = CardDescriptions.TakeKeys(result);
        if (described.Count > 0 && token is not null && _http.HttpContext?.Request.Query["locale"] is [var asked]
            && SupportedLocale.Of(asked) is { } locale and not SupportedLocale.En)
            await CardDescriptions.Translate(described, locale, _workshop, Logger, token);
    }

    // Stage 10.5: a browser's read in a preview goes on with whom it is read as; the campaign service decides
    // whether the caller may. Only a GET carries it (Program refuses the header on any other method).
    private Dictionary<string, string>? PreviewHeaders()
    {
        var request = _http.HttpContext?.Request;
        if (request is null || !HttpMethods.IsGet(request.Method)) return null;
        var headers = new Dictionary<string, string>();
        foreach (var name in new[] { "X-Preview-As", "X-Preview-Campaign" })
            if (request.Headers.TryGetValue(name, out var value) && value.Count == 1) headers[name] = value.ToString();
        return headers.Count == 0 ? null : headers;
    }

    private async Task<RpcResult<T>> Send<T>(string method, Dictionary<string, object>? parameters, string token)
    {
        var result = await SendRpcRequest<T>(method, parameters, token: token, headers: PreviewHeaders());
        if (!result.IsSuccess)
            return RpcResult<T>.Failure(result.Error, ToHttpStatus(result));
        return result;
    }

    private static int ToHttpStatus<T>(RpcResult<T> refused) => refused.StatusCode switch
    {
        _ when IsNotFound(refused) => 404,
        // The token has run out or is not one to believe. The site renews it on 401 and on nothing else.
        -32000 => 401,
        -32001 => 409,
        -32002 => 403,
        -32009 => 409,
        -32003 => 404,
        -32004 => 404,
        -32006 => 404,
        -32602 => 422,
        -32601 => 404,
        _ => 500
    };

    public Task<RpcResult<CampaignResponse>> CreateCampaign(string title, string? description, string token, string? stashTitle = null)
    {
        var p = new Dictionary<string, object> { { "title", title } };
        if (description != null) p["description"] = description;
        if (stashTitle != null) p["stashTitle"] = stashTitle;
        return Send<CampaignResponse>("CreateCampaign", p, token);
    }

    public Task<RpcResult<CampaignResponse>> GetCampaign(Guid campaignId, string token)
        => Send<CampaignResponse>("GetCampaign", new() { { "campaignId", campaignId } }, token);

    public Task<RpcResult<CampaignResponse>> CopyCampaign(Guid campaignId, string key, CampaignThings things, string token)
        => Send<CampaignResponse>("CopyCampaign", With(things, ("campaignId", campaignId), ("key", key)), token);

    public Task<RpcResult<JsonElement>> PublishCampaign(Guid campaignId, Guid version, CampaignThings things, string token)
        => Send<JsonElement>("PublishCampaign", With(things, ("campaignId", campaignId), ("isPublished", true), ("version", version), ("shelf", things.Shelf)), token);

    // The names of the pairs are Laravel's, camelCase; a record would go by its own.
    private static Dictionary<string, object> With(CampaignThings things, params (string Name, object? Value)[] more) => Named(new()
    {
        ["copies"] = (things.Copies ?? []).Select(c => new { kind = c.Kind, from = c.From, to = c.To }).ToArray(),
        ["levels"] = (things.Levels ?? []).Select(l => new { from = l.From, to = l.To }).ToArray(),
        ["worlds"] = (things.Worlds ?? []).Select(w => new { from = w.From, to = w.To, layers = w.Layers, objects = w.Objects }).ToArray(),
    }, more);

    public Task<RpcResult<CampaignResponse>> UpdateCampaign(Guid campaignId, string title, string? description, string token, string? status = null)
    {
        var p = new Dictionary<string, object> { { "campaignId", campaignId }, { "title", title } };
        if (description != null) p["description"] = description;
        if (status != null) p["status"] = status;
        return Send<CampaignResponse>("UpdateCampaign", p, token);
    }

    public Task<RpcResult<DefaultRpcResponse>> DeleteCampaign(Guid campaignId, string token)
        => Send<DefaultRpcResponse>("DeleteCampaign", new() { { "campaignId", campaignId } }, token);

    public Task<RpcResult<PaginationResponse<CampaignData>>> ListMyCampaigns(PaginationSpecification pagination, SortingSpecification sorting, IFilterSpecification filters, string token)
    {
        var p = new Dictionary<string, object>
        {
            { "page", pagination.Page },
            { "pageSize", pagination.PageSize },
            { "sortDir", sorting.SortDir }
        };
        if (sorting.SortBy != null) p["sortBy"] = sorting.SortBy;
        foreach (var (key, value) in filters.ToParameters())
            p[key] = value;
        return Send<PaginationResponse<CampaignData>>("ListMyCampaigns", p, token);
    }

    public Task<RpcResult<DefaultRpcResponse>> AddMember(Guid campaignId, Guid targetUserId, string role, string token, string? template = null)
        => Send<DefaultRpcResponse>("AddMember", Named(new() { { "campaignId", campaignId }, { "targetUserId", targetUserId }, { "role", role } }, ("template", template)), token);

    public Task<RpcResult<DefaultRpcResponse>> RemoveMember(Guid campaignId, Guid targetUserId, string token)
        => Send<DefaultRpcResponse>("RemoveMember", new() { { "campaignId", campaignId }, { "targetUserId", targetUserId } }, token);

    public Task<RpcResult<DefaultRpcResponse>> UpdateMemberRole(Guid campaignId, Guid targetUserId, string role, string token, string? template = null)
        => Send<DefaultRpcResponse>("UpdateMemberRole", Named(new() { { "campaignId", campaignId }, { "targetUserId", targetUserId }, { "role", role } }, ("template", template)), token);

    public async Task<RpcResult<InvitationPreviewResponse>> PreviewInvitation(string key)
    {
        var result = await SendRpcRequest<InvitationPreviewResponse>("PreviewInvitation", new() { { "key", key } }, route: "invitation-preview");
        return result.IsSuccess ? result : RpcResult<InvitationPreviewResponse>.Failure(result.Error, ToHttpStatus(result));
    }

    public Task<RpcResult<MembersResponse>> ListMembers(Guid campaignId, string token)
        => Send<MembersResponse>("ListMembers", new() { { "campaignId", campaignId } }, token);

    public Task<RpcResult<ChapterResponse>> CreateChapter(Guid campaignId, Guid? parentId, string title, string? content, string? contentFormat, string token)
    {
        var p = new Dictionary<string, object> { { "campaignId", campaignId }, { "title", title } };
        if (parentId != null) p["parentId"] = parentId;
        if (content != null) p["content"] = content;
        if (contentFormat != null) p["contentFormat"] = contentFormat;
        return Send<ChapterResponse>("CreateChapter", p, token);
    }

    public Task<RpcResult<ChapterResponse>> GetChapter(Guid chapterId, string token)
        => Send<ChapterResponse>("GetChapter", new() { { "chapterId", chapterId } }, token);

    public Task<RpcResult<ChapterResponse>> UpdateChapter(Guid chapterId, string title, string? content, string? contentFormat, int? expectedRevision, Guid? lockToken, string token)
    {
        var p = new Dictionary<string, object> { { "chapterId", chapterId }, { "title", title } };
        if (content != null) p["content"] = content;
        if (contentFormat != null) p["contentFormat"] = contentFormat;
        if (expectedRevision != null) p["expectedRevision"] = expectedRevision;
        if (lockToken != null) p["lockToken"] = lockToken;
        return Send<ChapterResponse>("UpdateChapter", p, token);
    }

    public Task<RpcResult<JsonElement>> DeleteChapter(Guid chapterId, bool withCards, string token)
        => Send<JsonElement>("DeleteChapter", new() { { "chapterId", chapterId }, { "withCards", withCards } }, token);

    public Task<RpcResult<JsonElement>> GetChapterMaterials(Guid chapterId, string token)
        => Send<JsonElement>("GetChapterMaterials", new() { { "chapterId", chapterId } }, token);

    public Task<RpcResult<JsonElement>> AcquireChapterLock(Guid chapterId, Guid? lockToken, bool takeOver, string token)
    {
        var p = new Dictionary<string, object> { { "chapterId", chapterId }, { "takeOver", takeOver } };
        if (lockToken != null) p["token"] = lockToken;
        return Send<JsonElement>("AcquireChapterLock", p, token);
    }

    public Task<RpcResult<JsonElement>> ReleaseChapterLock(Guid chapterId, Guid lockToken, string token)
        => Send<JsonElement>("ReleaseChapterLock", new() { { "chapterId", chapterId }, { "token", lockToken } }, token);

    public Task<RpcResult<JsonElement>> ListTrash(Guid campaignId, string token)
        => Send<JsonElement>("ListTrash", new() { { "campaignId", campaignId } }, token);

    public Task<RpcResult<JsonElement>> RestoreFromTrash(Guid campaignId, Guid deletionId, string token)
        => Send<JsonElement>("RestoreFromTrash", new() { { "campaignId", campaignId }, { "deletionId", deletionId } }, token);

    public Task<RpcResult<DefaultRpcResponse>> MoveChapter(Guid chapterId, Guid? newParentId, string token)
    {
        var p = new Dictionary<string, object> { { "chapterId", chapterId } };
        if (newParentId != null) p["newParentId"] = newParentId;
        return Send<DefaultRpcResponse>("MoveChapter", p, token);
    }

    public Task<RpcResult<DefaultRpcResponse>> ReorderChapters(Guid campaignId, Guid? parentId, List<string> orderedIds, string token)
    {
        var p = new Dictionary<string, object> { { "campaignId", campaignId }, { "orderedIds", orderedIds } };
        if (parentId != null) p["parentId"] = parentId;
        return Send<DefaultRpcResponse>("ReorderChapters", p, token);
    }

    public Task<RpcResult<ChapterResponse>> SetChapterVisibility(Guid chapterId, bool isVisibleToAll, string token)
        => Send<ChapterResponse>("SetChapterVisibility", new() { { "chapterId", chapterId }, { "isVisibleToAll", isVisibleToAll } }, token);

    public Task<RpcResult<DefaultRpcResponse>> GrantChapterAccess(Guid chapterId, Guid[] targetUserIds, string token)
        => Send<DefaultRpcResponse>("GrantChapterAccess", new() { { "chapterId", chapterId }, { "targetUserIds", targetUserIds } }, token);

    public Task<RpcResult<DefaultRpcResponse>> RevokeChapterAccess(Guid chapterId, Guid[] targetUserIds, string token)
        => Send<DefaultRpcResponse>("RevokeChapterAccess", new() { { "chapterId", chapterId }, { "targetUserIds", targetUserIds } }, token);

    public Task<RpcResult<DefaultRpcResponse>> SetCurrentChapter(Guid campaignId, Guid chapterId, string token)
        => Send<DefaultRpcResponse>("SetCurrentChapter", new() { { "campaignId", campaignId }, { "chapterId", chapterId } }, token);

    public Task<RpcResult<ChaptersResponse>> ListCampaignChapters(Guid campaignId, string token)
        => Send<ChaptersResponse>("ListCampaignChapters", new() { { "campaignId", campaignId } }, token);

    public Task<RpcResult<NoteResponse>> CreateNote(Guid? chapterId, Guid? campaignId, string title, string? content, string? contentFormat, string token)
    {
        var p = new Dictionary<string, object> { { "title", title } };
        if (chapterId != null) p["chapterId"] = chapterId;
        if (campaignId != null) p["campaignId"] = campaignId;
        if (content != null) p["content"] = content;
        if (contentFormat != null) p["contentFormat"] = contentFormat;
        return Send<NoteResponse>("CreateNote", p, token);
    }

    public Task<RpcResult<NoteResponse>> GetNote(Guid noteId, string token)
        => Send<NoteResponse>("GetNote", new() { { "noteId", noteId } }, token);

    public Task<RpcResult<NoteResponse>> UpdateNote(Guid noteId, string title, string? content, string? contentFormat, string token)
    {
        var p = new Dictionary<string, object> { { "noteId", noteId }, { "title", title } };
        if (content != null) p["content"] = content;
        if (contentFormat != null) p["contentFormat"] = contentFormat;
        return Send<NoteResponse>("UpdateNote", p, token);
    }

    public Task<RpcResult<DefaultRpcResponse>> DeleteNote(Guid noteId, string token)
        => Send<DefaultRpcResponse>("DeleteNote", new() { { "noteId", noteId } }, token);

    public Task<RpcResult<NotesResponse>> ListChapterNotes(Guid chapterId, string token)
        => Send<NotesResponse>("ListChapterNotes", new() { { "chapterId", chapterId } }, token);

    public Task<RpcResult<DefaultRpcResponse>> ReorderNotes(Guid chapterId, List<string> orderedIds, string token)
        => Send<DefaultRpcResponse>("ReorderNotes", new() { { "chapterId", chapterId }, { "orderedIds", orderedIds } }, token);

    public Task<RpcResult<NoteResponse>> SetNoteVisibility(Guid noteId, bool isPublic, string token)
        => Send<NoteResponse>("SetNoteVisibility", new() { { "noteId", noteId }, { "isPublic", isPublic } }, token);

    public Task<RpcResult<DefaultRpcResponse>> GrantNoteAccess(Guid noteId, Guid targetUserId, string token)
        => Send<DefaultRpcResponse>("GrantNoteAccess", new() { { "noteId", noteId }, { "targetUserId", targetUserId } }, token);

    public Task<RpcResult<DefaultRpcResponse>> RevokeNoteAccess(Guid noteId, Guid targetUserId, string token)
        => Send<DefaultRpcResponse>("RevokeNoteAccess", new() { { "noteId", noteId }, { "targetUserId", targetUserId } }, token);

    public Task<RpcResult<NoteResponse>> SetNoteColor(Guid noteId, string? backgroundColor, string token)
    {
        var p = new Dictionary<string, object> { { "noteId", noteId } };
        if (backgroundColor != null) p["backgroundColor"] = backgroundColor;
        return Send<NoteResponse>("SetNoteColor", p, token);
    }

    public Task<RpcResult<CardsResponse>> ListCampaignCards(Guid campaignId, string? kind, Guid? chapterId, bool allChapters, int page, int pageSize, string token, Dictionary<string, object>? filters = null)
    {
        var p = new Dictionary<string, object>
        {
            { "campaignId", campaignId },
            { "page", page },
            { "pageSize", pageSize },
        };
        if (kind != null) p["kind"] = kind;
        // A chapterId left out asks for every card of the campaign; a chapterId sent as null asks for
        // the campaign's own cards (the ones filed under no chapter).
        if (!allChapters) p["chapterId"] = chapterId!;
        if (filters is { Count: > 0 }) p["filters"] = filters;
        return Send<CardsResponse>("ListCampaignCards", p, token);
    }

    public Task<RpcResult<CardResponse>> GetCampaignCard(Guid cardId, string token)
        => Send<CardResponse>("GetCampaignCard", new() { { "cardId", cardId } }, token);

    public Task<RpcResult<CardResponse>> CreateNpcCard(Guid campaignId, Guid? chapterId, Guid? refId, string title, string? content, string? contentFormat, Guid? imageId, string token, bool isPublic, string? gmNote)
    {
        var p = new Dictionary<string, object>
        {
            { "campaignId", campaignId },
            { "title", title },
            { "isPublic", isPublic },
        };
        if (refId != null) p["refId"] = refId;
        if (chapterId != null) p["chapterId"] = chapterId;
        if (content != null) p["content"] = content;
        if (contentFormat != null) p["contentFormat"] = contentFormat;
        if (imageId != null) p["imageId"] = imageId;
        if (gmNote != null) p["gmNote"] = gmNote;
        return Send<CardResponse>("CreateNpcCard", p, token);
    }

    public Task<RpcResult<NpcCardSourceResponse>> GetNpcCardSource(Guid cardId, bool forEdit, bool withStatBlock, string? requestKey, string token)
    {
        var p = new Dictionary<string, object> { { "cardId", cardId }, { "forEdit", forEdit }, { "withStatBlock", withStatBlock } };
        if (requestKey != null) p["requestKey"] = requestKey;
        return Send<NpcCardSourceResponse>("GetNpcCardSource", p, token);
    }

    public Task<RpcResult<CardResponse>> LinkNpcCardSource(NpcCardLink link, string token)
    {
        var p = new Dictionary<string, object>
        {
            { "cardId", link.CardId }, { "requestKey", link.RequestKey }, { "npcId", link.NpcId }, { "revision", link.Revision },
            { "statBlock", link.StatBlock }, { "computed", link.Computed },
        };
        if (link.FromNpcId != null) p["fromNpcId"] = link.FromNpcId;
        if (link.FromName != null) p["fromName"] = link.FromName;
        return Send<CardResponse>("LinkNpcCardSource", p, token);
    }

    public Task<RpcResult<NpcCopyAbandoned>> AbandonNpcCopy(Guid cardId, Guid npcId, long revision, string token)
        => Send<NpcCopyAbandoned>("AbandonNpcCopy", new() { { "cardId", cardId }, { "npcId", npcId }, { "revision", revision } }, token);

    public Task<RpcResult<DefaultRpcResponse>> StoreNpcSource(Guid npcId, long revision, JsonElement statBlock, JsonElement computed, string token)
        => Send<DefaultRpcResponse>("StoreNpcSource", new() { { "npcId", npcId }, { "revision", revision }, { "statBlock", statBlock }, { "computed", computed } }, token);

    public Task<RpcResult<JsonElement>> ListSourceUses(Guid refId, string token)
        => Send<JsonElement>("ListSourceUses", new() { { "refId", refId } }, token);

    public Task<RpcResult<CardsResponse>> ListItemCards(Guid campaignId, Guid? chapterId, Guid? containerId, int page, int pageSize, string token)
    {
        var p = new Dictionary<string, object>
        {
            { "campaignId", campaignId },
            { "page", page },
            { "pageSize", pageSize },
        };
        if (chapterId != null) p["chapterId"] = chapterId;
        if (containerId != null) p["containerId"] = containerId;
        return Send<CardsResponse>("ListItemCards", p, token);
    }

    public Task<RpcResult<CardResponse>> CreateItemCard(Guid campaignId, Guid? chapterId, Guid? refId, int quantity, Guid? containerId, string? title, string? content, string? contentFormat, string? containerType, string token)
    {
        var p = new Dictionary<string, object>
        {
            { "campaignId", campaignId },
            { "quantity", quantity },
        };
        if (refId != null) p["refId"] = refId;
        if (chapterId != null) p["chapterId"] = chapterId;
        if (containerId != null) p["containerId"] = containerId;
        if (title != null) p["title"] = title;
        if (content != null) p["content"] = content;
        if (contentFormat != null) p["contentFormat"] = contentFormat;
        if (containerType != null) p["containerType"] = containerType;
        return Send<CardResponse>("CreateItemCard", p, token);
    }

    public Task<RpcResult<CardResponse>> SetCardSource(Guid cardId, Guid refId, string token)
        => Send<CardResponse>("SetCardSource", new() { { "cardId", cardId }, { "refId", refId } }, token);

    // An empty containerId takes the card out of its container: the campaign service reads it as "none".
    public Task<RpcResult<CardResponse>> MoveItemCard(Guid cardId, Guid? containerId, string token)
    {
        var p = new Dictionary<string, object> { { "cardId", cardId } };
        if (containerId != null) p["containerId"] = containerId;
        return Send<CardResponse>("MoveItemCard", p, token);
    }

    public Task<RpcResult<CardResponse>> GiveItemCardToCharacter(Guid cardId, Guid characterId, string token)
        => Send<CardResponse>("GiveItemCardToCharacter", new() { { "cardId", cardId }, { "characterId", characterId } }, token);

    public Task<RpcResult<CardResponse>> ResolveItemCard(Guid cardId, Guid? instanceId, string token)
    {
        var p = new Dictionary<string, object> { { "cardId", cardId } };
        if (instanceId is { } instance) p["instanceId"] = instance;
        return Send<CardResponse>("ResolveItemCard", p, token);
    }

    public Task<RpcResult<StashDepositResponse>> ReturnItemToStash(Guid cardId, string key, string token)
        => Send<StashDepositResponse>("ReturnItemToStash", new() { ["cardId"] = cardId, ["idempotencyKey"] = key }, token);

    public Task<RpcResult<StashDepositResponse>> FindItemReturn(Guid cardId, string key, string token)
        => Send<StashDepositResponse>("FindItemReturn", new() { ["cardId"] = cardId, ["idempotencyKey"] = key }, token);

    public Task<RpcResult<CardResponse>> DestroyItemCard(Guid cardId, string token)
        => Send<CardResponse>("DestroyItemCard", new() { { "cardId", cardId } }, token);

    public Task<RpcResult<CampaignClockResponse>> GetCampaignClock(Guid campaignId, string token)
        => Send<CampaignClockResponse>("GetCampaignClock", new() { { "campaignId", campaignId } }, token);

    public Task<RpcResult<CampaignClockResponse>> AdvanceCampaignClock(Guid campaignId, double seconds, string token)
        => Send<CampaignClockResponse>("AdvanceCampaignClock", new() { { "campaignId", campaignId }, { "seconds", seconds } }, token);

    // A setting left out (null) is not sent: the campaign service keeps it.
    public Task<RpcResult<CampaignResponse>> SetCampaignSessionSettings(Guid campaignId, bool? carryingAffectsMovement, bool? requireSpellComponents, string token,
        bool? heroicOnFailure = null, bool? manySlotsATurn = null)
    {
        var parameters = new Dictionary<string, object> { { "campaignId", campaignId } };
        if (carryingAffectsMovement is { } carrying) parameters["carryingAffectsMovement"] = carrying;
        if (requireSpellComponents is { } components) parameters["requireSpellComponents"] = components;
        if (heroicOnFailure is { } heroic) parameters["heroicOnFailure"] = heroic;
        if (manySlotsATurn is { } slots) parameters["manySlotsATurn"] = slots;
        return Send<CampaignResponse>("SetCampaignSessionSettings", parameters, token);
    }

    public Task<RpcResult<CampaignClockResponse>> ForceReleaseCampaignClock(Guid campaignId, string token)
        => Send<CampaignClockResponse>("ForceReleaseCampaignClock", new() { { "campaignId", campaignId } }, token);

    public Task<RpcResult<CardResponse>> SetItemPickable(Guid cardId, Guid[] userIds, string token)
        => Send<CardResponse>("SetItemPickable", new() { { "cardId", cardId }, { "userIds", userIds } }, token);

    public Task<RpcResult<CardResponse>> PickItemCard(Guid cardId, Guid characterId, string token, int? quantity = null, string? key = null)
        => Send<CardResponse>("PickItemCard", Named(new() { { "cardId", cardId }, { "characterId", characterId } }, ("quantity", quantity), ("idempotencyKey", key)), token);

    public Task<RpcResult<JsonElement>> Item(string method, Dictionary<string, object> parameters, string token)
        => Send<JsonElement>(method, parameters, token);

    public Task<RpcResult<ItemCardSourceResponse>> GetItemCardSource(Guid cardId, string? requestKey, string token)
        => Send<ItemCardSourceResponse>("GetItemCardSource", Named(new() { { "cardId", cardId } }, ("requestKey", requestKey)), token);

    public Task<RpcResult<CardResponse>> LinkItemCardSource(ItemCardLink link, string token)
        => Send<CardResponse>("LinkItemCardSource", Named(new()
        {
            { "cardId", link.CardId }, { "requestKey", link.RequestKey }, { "itemId", link.ItemId }, { "revision", link.Revision }, { "name", link.Name },
        }, ("fromItemId", link.FromItemId), ("fromName", link.FromName)), token);

    public Task<RpcResult<NpcCopyAbandoned>> AbandonItemCopy(Guid cardId, Guid itemId, long revision, string token)
        => Send<NpcCopyAbandoned>("AbandonItemCopy", new() { { "cardId", cardId }, { "itemId", itemId }, { "revision", revision } }, token);

    // What the client left out isn't sent.
    private static Dictionary<string, object> Named(Dictionary<string, object> p, params (string Name, object? Value)[] more)
    {
        foreach (var (name, value) in more)
            if (value is not null) p[name] = value;
        return p;
    }

    // The campaign service compares the period by date (whereDate), so the dates go as yyyy-MM-dd.
    public Task<RpcResult<HistoryResponse>> ListCampaignHistory(Guid campaignId, string? kind, string? exceptKind, Guid? actorId, DateOnly? from, DateOnly? to, int page, int pageSize, string token)
    {
        var p = new Dictionary<string, object>
        {
            { "campaignId", campaignId },
            { "page", page },
            { "pageSize", pageSize },
        };
        if (kind != null) p["kind"] = kind;
        if (exceptKind != null) p["exceptKind"] = exceptKind;
        if (actorId != null) p["actorId"] = actorId;
        if (from != null) p["from"] = from.Value.ToString("yyyy-MM-dd");
        if (to != null) p["to"] = to.Value.ToString("yyyy-MM-dd");
        return Send<HistoryResponse>("ListCampaignHistory", p, token);
    }

    public Task<RpcResult<StashDepositResponse>> GetStashTransfer(Guid receiptId, string token)
        => Send<StashDepositResponse>("GetStashTransfer", new() { ["receiptId"] = receiptId }, token);

    public Task<RpcResult<StashDepositsResponse>> ListStashDeposits(Guid cardId, string token)
        => Send<StashDepositsResponse>("ListStashDeposits", new() { ["cardId"] = cardId }, token);

    private static Dictionary<string, object> DepositInput(Guid cardId, StashDepositIntent input, string key)
    {
        var p = new Dictionary<string, object> { ["cardId"] = cardId, ["characterId"] = input.CharacterId,
            ["itemRefId"] = input.ItemRefId, ["quantity"] = input.Quantity, ["idempotencyKey"] = key };
        if (input.InstanceId is { } instance) p["instanceId"] = instance;
        return p;
    }

    public Task<RpcResult<StashDepositResponse>> FindStashDeposit(Guid cardId, StashDepositIntent input, string key, string token)
        => Send<StashDepositResponse>("FindStashDeposit", DepositInput(cardId, input, key), token);

    public Task<RpcResult<StashDepositResponse>> SubmitStashDeposit(Guid cardId, StashDepositIntent input, string key, string token)
        => Send<StashDepositResponse>("SubmitStashDeposit", DepositInput(cardId, input, key), token);

    public Task<RpcResult<StashDepositResponse>> DecideStashDeposit(Guid depositId, bool approve, string token, string? reason = null)
        => Send<StashDepositResponse>(approve ? "ApproveStashDeposit" : "RejectStashDeposit", Named(new() { ["depositId"] = depositId }, ("reason", approve ? null : reason)), token);

    public Task<RpcResult<StashesResponse>> ListStashes(Guid campaignId, string token)
        => Send<StashesResponse>("ListStashes", new() { { "campaignId", campaignId } }, token);

    public Task<RpcResult<StashResponse>> CreateStashCard(Guid campaignId, Guid? chapterId, string title, string? content, string? contentFormat, string token)
    {
        var p = new Dictionary<string, object> { { "campaignId", campaignId }, { "title", title } };
        if (chapterId != null) p["chapterId"] = chapterId;
        if (content != null) p["content"] = content;
        if (contentFormat != null) p["contentFormat"] = contentFormat;
        return Send<StashResponse>("CreateStashCard", p, token);
    }

    public Task<RpcResult<StashResponse>> GetStash(Guid cardId, string token)
        => Send<StashResponse>("GetStash", new() { { "cardId", cardId } }, token);

    public Task<RpcResult<ItemRequestResponse>> RequestItemTake(Guid cardId, Guid characterId, string key, string token, int? quantity = null, string? note = null)
        => Send<ItemRequestResponse>("RequestItemTake", Named(new() { { "cardId", cardId }, { "characterId", characterId }, { "idempotencyKey", key } }, ("quantity", quantity), ("note", note)), token);

    public Task<RpcResult<ItemRequestResponse>> FindItemTake(Guid cardId, Guid characterId, string key, string token, int? quantity = null)
        => Send<ItemRequestResponse>("FindItemTake", Named(new() { ["cardId"] = cardId, ["characterId"] = characterId, ["idempotencyKey"] = key }, ("quantity", quantity)), token);

    public Task<RpcResult<StashResponse>> SetStashApproval(Guid cardId, bool requireApproval, string token)
        => Send<StashResponse>("SetStashApproval", new() { ["cardId"] = cardId, ["requireApproval"] = requireApproval }, token);

    public Task<RpcResult<StashResponse>> SetStashItemsVisibility(Guid cardId, Guid[] itemIds, bool isOpen, string token)
        => Send<StashResponse>("SetStashItemsVisibility", new() { ["cardId"] = cardId, ["itemIds"] = itemIds, ["isOpen"] = isOpen }, token);

    public Task<RpcResult<ItemRequestResponse>> ApproveItemTake(Guid requestId, string token)
        => Send<ItemRequestResponse>("ApproveItemTake", new() { { "requestId", requestId } }, token);

    public Task<RpcResult<ItemRequestResponse>> RejectItemTake(Guid requestId, string token, string? reason = null)
        => Send<ItemRequestResponse>("RejectItemTake", Named(new() { { "requestId", requestId } }, ("reason", reason)), token);

    // Only the denominations the caller named go out: the campaign service treats an absent one as zero.
    public Task<RpcResult<StashResponse>> AddStashCoins(Guid cardId, Dictionary<string, int> coins, string token)
        => Send<StashResponse>("AddStashCoins", new() { { "cardId", cardId }, { "coins", coins } }, token);

    public Task<RpcResult<StashResponse>> SpendStashCoins(Guid cardId, Dictionary<string, int> coins, string token)
        => Send<StashResponse>("SpendStashCoins", new() { { "cardId", cardId }, { "coins", coins } }, token);

    public Task<RpcResult<StashResponse>> GiveStashCoinsToCharacter(Guid cardId, Guid characterId, Dictionary<string, int> coins, string token)
        => Send<StashResponse>("GiveStashCoinsToCharacter", new()
        {
            { "cardId", cardId },
            { "characterId", characterId },
            { "coins", coins },
        }, token);

    public Task<RpcResult<CardResponse>> CreateShopCard(Guid campaignId, Guid? chapterId, string title, string? content, string? contentFormat, string token)
    {
        var p = new Dictionary<string, object> { { "campaignId", campaignId }, { "title", title } };
        if (chapterId != null) p["chapterId"] = chapterId;
        if (content != null) p["content"] = content;
        if (contentFormat != null) p["contentFormat"] = contentFormat;
        return Send<CardResponse>("CreateShopCard", p, token);
    }

    public Task<RpcResult<CardResponse>> UpdateShopCard(Guid cardId, string? title, string? content, string? contentFormat, JsonElement? meta, string token)
    {
        var p = new Dictionary<string, object> { { "cardId", cardId } };
        if (title != null) p["title"] = title;
        if (content != null) p["content"] = content;
        if (contentFormat != null) p["contentFormat"] = contentFormat;
        if (meta != null) p["meta"] = meta.Value;
        return Send<CardResponse>("UpdateShopCard", p, token);
    }

    public Task<RpcResult<ShopGoodsResponse>> ListShopGoods(Guid cardId, string token, Guid? characterId = null)
        => Send<ShopGoodsResponse>("ListShopGoods", Named(new() { { "cardId", cardId } }, ("characterId", characterId)), token);

    public Task<RpcResult<ShopGoodResponse>> AddShopGood(Guid cardId, Guid refId, int priceCoins, int? sellPriceCoins, int? stock, bool isBuyable, bool isSellable, string token)
    {
        var p = new Dictionary<string, object>
        {
            { "cardId", cardId },
            { "refId", refId },
            { "priceCoins", priceCoins },
            { "isBuyable", isBuyable },
            { "isSellable", isSellable },
        };
        if (sellPriceCoins != null) p["sellPriceCoins"] = sellPriceCoins;
        if (stock != null) p["stock"] = stock;
        return Send<ShopGoodResponse>("AddShopGood", p, token);
    }

    // The campaign service tells an absent key ("leave it as it is") from an explicit null ("no limit") with
    // array_key_exists, so only the keys the caller named go out — stock included, with its null kept.
    public Task<RpcResult<ShopGoodResponse>> UpdateShopGood(Guid goodId, int? priceCoins, JsonElement sellPriceCoins, JsonElement stock, bool? isBuyable, bool? isSellable, int? order, string token, JsonElement restockTo = default, bool useCatalogPrice = false)
    {
        var p = new Dictionary<string, object> { { "goodId", goodId } };
        if (useCatalogPrice) p["priceCoins"] = null!;
        else if (priceCoins != null) p["priceCoins"] = priceCoins;
        if (restockTo.ValueKind == JsonValueKind.Null) p["restockTo"] = null!;
        else if (restockTo.ValueKind == JsonValueKind.Number) p["restockTo"] = restockTo.GetInt32();
        if (sellPriceCoins.ValueKind == JsonValueKind.Null) p["sellPriceCoins"] = null!;
        else if (sellPriceCoins.ValueKind == JsonValueKind.Number) p["sellPriceCoins"] = sellPriceCoins.GetInt32();
        if (isBuyable != null) p["isBuyable"] = isBuyable;
        if (isSellable != null) p["isSellable"] = isSellable;
        if (order != null) p["order"] = order;
        if (stock.ValueKind == JsonValueKind.Null) p["stock"] = null!;
        else if (stock.ValueKind == JsonValueKind.Number) p["stock"] = stock.GetInt32();
        return Send<ShopGoodResponse>("UpdateShopGood", p, token);
    }

    public Task<RpcResult<DefaultRpcResponse>> RemoveShopGood(Guid goodId, string token)
        => Send<DefaultRpcResponse>("RemoveShopGood", new() { { "goodId", goodId } }, token);

    public Task<RpcResult<CampaignCharactersResponse>> ListCampaignCharacters(Guid campaignId, string token)
        => Send<CampaignCharactersResponse>("ListCampaignCharacters", new() { { "campaignId", campaignId } }, token);

    public Task<RpcResult<CampaignResponse>> SetHitPointsMode(Guid campaignId, string mode, string token)
        => Send<CampaignResponse>("SetHitPointsMode", new() { { "campaignId", campaignId }, { "mode", mode } }, token);

    public Task<RpcResult<DefaultRpcResponse>> RequirePlayerParticipation(Guid campaignId, string token)
        => Send<DefaultRpcResponse>("RequirePlayerParticipation", new() { ["campaignId"] = campaignId }, token);

    public Task<RpcResult<DefaultRpcResponse>> SetPlayerParticipation(Guid campaignId, bool isPlayer, string token)
        => Send<DefaultRpcResponse>("SetPlayerParticipation", new() { ["campaignId"] = campaignId, ["isPlayer"] = isPlayer }, token);

    public Task<RpcResult<CampaignCharacterResponse>> SetMasterMayPlay(Guid campaignId, Guid characterId, bool allowed, string token)
        => Send<CampaignCharacterResponse>("SetMasterMayPlay", new() { ["campaignId"] = campaignId, ["characterId"] = characterId, ["allowed"] = allowed }, token);

    public Task<RpcResult<CampaignCharacterResponse>> CampaignCharacterAction(string method, Guid campaignId, Guid characterId, string token,
        Guid? operationId, int? expectedEpoch, Guid? sourceRequestId)
    {
        var parameters = new Dictionary<string, object> { ["campaignId"] = campaignId, ["characterId"] = characterId };
        if (operationId.HasValue) parameters["operationId"] = operationId.Value;
        if (expectedEpoch.HasValue) parameters["expectedEpoch"] = expectedEpoch.Value;
        if (sourceRequestId.HasValue) parameters["sourceRequestId"] = sourceRequestId.Value;
        return Send<CampaignCharacterResponse>(method, parameters, token);
    }

    public Task<RpcResult<CampaignResponse>> SetProgressionMode(Guid campaignId, string mode, string token)
        => Send<CampaignResponse>("SetProgressionMode", new() { { "campaignId", campaignId }, { "mode", mode } }, token);

    public Task<RpcResult<ExperienceAwardResponse>> AwardExperience(Guid campaignId, Guid awardId, int amount, string? reason, List<Guid> characterIds, bool all, string token)
        => Send<ExperienceAwardResponse>("AwardExperience", new()
        {
            { "campaignId", campaignId },
            { "awardId", awardId },
            { "amount", amount },
            { "reason", reason },
            { "characterIds", characterIds },
            { "all", all },
        }, token);

    public Task<RpcResult<ExperienceAwardsResponse>> ListExperienceAwards(Guid campaignId, string token)
        => Send<ExperienceAwardsResponse>("ListExperienceAwards", new() { { "campaignId", campaignId } }, token);

    public Task<RpcResult<ShopPurchaseResponse>> BuyFromShop(Guid cardId, Guid goodId, int quantity, Guid? characterId, string token, Guid? stashId = null, string? idempotencyKey = null)
    {
        var p = new Dictionary<string, object> { { "cardId", cardId }, { "goodId", goodId }, { "quantity", quantity } };
        if (characterId.HasValue) p["characterId"] = characterId.Value;
        if (stashId.HasValue) p["stashId"] = stashId.Value;
        if (idempotencyKey != null) p["idempotencyKey"] = idempotencyKey;
        return Send<ShopPurchaseResponse>("BuyFromShop", p, token);
    }

    public Task<RpcResult<ShopPurchaseResponse>> SellToShop(Guid cardId, Guid itemCardId, string token, Guid? stashId = null, string? idempotencyKey = null)
    {
        var p = new Dictionary<string, object> { { "cardId", cardId }, { "itemCardId", itemCardId } };
        if (stashId.HasValue) p["stashId"] = stashId.Value;
        if (idempotencyKey != null) p["idempotencyKey"] = idempotencyKey;
        return Send<ShopPurchaseResponse>("SellToShop", p, token);
    }

    public Task<RpcResult<ShopPurchaseResponse>> RejectPurchase(Guid purchaseId, string? reason, string token)
    {
        var p = new Dictionary<string, object> { { "purchaseId", purchaseId } };
        if (reason != null) p["reason"] = reason;
        return Send<ShopPurchaseResponse>("RejectPurchase", p, token);
    }

    public Task<RpcResult<ShopPurchaseResponse>> CancelPurchase(Guid purchaseId, string token)
        => Send<ShopPurchaseResponse>("CancelPurchase", new() { { "purchaseId", purchaseId } }, token);

    public Task<RpcResult<FindShopPurchaseResponse>> FindShopRequest(Guid cardId, string command, Dictionary<string, object?> input, string key, string token)
        => Send<FindShopPurchaseResponse>("FindShopRequest", new() { { "cardId", cardId }, { "command", command }, { "input", input }, { "idempotencyKey", key } }, token);

    public Task<RpcResult<ShopPurchaseResponse>> GetShopPurchase(Guid purchaseId, string token)
        => Send<ShopPurchaseResponse>("GetShopPurchase", new() { { "purchaseId", purchaseId } }, token);

    public Task<RpcResult<PaginationResponse<ShopPurchaseData>>> ListShopPurchases(Guid campaignId, int page, int pageSize, string? status, string token)
    {
        var p = new Dictionary<string, object> { { "campaignId", campaignId }, { "page", page }, { "pageSize", pageSize } };
        if (status != null) p["status"] = status;
        return Send<PaginationResponse<ShopPurchaseData>>("ListShopPurchases", p, token);
    }

    public Task<RpcResult<DefaultRpcResponse>> DeleteShopCard(Guid cardId, string token)
        => Send<DefaultRpcResponse>("DeleteShopCard", new() { { "cardId", cardId } }, token);

    public Task<RpcResult<ShopSaleQuoteResponse>> GetShopSaleQuote(Guid cardId, Guid itemRefId, string token)
        => Send<ShopSaleQuoteResponse>("GetShopSaleQuote", new() { { "cardId", cardId }, { "itemRefId", itemRefId } }, token);

    public Task<RpcResult<ThreadResponse>> EditThread(Guid threadId, string title, string token)
        => Send<ThreadResponse>("EditThread", new() { { "threadId", threadId }, { "title", title } }, token);

    public Task<RpcResult<DefaultRpcResponse>> DeleteThread(Guid threadId, string token)
        => Send<DefaultRpcResponse>("DeleteThread", new() { { "threadId", threadId } }, token);

    public Task<RpcResult<ShopPurchaseResponse>> SellPersonalItem(Guid cardId, Guid characterId, Guid itemRefId, Guid? instanceId, int quantity, string key, string token)
    {
        var p = new Dictionary<string, object> { { "cardId", cardId }, { "characterId", characterId }, { "itemRefId", itemRefId }, { "quantity", quantity }, { "idempotencyKey", key } };
        if (instanceId.HasValue) p["instanceId"] = instanceId.Value;
        return Send<ShopPurchaseResponse>("SellPersonalItem", p, token);
    }

    public Task<RpcResult<ShopGoodResponse>> SetShopOffer(Guid goodId, Guid targetUserId, int priceCoins, string token)
        => Send<ShopGoodResponse>("SetShopOffer", new()
        {
            { "goodId", goodId },
            { "targetUserId", targetUserId },
            { "priceCoins", priceCoins },
        }, token);

    public Task<RpcResult<ShopPurchaseResponse>> ApprovePurchase(Guid purchaseId, string token)
        => Send<ShopPurchaseResponse>("ApprovePurchase", new() { { "purchaseId", purchaseId } }, token);

    public Task<RpcResult<CardResponse>> CreateSceneCard(Guid campaignId, Guid? chapterId, string sceneType, Guid? mapId, string? levelId, string title, string? content, string? contentFormat, string token)
    {
        var p = new Dictionary<string, object>
        {
            { "campaignId", campaignId },
            { "sceneType", sceneType },
            { "title", title },
        };
        if (chapterId != null) p["chapterId"] = chapterId;
        if (mapId != null) p["mapId"] = mapId;
        if (levelId != null) p["levelId"] = levelId;
        if (content != null) p["content"] = content;
        if (contentFormat != null) p["contentFormat"] = contentFormat;
        return Send<CardResponse>("CreateSceneCard", p, token);
    }

    public Task<RpcResult<CardResponse>> SetSceneRevealed(Guid cardId, bool isPublic, string token)
        => Send<CardResponse>("SetSceneRevealed", new() { { "cardId", cardId }, { "isPublic", isPublic } }, token);

    // The entries go as camelCase objects: the campaign service reads npcs.*.npcId / items.*.refId by those
    // exact keys, and a record would serialize its properties in PascalCase.
    public Task<RpcResult<CardResponse>> SetSceneComposition(Guid cardId, List<SceneNpcEntry> npcs, List<SceneItemEntry> items, string token)
        => Send<CardResponse>("SetSceneComposition", new()
        {
            { "cardId", cardId },
            { "npcs", npcs.Select(n => new { npcId = n.NpcId, count = n.Count }).ToList() },
            { "items", items.Select(i => new { refId = i.RefId, quantity = i.Quantity }).ToList() },
        }, token);

    // The campaign service has no card delete yet (stage 06 shipped without it): the route exists as the
    // contract asks, and until deleteSceneCard lands there the answer is the service's -32601 → 404.
    public Task<RpcResult<CardResponse>> DeleteSceneCard(Guid cardId, string token)
        => Send<CardResponse>("DeleteSceneCard", new() { { "cardId", cardId } }, token);

    public Task<RpcResult<ThreadsResponse>> ListCampaignThreads(Guid campaignId, Guid? chapterId, int page, int pageSize, string token)
    {
        var p = new Dictionary<string, object>
        {
            { "campaignId", campaignId },
            { "page", page },
            { "pageSize", pageSize },
        };
        if (chapterId != null) p["chapterId"] = chapterId;
        return Send<ThreadsResponse>("ListCampaignThreads", p, token);
    }

    public Task<RpcResult<ThreadViewResponse>> GetThread(Guid threadId, int page, int pageSize, string token)
        => Send<ThreadViewResponse>("GetThread", new()
        {
            { "threadId", threadId },
            { "page", page },
            { "pageSize", pageSize },
        }, token);

    public Task<RpcResult<ThreadResponse>> CreateThread(Guid campaignId, Guid? chapterId, string title, string visibility, string token)
    {
        var p = new Dictionary<string, object> { { "campaignId", campaignId }, { "title", title }, { "visibility", visibility } };
        if (chapterId != null) p["chapterId"] = chapterId;
        return Send<ThreadResponse>("CreateThread", p, token);
    }

    public Task<RpcResult<PostResponse>> PostReply(Guid threadId, string body, Guid? replyToId, string? bodyFormat, string token)
    {
        var p = new Dictionary<string, object> { { "threadId", threadId }, { "body", body } };
        if (replyToId != null) p["replyToId"] = replyToId;
        if (bodyFormat != null) p["bodyFormat"] = bodyFormat;
        return Send<PostResponse>("PostReply", p, token);
    }

    public Task<RpcResult<PostResponse>> EditPost(Guid postId, string body, string? bodyFormat, string token)
    {
        var p = new Dictionary<string, object> { { "postId", postId }, { "body", body } };
        if (bodyFormat != null) p["bodyFormat"] = bodyFormat;
        return Send<PostResponse>("EditPost", p, token);
    }

    public Task<RpcResult<PostResponse>> DeletePost(Guid postId, string token)
        => Send<PostResponse>("DeletePost", new() { { "postId", postId } }, token);

    public Task<RpcResult<ThreadResponse>> SetThreadPinned(Guid threadId, bool isPinned, string token)
        => Send<ThreadResponse>("SetThreadPinned", new() { { "threadId", threadId }, { "isPinned", isPinned } }, token);

    public Task<RpcResult<ThreadResponse>> SetThreadLocked(Guid threadId, bool isLocked, string token)
        => Send<ThreadResponse>("SetThreadLocked", new() { { "threadId", threadId }, { "isLocked", isLocked } }, token);

    public Task<RpcResult<ThreadResponse>> SetThreadHidden(Guid threadId, bool isHidden, string token)
        => Send<ThreadResponse>("SetThreadHidden", new() { { "threadId", threadId }, { "isHidden", isHidden } }, token);

    public Task<RpcResult<ThreadReadResponse>> MarkThreadRead(Guid threadId, string token)
        => Send<ThreadReadResponse>("MarkThreadRead", new() { { "threadId", threadId } }, token);

    public Task<RpcResult<UnreadCountsResponse>> GetUnreadCounts(Guid campaignId, string token)
        => Send<UnreadCountsResponse>("GetUnreadCounts", new() { { "campaignId", campaignId } }, token);

    public Task<RpcResult<CardResponse>> UpdateCampaignCard(Guid cardId, string? title, string? content, string? contentFormat, JsonElement? meta, string? backgroundColor, int? order, string token)
    {
        var p = new Dictionary<string, object> { { "cardId", cardId } };
        if (title != null) p["title"] = title;
        if (content != null) p["content"] = content;
        if (contentFormat != null) p["contentFormat"] = contentFormat;
        if (meta != null) p["meta"] = meta.Value;
        if (backgroundColor != null) p["backgroundColor"] = backgroundColor;
        if (order != null) p["order"] = order;
        return Send<CardResponse>("UpdateCampaignCard", p, token);
    }

    public Task<RpcResult<CardResponse>> SetCampaignCardVisibility(Guid cardId, bool isPublic, string token)
        => Send<CardResponse>("SetCampaignCardVisibility", new() { { "cardId", cardId }, { "isPublic", isPublic } }, token);

    // A missing chapterId reads as null on the service side, which takes the card back to the campaign itself.
    public Task<RpcResult<CardResponse>> SetCampaignCardChapter(Guid cardId, Guid? chapterId, string token)
    {
        var p = new Dictionary<string, object> { { "cardId", cardId } };
        if (chapterId != null) p["chapterId"] = chapterId;
        return Send<CardResponse>("SetCampaignCardChapter", p, token);
    }

    public Task<RpcResult<CardResponse>> CopyNpcCard(Guid cardId, Guid? chapterId, string token)
        => Send<CardResponse>("CopyNpcCard", new()
        {
            { "cardId", cardId },
            { "chapterId", chapterId.HasValue ? chapterId.Value : null! }
        }, token);

    public Task<RpcResult<DefaultRpcResponse>> GrantCampaignCardAccess(Guid cardId, Guid targetUserId, string token)
        => Send<DefaultRpcResponse>("GrantCampaignCardAccess", new() { { "cardId", cardId }, { "targetUserId", targetUserId } }, token);

    public Task<RpcResult<DefaultRpcResponse>> RevokeCampaignCardAccess(Guid cardId, Guid targetUserId, string token)
        => Send<DefaultRpcResponse>("RevokeCampaignCardAccess", new() { { "cardId", cardId }, { "targetUserId", targetUserId } }, token);

    public Task<RpcResult<DefaultRpcResponse>> ReorderCampaignCards(Guid campaignId, Guid? chapterId, List<string> orderedIds, string token)
    {
        var p = new Dictionary<string, object> { { "campaignId", campaignId }, { "orderedIds", orderedIds } };
        if (chapterId != null) p["chapterId"] = chapterId;
        return Send<DefaultRpcResponse>("ReorderCampaignCards", p, token);
    }

    public Task<RpcResult<CampaignImageResponse>> UploadCampaignImage(Guid campaignId, string mimeType, string data, string token)
        => Send<CampaignImageResponse>("UploadCampaignImage", new()
        {
            { "campaignId", campaignId },
            { "mimeType", mimeType },
            { "data", data },
        }, token);

    public Task<RpcResult<CampaignImageContentResponse>> GetCampaignImage(Guid imageId, string token)
        => Send<CampaignImageContentResponse>("GetCampaignImage", new() { { "imageId", imageId } }, token);

    public Task<RpcResult<JsonElement>> ListPlans(PlanCall call, string token) => Send<JsonElement>("ListPlans", call.Params, token);
    public Task<RpcResult<JsonElement>> GetMyPermissions(PlanCall call, string token) => Send<JsonElement>("GetMyPermissions", call.Params, token);
    public Task<RpcResult<JsonElement>> GetPermissionRegistry(string token) => Send<JsonElement>("GetPermissionRegistry", new(), token);
    public Task<RpcResult<JsonElement>> ListCoMasters(PlanCall call, string token) => Send<JsonElement>("ListCoMasters", call.Params, token);
    public Task<RpcResult<JsonElement>> SetMemberPermissions(PlanCall call, string token) => Send<JsonElement>("SetMemberPermissions", call.Params, token);
    public Task<RpcResult<JsonElement>> ListPermissionChanges(PlanCall call, string token) => Send<JsonElement>("ListPermissionChanges", call.Params, token);
    public Task<RpcResult<JsonElement>> SearchCampaign(PlanCall call, string token) => Send<JsonElement>("SearchCampaign", call.Params, token);
    public Task<RpcResult<JsonElement>> ListBacklinks(PlanCall call, string token) => Send<JsonElement>("ListBacklinks", call.Params, token);
    public Task<RpcResult<JsonElement>> ListPins(PlanCall call, string token) => Send<JsonElement>("ListPins", call.Params, token);
    public Task<RpcResult<JsonElement>> Pin(PlanCall call, string token) => Send<JsonElement>("Pin", call.Params, token);
    public Task<RpcResult<JsonElement>> Unpin(PlanCall call, string token) => Send<JsonElement>("Unpin", call.Params, token);
    public Task<RpcResult<JsonElement>> BulkCards(PlanCall call, string token) => Send<JsonElement>("BulkCards", call.Params, token);
    public Task<RpcResult<JsonElement>> GetPlan(PlanCall call, string token) => Send<JsonElement>("GetPlan", call.Params, token);
    public Task<RpcResult<JsonElement>> CreatePlan(PlanCall call, string token) => Send<JsonElement>("CreatePlan", call.Params, token);
    public Task<RpcResult<JsonElement>> UpdatePlan(PlanCall call, string token) => Send<JsonElement>("UpdatePlan", call.Params, token);
    public Task<RpcResult<JsonElement>> DeletePlan(PlanCall call, string token) => Send<JsonElement>("DeletePlan", call.Params, token);
    public Task<RpcResult<JsonElement>> CompletePlan(PlanCall call, string token) => Send<JsonElement>("CompletePlan", call.Params, token);
    public Task<RpcResult<JsonElement>> ArchivePlan(PlanCall call, string token) => Send<JsonElement>("ArchivePlan", call.Params, token);
    public Task<RpcResult<JsonElement>> RestorePlan(PlanCall call, string token) => Send<JsonElement>("RestorePlan", call.Params, token);
    public Task<RpcResult<JsonElement>> AddPlanStep(PlanCall call, string token) => Send<JsonElement>("AddPlanStep", call.Params, token);
    public Task<RpcResult<JsonElement>> UpdatePlanStep(PlanCall call, string token) => Send<JsonElement>("UpdatePlanStep", call.Params, token);
    public Task<RpcResult<JsonElement>> RemovePlanStep(PlanCall call, string token) => Send<JsonElement>("RemovePlanStep", call.Params, token);
    public Task<RpcResult<JsonElement>> ReorderPlanSteps(PlanCall call, string token) => Send<JsonElement>("ReorderPlanSteps", call.Params, token);
    public Task<RpcResult<JsonElement>> SetPlanStepState(PlanCall call, string token) => Send<JsonElement>("SetPlanStepState", call.Params, token);
    public Task<RpcResult<JsonElement>> SetPlanCurrentStep(PlanCall call, string token) => Send<JsonElement>("SetPlanCurrentStep", call.Params, token);
    public Task<RpcResult<JsonElement>> AddPlanMaterial(PlanCall call, string token) => Send<JsonElement>("AddPlanMaterial", call.Params, token);
    public Task<RpcResult<JsonElement>> UpdatePlanMaterial(PlanCall call, string token) => Send<JsonElement>("UpdatePlanMaterial", call.Params, token);
    public Task<RpcResult<JsonElement>> RemovePlanMaterial(PlanCall call, string token) => Send<JsonElement>("RemovePlanMaterial", call.Params, token);
    public Task<RpcResult<JsonElement>> ReorderPlanMaterials(PlanCall call, string token) => Send<JsonElement>("ReorderPlanMaterials", call.Params, token);
    public Task<RpcResult<JsonElement>> WrapPlanEpisode(PlanCall call, string token) => Send<JsonElement>("WrapPlanEpisode", call.Params, token);
    public Task<RpcResult<JsonElement>> UpdatePlanEpisode(PlanCall call, string token) => Send<JsonElement>("UpdatePlanEpisode", call.Params, token);
    public Task<RpcResult<JsonElement>> PublishPlanEpisodeRecap(PlanCall call, string token) => Send<JsonElement>("PublishPlanEpisodeRecap", call.Params, token);
    public Task<RpcResult<JsonElement>> GetSessionPlans(PlanCall call, string token) => Send<JsonElement>("GetSessionPlans", call.Params, token);
    public Task<RpcResult<JsonElement>> SetSessionActivePlan(PlanCall call, string token) => Send<JsonElement>("SetSessionActivePlan", call.Params, token);
    public Task<RpcResult<JsonElement>> ClosePlanEpisodesForSession(PlanCall call, string token) => Send<JsonElement>("ClosePlanEpisodesForSession", call.Params, token);
    public Task<RpcResult<JsonElement>> ListCardPlanUsages(PlanCall call, string token) => Send<JsonElement>("ListCardPlanUsages", call.Params, token);
}
