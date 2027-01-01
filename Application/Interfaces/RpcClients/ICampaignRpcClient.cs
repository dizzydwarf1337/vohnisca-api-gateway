using System.Text.Json;
using Application.Core.Requests;
using Application.Core.Responses;

namespace Application.Interfaces.RpcClients;

public record InvitationPreview(string CampaignTitle, string? GmName);
public record InvitationPreviewResponse(InvitationPreview Invitation);

public interface ICampaignRpcClient
{
    Task<RpcResult<CampaignResponse>> CreateCampaign(string title, string? description, string token, string? stashTitle = null);
    Task<RpcResult<CampaignResponse>> GetCampaign(Guid campaignId, string token);
    // things: the new ids of what the source's cards stand on (the workshop's CopyForCampaign, FreezeCampaign).
    Task<RpcResult<CampaignResponse>> CopyCampaign(Guid campaignId, string key, CampaignThings things, string token);
    Task<RpcResult<JsonElement>> PublishCampaign(Guid campaignId, Guid version, CampaignThings things, string token);
    Task<RpcResult<CampaignResponse>> UpdateCampaign(Guid campaignId, string title, string? description, string token, string? status = null);
    Task<RpcResult<DefaultRpcResponse>> DeleteCampaign(Guid campaignId, string token);
    Task<RpcResult<PaginationResponse<CampaignData>>> ListMyCampaigns(PaginationSpecification pagination, SortingSpecification sorting, IFilterSpecification filters, string token);
    Task<RpcResult<DefaultRpcResponse>> AddMember(Guid campaignId, Guid targetUserId, string role, string token, string? template = null);
    Task<RpcResult<DefaultRpcResponse>> RemoveMember(Guid campaignId, Guid targetUserId, string token);
    Task<RpcResult<DefaultRpcResponse>> UpdateMemberRole(Guid campaignId, Guid targetUserId, string role, string token, string? template = null);
    // The one call without a login: the campaign's title and its game master's name.
    Task<RpcResult<InvitationPreviewResponse>> PreviewInvitation(string key);
    Task<RpcResult<DefaultRpcResponse>> RequirePlayerParticipation(Guid campaignId, string token);
    Task<RpcResult<DefaultRpcResponse>> SetPlayerParticipation(Guid campaignId, bool isPlayer, string token);
    Task<RpcResult<CampaignCharacterResponse>> SetMasterMayPlay(Guid campaignId, Guid characterId, bool allowed, string token);
    Task<RpcResult<MembersResponse>> ListMembers(Guid campaignId, string token);

    Task<RpcResult<ChapterResponse>> CreateChapter(Guid campaignId, Guid? parentId, string title, string? content, string? contentFormat, string token);
    Task<RpcResult<ChapterResponse>> GetChapter(Guid chapterId, string token);
    Task<RpcResult<ChapterResponse>> UpdateChapter(Guid chapterId, string title, string? content, string? contentFormat, int? expectedRevision, Guid? lockToken, string token);
    Task<RpcResult<JsonElement>> DeleteChapter(Guid chapterId, bool withCards, string token);
    Task<RpcResult<JsonElement>> GetChapterMaterials(Guid chapterId, string token);
    Task<RpcResult<JsonElement>> AcquireChapterLock(Guid chapterId, Guid? lockToken, bool takeOver, string token);
    Task<RpcResult<JsonElement>> ReleaseChapterLock(Guid chapterId, Guid lockToken, string token);
    Task<RpcResult<JsonElement>> ListTrash(Guid campaignId, string token);
    Task<RpcResult<JsonElement>> RestoreFromTrash(Guid campaignId, Guid deletionId, string token);
    Task<RpcResult<DefaultRpcResponse>> MoveChapter(Guid chapterId, Guid? newParentId, string token);
    Task<RpcResult<DefaultRpcResponse>> ReorderChapters(Guid campaignId, Guid? parentId, List<string> orderedIds, string token);
    Task<RpcResult<ChapterResponse>> SetChapterVisibility(Guid chapterId, bool isVisibleToAll, string token);
    Task<RpcResult<DefaultRpcResponse>> GrantChapterAccess(Guid chapterId, Guid[] targetUserIds, string token);
    Task<RpcResult<DefaultRpcResponse>> RevokeChapterAccess(Guid chapterId, Guid[] targetUserIds, string token);
    Task<RpcResult<DefaultRpcResponse>> SetCurrentChapter(Guid campaignId, Guid chapterId, string token);
    Task<RpcResult<ChaptersResponse>> ListCampaignChapters(Guid campaignId, string token);

    Task<RpcResult<NoteResponse>> CreateNote(Guid? chapterId, Guid? campaignId, string title, string? content, string? contentFormat, string token);
    Task<RpcResult<NoteResponse>> GetNote(Guid noteId, string token);
    Task<RpcResult<NoteResponse>> UpdateNote(Guid noteId, string title, string? content, string? contentFormat, string token);
    Task<RpcResult<DefaultRpcResponse>> DeleteNote(Guid noteId, string token);
    Task<RpcResult<NotesResponse>> ListChapterNotes(Guid chapterId, string token);
    Task<RpcResult<DefaultRpcResponse>> ReorderNotes(Guid chapterId, List<string> orderedIds, string token);
    Task<RpcResult<NoteResponse>> SetNoteVisibility(Guid noteId, bool isPublic, string token);
    Task<RpcResult<DefaultRpcResponse>> GrantNoteAccess(Guid noteId, Guid targetUserId, string token);
    Task<RpcResult<DefaultRpcResponse>> RevokeNoteAccess(Guid noteId, Guid targetUserId, string token);
    Task<RpcResult<NoteResponse>> SetNoteColor(Guid noteId, string? backgroundColor, string token);

    Task<RpcResult<CardsResponse>> ListCampaignCards(Guid campaignId, string? kind, Guid? chapterId, bool allChapters, int page, int pageSize, string token, Dictionary<string, object>? filters = null);
    Task<RpcResult<CardResponse>> GetCampaignCard(Guid cardId, string token);
    Task<RpcResult<CardResponse>> CreateNpcCard(Guid campaignId, Guid? chapterId, Guid? refId, string title, string? content, string? contentFormat, Guid? imageId, string token, bool isPublic = false, string? gmNote = null);
    Task<RpcResult<NpcCardSourceResponse>> GetNpcCardSource(Guid cardId, bool forEdit, bool withStatBlock, string? requestKey, string token);
    Task<RpcResult<CardResponse>> LinkNpcCardSource(NpcCardLink link, string token);
    Task<RpcResult<NpcCopyAbandoned>> AbandonNpcCopy(Guid cardId, Guid npcId, long revision, string token);
    Task<RpcResult<DefaultRpcResponse>> StoreNpcSource(Guid npcId, long revision, JsonElement statBlock, JsonElement computed, string token);
    Task<RpcResult<JsonElement>> ListSourceUses(Guid refId, string token);
    Task<RpcResult<CardsResponse>> ListItemCards(Guid campaignId, Guid? chapterId, Guid? containerId, int page, int pageSize, string token);
    Task<RpcResult<CardResponse>> CreateItemCard(Guid campaignId, Guid? chapterId, Guid? refId, int quantity, Guid? containerId, string? title, string? content, string? contentFormat, string? containerType, string token);
    Task<RpcResult<CardResponse>> SetCardSource(Guid cardId, Guid refId, string token);
    Task<RpcResult<CardResponse>> MoveItemCard(Guid cardId, Guid? containerId, string token);
    Task<RpcResult<CardResponse>> GiveItemCardToCharacter(Guid cardId, Guid characterId, string token);
    Task<RpcResult<CardResponse>> ResolveItemCard(Guid cardId, Guid? instanceId, string token);
    Task<RpcResult<CardResponse>> DestroyItemCard(Guid cardId, string token);
    Task<RpcResult<StashDepositResponse>> ReturnItemToStash(Guid cardId, string key, string token);
    Task<RpcResult<StashDepositResponse>> FindItemReturn(Guid cardId, string key, string token);
    Task<RpcResult<CampaignClockResponse>> GetCampaignClock(Guid campaignId, string token);
    Task<RpcResult<CampaignClockResponse>> AdvanceCampaignClock(Guid campaignId, double seconds, string token);
    Task<RpcResult<CampaignResponse>> SetCampaignSessionSettings(Guid campaignId, bool? carryingAffectsMovement, bool? requireSpellComponents, string token,
        bool? heroicOnFailure = null, bool? manySlotsATurn = null);
    Task<RpcResult<CampaignClockResponse>> ForceReleaseCampaignClock(Guid campaignId, string token);
    Task<RpcResult<CardResponse>> SetItemPickable(Guid cardId, Guid[] userIds, string token);
    Task<RpcResult<CardResponse>> PickItemCard(Guid cardId, Guid characterId, string token, int? quantity = null, string? key = null);
    // An item's method whose parameters and answer are the service's own: passed through as JSON.
    Task<RpcResult<JsonElement>> Item(string method, Dictionary<string, object> parameters, string token);
    Task<RpcResult<ItemCardSourceResponse>> GetItemCardSource(Guid cardId, string? requestKey, string token);
    Task<RpcResult<CardResponse>> LinkItemCardSource(ItemCardLink link, string token);
    Task<RpcResult<NpcCopyAbandoned>> AbandonItemCopy(Guid cardId, Guid itemId, long revision, string token);
    Task<RpcResult<HistoryResponse>> ListCampaignHistory(Guid campaignId, string? kind, string? exceptKind, Guid? actorId, DateOnly? from, DateOnly? to, int page, int pageSize, string token);

    Task<RpcResult<StashDepositResponse>> GetStashTransfer(Guid receiptId, string token);
    Task<RpcResult<StashDepositsResponse>> ListStashDeposits(Guid cardId, string token);
    Task<RpcResult<StashDepositResponse>> FindStashDeposit(Guid cardId, StashDepositIntent input, string key, string token);
    Task<RpcResult<StashDepositResponse>> SubmitStashDeposit(Guid cardId, StashDepositIntent input, string key, string token);
    Task<RpcResult<StashDepositResponse>> DecideStashDeposit(Guid depositId, bool approve, string token, string? reason = null);
    Task<RpcResult<StashesResponse>> ListStashes(Guid campaignId, string token);
    Task<RpcResult<StashResponse>> CreateStashCard(Guid campaignId, Guid? chapterId, string title, string? content, string? contentFormat, string token);
    Task<RpcResult<StashResponse>> GetStash(Guid cardId, string token);
    Task<RpcResult<ItemRequestResponse>> RequestItemTake(Guid cardId, Guid characterId, string key, string token, int? quantity = null, string? note = null);
    Task<RpcResult<ItemRequestResponse>> FindItemTake(Guid cardId, Guid characterId, string key, string token, int? quantity = null);
    Task<RpcResult<StashResponse>> SetStashApproval(Guid cardId, bool requireApproval, string token);
    Task<RpcResult<StashResponse>> SetStashItemsVisibility(Guid cardId, Guid[] itemIds, bool isOpen, string token);
    Task<RpcResult<ItemRequestResponse>> ApproveItemTake(Guid requestId, string token);
    Task<RpcResult<ItemRequestResponse>> RejectItemTake(Guid requestId, string token, string? reason = null);
    Task<RpcResult<StashResponse>> AddStashCoins(Guid cardId, Dictionary<string, int> coins, string token);
    Task<RpcResult<StashResponse>> SpendStashCoins(Guid cardId, Dictionary<string, int> coins, string token);
    Task<RpcResult<StashResponse>> GiveStashCoinsToCharacter(Guid cardId, Guid characterId, Dictionary<string, int> coins, string token);

    Task<RpcResult<CardResponse>> CreateShopCard(Guid campaignId, Guid? chapterId, string title, string? content, string? contentFormat, string token);
    Task<RpcResult<CardResponse>> UpdateShopCard(Guid cardId, string? title, string? content, string? contentFormat, JsonElement? meta, string token);
    Task<RpcResult<ShopGoodsResponse>> ListShopGoods(Guid cardId, string token, Guid? characterId = null);
    Task<RpcResult<ShopGoodResponse>> AddShopGood(Guid cardId, Guid refId, int priceCoins, int? sellPriceCoins, int? stock, bool isBuyable, bool isSellable, string token);
    Task<RpcResult<ShopGoodResponse>> UpdateShopGood(Guid goodId, int? priceCoins, JsonElement sellPriceCoins, JsonElement stock, bool? isBuyable, bool? isSellable, int? order, string token, JsonElement restockTo = default, bool useCatalogPrice = false);
    Task<RpcResult<DefaultRpcResponse>> RemoveShopGood(Guid goodId, string token);
    Task<RpcResult<ShopPurchaseResponse>> BuyFromShop(Guid cardId, Guid goodId, int quantity, Guid? characterId, string token, Guid? stashId = null, string? idempotencyKey = null);
    Task<RpcResult<ShopPurchaseResponse>> SellToShop(Guid cardId, Guid itemCardId, string token, Guid? stashId = null, string? idempotencyKey = null);
    Task<RpcResult<ShopGoodResponse>> SetShopOffer(Guid goodId, Guid targetUserId, int priceCoins, string token);
    Task<RpcResult<ShopPurchaseResponse>> RejectPurchase(Guid purchaseId, string? reason, string token);
    Task<RpcResult<ShopPurchaseResponse>> CancelPurchase(Guid purchaseId, string token);
    Task<RpcResult<FindShopPurchaseResponse>> FindShopRequest(Guid cardId, string command, Dictionary<string, object?> input, string key, string token);
    Task<RpcResult<ShopPurchaseResponse>> GetShopPurchase(Guid purchaseId, string token);
    Task<RpcResult<PaginationResponse<ShopPurchaseData>>> ListShopPurchases(Guid campaignId, int page, int pageSize, string? status, string token);
    Task<RpcResult<DefaultRpcResponse>> DeleteShopCard(Guid cardId, string token);
    Task<RpcResult<ShopSaleQuoteResponse>> GetShopSaleQuote(Guid cardId, Guid itemRefId, string token);
    Task<RpcResult<ThreadResponse>> EditThread(Guid threadId, string title, string token);
    Task<RpcResult<DefaultRpcResponse>> DeleteThread(Guid threadId, string token);
    Task<RpcResult<ShopPurchaseResponse>> SellPersonalItem(Guid cardId, Guid characterId, Guid itemRefId, Guid? instanceId, int quantity, string key, string token);
    Task<RpcResult<ShopPurchaseResponse>> ApprovePurchase(Guid purchaseId, string token);

    Task<RpcResult<CardResponse>> CreateSceneCard(Guid campaignId, Guid? chapterId, string sceneType, Guid? mapId, string? levelId, string title, string? content, string? contentFormat, string token);
    Task<RpcResult<CardResponse>> SetSceneRevealed(Guid cardId, bool isPublic, string token);
    Task<RpcResult<CardResponse>> SetSceneComposition(Guid cardId, List<SceneNpcEntry> npcs, List<SceneItemEntry> items, string token);
    Task<RpcResult<CardResponse>> DeleteSceneCard(Guid cardId, string token);

    Task<RpcResult<ThreadsResponse>> ListCampaignThreads(Guid campaignId, Guid? chapterId, int page, int pageSize, string token);
    Task<RpcResult<ThreadViewResponse>> GetThread(Guid threadId, int page, int pageSize, string token);
    Task<RpcResult<ThreadResponse>> CreateThread(Guid campaignId, Guid? chapterId, string title, string visibility, string token);
    Task<RpcResult<PostResponse>> PostReply(Guid threadId, string body, Guid? replyToId, string? bodyFormat, string token);
    Task<RpcResult<PostResponse>> EditPost(Guid postId, string body, string? bodyFormat, string token);
    Task<RpcResult<PostResponse>> DeletePost(Guid postId, string token);
    Task<RpcResult<ThreadResponse>> SetThreadPinned(Guid threadId, bool isPinned, string token);
    Task<RpcResult<ThreadResponse>> SetThreadLocked(Guid threadId, bool isLocked, string token);
    Task<RpcResult<ThreadResponse>> SetThreadHidden(Guid threadId, bool isHidden, string token);
    Task<RpcResult<ThreadReadResponse>> MarkThreadRead(Guid threadId, string token);
    Task<RpcResult<UnreadCountsResponse>> GetUnreadCounts(Guid campaignId, string token);
    Task<RpcResult<CardResponse>> UpdateCampaignCard(Guid cardId, string? title, string? content, string? contentFormat, JsonElement? meta, string? backgroundColor, int? order, string token);
    Task<RpcResult<CardResponse>> SetCampaignCardVisibility(Guid cardId, bool isPublic, string token);
    Task<RpcResult<CardResponse>> SetCampaignCardChapter(Guid cardId, Guid? chapterId, string token);
    Task<RpcResult<CardResponse>> CopyNpcCard(Guid cardId, Guid? chapterId, string token);
    Task<RpcResult<DefaultRpcResponse>> GrantCampaignCardAccess(Guid cardId, Guid targetUserId, string token);
    Task<RpcResult<DefaultRpcResponse>> RevokeCampaignCardAccess(Guid cardId, Guid targetUserId, string token);
    Task<RpcResult<DefaultRpcResponse>> ReorderCampaignCards(Guid campaignId, Guid? chapterId, List<string> orderedIds, string token);

    Task<RpcResult<CampaignImageResponse>> UploadCampaignImage(Guid campaignId, string mimeType, string data, string token);
    Task<RpcResult<CampaignImageContentResponse>> GetCampaignImage(Guid imageId, string token);

    // A campaign's characters and its milestone advancement (P-06 / P-07).
    Task<RpcResult<CampaignCharactersResponse>> ListCampaignCharacters(Guid campaignId, string token);
    Task<RpcResult<CampaignResponse>> SetHitPointsMode(Guid campaignId, string mode, string token);
    Task<RpcResult<CampaignCharacterResponse>> CampaignCharacterAction(string method, Guid campaignId, Guid characterId, string token,
        Guid? operationId, int? expectedEpoch, Guid? sourceRequestId);
    // Experience mode (P-06): the game master's awards, once per AwardId.
    Task<RpcResult<CampaignResponse>> SetProgressionMode(Guid campaignId, string mode, string token);
    Task<RpcResult<ExperienceAwardResponse>> AwardExperience(Guid campaignId, Guid awardId, int amount, string? reason, List<Guid> characterIds, bool all, string token);
    Task<RpcResult<ExperienceAwardsResponse>> ListExperienceAwards(Guid campaignId, string token);

    // Adventure plans (stage 08): the plan travels as campaign-service wrote it.
    // Stage 09 (09-contract.md §5): permissions. The membership snapshot stays the session service's.
    Task<RpcResult<JsonElement>> GetMyPermissions(PlanCall call, string token);
    Task<RpcResult<JsonElement>> GetPermissionRegistry(string token);
    Task<RpcResult<JsonElement>> ListCoMasters(PlanCall call, string token);
    Task<RpcResult<JsonElement>> SetMemberPermissions(PlanCall call, string token);
    Task<RpcResult<JsonElement>> ListPermissionChanges(PlanCall call, string token);
    Task<RpcResult<JsonElement>> SearchCampaign(PlanCall call, string token);
    Task<RpcResult<JsonElement>> ListBacklinks(PlanCall call, string token);
    Task<RpcResult<JsonElement>> ListPins(PlanCall call, string token);
    Task<RpcResult<JsonElement>> Pin(PlanCall call, string token);
    Task<RpcResult<JsonElement>> Unpin(PlanCall call, string token);
    Task<RpcResult<JsonElement>> BulkCards(PlanCall call, string token);
    Task<RpcResult<JsonElement>> ListPlans(PlanCall call, string token);
    Task<RpcResult<JsonElement>> GetPlan(PlanCall call, string token);
    Task<RpcResult<JsonElement>> CreatePlan(PlanCall call, string token);
    Task<RpcResult<JsonElement>> UpdatePlan(PlanCall call, string token);
    Task<RpcResult<JsonElement>> DeletePlan(PlanCall call, string token);
    Task<RpcResult<JsonElement>> CompletePlan(PlanCall call, string token);
    Task<RpcResult<JsonElement>> ArchivePlan(PlanCall call, string token);
    Task<RpcResult<JsonElement>> RestorePlan(PlanCall call, string token);
    Task<RpcResult<JsonElement>> AddPlanStep(PlanCall call, string token);
    Task<RpcResult<JsonElement>> UpdatePlanStep(PlanCall call, string token);
    Task<RpcResult<JsonElement>> RemovePlanStep(PlanCall call, string token);
    Task<RpcResult<JsonElement>> ReorderPlanSteps(PlanCall call, string token);
    Task<RpcResult<JsonElement>> SetPlanStepState(PlanCall call, string token);
    Task<RpcResult<JsonElement>> SetPlanCurrentStep(PlanCall call, string token);
    Task<RpcResult<JsonElement>> AddPlanMaterial(PlanCall call, string token);
    Task<RpcResult<JsonElement>> UpdatePlanMaterial(PlanCall call, string token);
    Task<RpcResult<JsonElement>> RemovePlanMaterial(PlanCall call, string token);
    Task<RpcResult<JsonElement>> ReorderPlanMaterials(PlanCall call, string token);
    Task<RpcResult<JsonElement>> WrapPlanEpisode(PlanCall call, string token);
    Task<RpcResult<JsonElement>> UpdatePlanEpisode(PlanCall call, string token);
    Task<RpcResult<JsonElement>> PublishPlanEpisodeRecap(PlanCall call, string token);
    Task<RpcResult<JsonElement>> GetSessionPlans(PlanCall call, string token);
    Task<RpcResult<JsonElement>> SetSessionActivePlan(PlanCall call, string token);
    Task<RpcResult<JsonElement>> ClosePlanEpisodesForSession(PlanCall call, string token);
    Task<RpcResult<JsonElement>> ListCardPlanUsages(PlanCall call, string token);
}

public record CampaignResponse(CampaignData Campaign);
public record CampaignCopyEntry(string Kind, Guid From, Guid To);
public record CampaignCopyLevel(Guid From, Guid To);
// A world copied, among the copies too: what has become of its layers and objects, old to new.
public record CampaignCopyWorld(Guid From, Guid To, Dictionary<Guid, Guid> Layers, Dictionary<Guid, Guid> Objects);
// Shelf: whose the copies of a published version are, nobody's at all.
public record CampaignThings(CampaignCopyEntry[]? Copies = null, CampaignCopyLevel[]? Levels = null, CampaignCopyWorld[]? Worlds = null, Guid? Shelf = null);
public record CampaignsResponse(List<CampaignData> Campaigns);
public record MembersResponse(List<MemberData> Members);
public record ChapterResponse(ChapterData Chapter);
public record ChaptersResponse(List<ChapterData> Chapters);
public record NoteResponse(NoteData Note);
public record NotesResponse(List<NoteData> Notes);
public record CardResponse(CampaignCardData Card);
public record CampaignClockResponse(CampaignClockData Clock);
// SessionId: the session holding the clock (its table moves it), none out of a session.
public record CampaignClockData(string CampaignId, double GameSeconds, long ClockVersion, string? SessionId, int LeaseEpoch);
public record CardsResponse(List<CampaignCardData> Items, int Page = 1, int PageSize = 50,
    int Total = 0, int PagesCount = 1, bool HasNextPage = false);
public record HistoryResponse(List<HistoryEntryData> Items);
public record StashResponse(StashData Stash);
public record StashesResponse(List<StashData> Stashes);
public record ItemRequestResponse(ItemRequestData ItemRequest);
public record ShopGoodResponse(ShopGoodData ShopGood);
public record ShopGoodsResponse(List<ShopGoodData> Goods);
public record ShopPurchaseResponse(ShopPurchaseData ShopPurchase);
public record FindShopPurchaseResponse(ShopPurchaseData? ShopPurchase);
public record CampaignCharacterResponse(CampaignCharacterData Character);
public record CampaignCharactersResponse(List<CampaignCharacterData> Characters);
// A campaign's character as character-service last told it (P-06): status member / released / asking /
// admitted; GrantPending — a level granted and not taken yet; Note — why the last request was refused;
// PendingRequest — the GM's request still waiting for character-service's answer (Sent: false — not
// out yet, it goes out again by itself).
public record CampaignCharacterData(string CampaignId, string CharacterId, string UserId, string Name, int Level, string Status,
    bool GrantPending, string? Note, DateTime? UpdatedAt, CampaignCharacterRequestData? PendingRequest = null,
    // P-06: its experience as character-service last told it, what its current level needs and its next (null at the
    // highest), and what gave the standing grant ("milestone" / "experience").
    int Experience = 0, int? NextLevelExperience = null, string? GrantSource = null, int? LevelExperience = null,
    int Epoch = 0, Guid? SourceRequestId = null,
    // Its player lets the GM put it on the table without them.
    bool MasterMayPlay = false);
// Kind "award" / "correction" / "baseline"; a target's Status pending / applied / refused, Change what it really moved.
public record ExperienceAwardResponse(ExperienceAwardData Award);
public record ExperienceAwardsResponse(List<ExperienceAwardData> Awards);
public record ExperienceAwardData(string Id, string CampaignId, string Kind, int? Amount, string? Reason, string AwardedBy, DateTime? CreatedAt,
    List<ExperienceAwardTargetData> Targets);
public record ExperienceAwardTargetData(string CharacterId, string? Name, string Status, int? Change, int? ExperienceAfter, string? Note);
public record CampaignCharacterRequestData(string Id, string Kind, bool Sent, DateTime? RequestedAt);
// A scene's composition: how many of an NPC and how many of a workshop item the encounter holds.
public record SceneNpcEntry(Guid NpcId, int Count);
public record SceneItemEntry(Guid RefId, int Quantity);
public record ThreadResponse(ThreadData Thread);
public record ThreadsResponse(List<ThreadData> Items);
public record PostResponse(PostData Post);
public record ThreadReadResponse(string ThreadId, DateTime? LastReadAt);
public record UnreadCountsResponse(int Total, int Campaign, List<ChapterUnreadData> Chapters);
public record ChapterUnreadData(string ChapterId, int Unread);
// The thread screen in one answer: the topic and a window of its messages (oldest first among themselves).
public record ThreadViewResponse(ThreadData Thread, List<PostData> Posts, int Page, int PageSize, bool HasNextPage, int PagesCount, JsonElement? Polls = null);

public record CampaignData(
    string Id,
    string Title,
    string? Description,
    string CreatedBy,
    string Status,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    List<MemberData>? Members = null,
    // How a level the campaign grants finds its hit points: "fixed" (the default) or "roll" (P-07).
    string HitPointsMode = "fixed",
    // "milestone" (the default: the GM grants levels) or "experience" (P-06).
    string ProgressionMode = "milestone",
    // What the campaign's next session opens with (I-12, F-02).
    SessionSettingsData? SessionSettings = null,
    // Whoever asks to join is let in at once.
    bool AutoAdmit = false,
    // Shown to the community, and since when its version there; taken from another author, it can't be. All null to whoever is not its creator.
    bool? IsPublished = null,
    DateTime? PublishedAt = null,
    bool? IsTaken = null);

public record SessionSettingsData(bool CarryingAffectsMovement = true, bool RequireSpellComponents = false,
    bool HeroicOnFailure = false, bool ManySlotsATurn = false);

public record MemberData(string UserId, string Role, string? Username = null, bool IsPlayer = false);

public record ChapterData(
    string Id,
    string CampaignId,
    string? ParentId,
    string Title,
    string? Content,
    string? ContentFormat,
    int Order,
    bool IsVisibleToAll,
    bool IsCurrent,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    List<ChapterData>? Children = null,
    List<NoteData>? Notes = null,
    List<ChapterAccessUserData>? AccessUsers = null,
    int Revision = 1);

public record ChapterAccessUserData(string UserId, string? UserName);

public record CampaignImageResponse(CampaignImageData Image);
public record CampaignImageContentResponse(CampaignImageContentData Image);

public record CampaignImageData(string Id, string CampaignId, string MimeType, DateTime CreatedAt);
public record CampaignImageContentData(string Id, string MimeType, string Data);

public record NoteData(
    string Id,
    string ChapterId,
    string AuthorId,
    string Title,
    string? Content,
    string? ContentFormat,
    bool IsPublic,
    int Order,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    List<ChapterAccessUserData>? AccessUsers = null,
    string? BackgroundColor = null);

// A campaign card: a note with a kind, an optional reference to a workshop entry and kind-specific
// meta. The optional fields trail: AccessUsers arrives only for a loaded relation, and RefData is the
// projection the campaign service builds for this reader (stage 01: an NPC's name, creature type,
// portrait; the stat block for the game master only).
public record CampaignCardData(
    string Id,
    string CampaignId,
    string? ChapterId,
    string? ParentId,
    string Kind,
    string? RefId,
    string? RefName,
    bool RefDeleted,
    JsonElement? Meta,
    string Title,
    string? Content,
    string? ContentFormat,
    bool IsPublic,
    string? BackgroundColor,
    int Order,
    string AuthorId,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    List<ChapterAccessUserData>? AccessUsers = null,
    JsonElement? RefData = null,
    // A tree only: the item cards of a container ride inside it, and the depth is two.
    List<CampaignCardData>? Children = null,
    string? RefCatalogKey = null,
    // An item: whether the players see it in its stash. Only its masters are told.
    bool? OpenInStash = null,
    // An NPC or an item that has no source yet. Only those who see the source are told.
    bool? IsDraft = null,
    // An item nobody has identified. Unidentified and Real, what the players are shown and what it is, only its masters are told.
    bool IsUnidentified = false, JsonElement? Unidentified = null, JsonElement? Real = null);

// What an NPC card points at. Applied: the request of the given key has moved it already.
public record NpcCardSourceData(Guid CampaignId, Guid? NpcId, Guid? OwnerId, long? Revision, int Cards, bool Applied, JsonElement? StatBlock);
public record NpcCardSourceResponse(NpcCardSourceData Source);
public record NpcCopyAbandoned(bool Linked);
// What an item card points at (of an unidentified one, the real item).
public record ItemCardSourceData(Guid CampaignId, Guid? ItemId, Guid? OwnerId, long? Revision, int Cards, bool Applied);
public record ItemCardSourceResponse(ItemCardSourceData Source);
public record ItemCardLink(Guid CardId, Guid? FromItemId, string RequestKey, string? FromName, Guid ItemId, long Revision, string Name);
public record NpcCardLink(Guid CardId, Guid? FromNpcId, string RequestKey, string? FromName, Guid NpcId, long Revision, JsonElement StatBlock, JsonElement Computed);

// One line of the campaign journal: what happened, who did it, and between what (fromRef/toRef hold a
// card, a character or the chest; payload carries the numbers — quantity, price, name).
public record HistoryEntryData(
    string Id,
    string CampaignId,
    string Kind,
    string SubjectType,
    string? SubjectId,
    string ActorId,
    string? ActorName,
    string? FromRef,
    string? ToRef,
    JsonElement? Payload,
    DateTime CreatedAt);

// A party stash is a card of its own kind: the cash box (coins), whether taking needs the master's
// approval, and what lies in it. Items arrive as the card tree of 02 (a stash holds containers, a
// container holds items); a treasury answer carries the coins only, so Items stays null there.
public record StashData(
    string Id,
    string CampaignId,
    string? ChapterId,
    string Kind,
    string Title,
    string? Content,
    string? ContentFormat,
    bool IsPublic,
    string? BackgroundColor,
    int Order,
    string AuthorId,
    StashCoinsData Coins,
    bool RequireApproval,
    string? TransferStatus,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    List<CampaignCardData>? Items = null,
    List<ChapterAccessUserData>? AccessUsers = null,
    List<ItemRequestData>? Requests = null,
    string? ImageId = null,
    // The member who decides on what is taken; the weight in pounds of what the reader is shown.
    string? TreasurerId = null, double? Weight = null);

public record StashCoinsData(int Cp, int Sp, int Ep, int Gp, int Pp);

// A request to take something out of a stash (in later stages — a purchase or a sale) and its decision.
public record ItemRequestData(
    string Id,
    string CampaignId,
    string CardId,
    string UserId,
    string? CharacterId,
    string Type,
    string Status,
    string? DecidedBy,
    DateTime? DecidedAt,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    string? ItemName = null, int? Quantity = null, string? Note = null, string? Reason = null, string? ItemCatalogKey = null);

// A good of a shop: a workshop type with the price the server decided for this reader (their own offer
// first, the base price otherwise) and how many are left (a null stock means "as many as anybody wants").
public record ShopGoodData(
    string Id,
    string ShopCardId,
    string RefId,
    string? RefName,
    double? RefCost,
    int Price,
    int? OfferPrice,
    int EffectivePrice,
    int? SellPrice,
    int? Stock,
    bool IsBuyable,
    bool IsSellable,
    int Order,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    int PackSize = 1,
    int? SellPriceOverride = null,
    string? ImagePath = null,
    string? ItemType = null,
    string? RefCatalogKey = null,
    // False: the price is the catalog's with the shop's markup.
    bool IsOwnPrice = true, int? RestockTo = null, string? Rarity = null, string? CatalogCategory = null);

// A thread of a chapter or of the campaign itself, with what the list needs (messages, last activity) and,
// for a reader, how much of it is still unread.
public record ThreadData(
    string Id,
    string CampaignId,
    string? ChapterId,
    string Title,
    string CreatedBy,
    string? CreatedByName,
    bool IsPinned,
    bool IsLocked,
    bool IsHidden,
    string Visibility,
    DateTime? LastPostAt,
    int? PostCount,
    int? UnreadCount,
    DateTime CreatedAt,
    DateTime UpdatedAt);

// A message of a thread: plain or rich text (BodyFormat says which) and the moment it was last edited.
// A deleted message keeps its place with no text.
public record PostData(
    string Id,
    string ThreadId,
    string AuthorId,
    string? AuthorName,
    string? Body,
    string? BodyFormat,
    string? ReplyToId,
    bool IsDeleted,
    DateTime? EditedAt,
    DateTime CreatedAt,
    DateTime UpdatedAt);

// One attempt to buy from (or sell to) a shop and where it stands: pending, completed or failed with the
// reason the player sees. ErrorData: its code and args; null for the master's own words.
public record ShopPurchaseData(
    string Id,
    string CampaignId,
    string ShopCardId,
    string UserId,
    string? CharacterId,
    // Null: the item's card is renamed and the reader may not know what it is.
    string? RefId,
    string? ItemCardId,
    int Quantity,
    int Price,
    string Type,
    string Status,
    string? Error,
    string? ApprovedBy,
    DateTime? ApprovedAt,
    DateTime? PublishedAt,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    string? StashId = null,
    string? GoodId = null,
    string Phase = "awaiting",
    JsonElement? Snapshot = null,
    string? DecisionActorId = null,
    DateTime? DecisionAt = null,
    JsonElement? ErrorData = null,
    // A line of a basket; Asked: what was asked for, when less was approved.
    string? DealId = null, string? ServiceId = null, int? UnitPrice = null, JsonElement? Asked = null, string? WaitsFor = null,
    int? ReservedCopper = null, JsonElement? Service = null, JsonElement? Effect = null, bool ByHand = false);

public record StashDepositIntent(Guid CharacterId, Guid ItemRefId, Guid? InstanceId, int Quantity);
public record StashDepositResponse(StashDepositData? StashDeposit);
public record StashDepositsResponse(List<StashDepositData> StashDeposits);
public record StashDepositData(string Id, string CampaignId, string StashId, string UserId,
    string CharacterId, string? ItemRefId, string? InstanceId, int Quantity, string ItemName,
    string OperationKey, string Status, string? TransferId, string? CardId, string? Error,
    string? DecidedBy, DateTime? DecidedAt, DateTime CreatedAt, DateTime UpdatedAt, string? CharacterName = null, string Direction = "deposit",
    string? ItemCatalogKey = null, JsonElement? ErrorData = null);


public record ShopSaleQuoteData(int? BasePrice, int? Price, int PackSize, string? PriceSource, string? UnavailableReason,
    JsonElement? UnavailableReasonData = null);
public record ShopSaleQuoteResponse(ShopSaleQuoteData SaleQuote);
