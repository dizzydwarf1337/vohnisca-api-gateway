namespace Application.Core.Validation;

// The operations a campaign journal knows (App\Enums\HistoryKind on the campaign service). The names
// travel over the wire and are frozen: a kind is added together with the stage that writes it.
public static class HistoryKinds
{
    public const string CardAttached = "card-attached";
    public const string CardDetached = "card-detached";
    public const string ItemFound = "item-found";
    public const string ItemGiven = "item-given";
    public const string ItemReturned = "item-returned";
    public const string ItemTakenBack = "item-taken-back";
    public const string ItemDelivered = "item-delivered";
    public const string ItemIdentified = "item-identified";
    public const string CurseRevealed = "curse-revealed";
    public const string ItemDropped = "item-dropped";
    public const string Purchase = "purchase";
    public const string Sale = "sale";
    public const string Deal = "deal";
    public const string ServiceDone = "service-done";
    public const string Haggle = "haggle";
    public const string HeroTransfer = "hero-transfer";
    public const string CoinsAdded = "coins-added";
    public const string CoinsSpent = "coins-spent";
    public const string Revealed = "revealed";
    public const string ApprovalRequested = "approval-requested";
    public const string ApprovalGranted = "approval-granted";
    public const string ApprovalRejected = "approval-rejected";
    public const string TransferPending = "transfer-pending";
    public const string TransferFailed = "transfer-failed";
    public const string TransferDone = "transfer-done";
    public const string LevelGranted = "level-granted";
    public const string CharacterReleased = "character-released";
    public const string CharacterAdmitted = "character-admitted";
    public const string CharacterRejected = "character-rejected";
    public const string ChapterOpened = "chapter-opened";
    public const string QuestOpened = "quest-opened";
    public const string QuestDone = "quest-done";
    public const string QuestFailed = "quest-failed";
    public const string QuestDeclined = "quest-declined";
    public const string NpcDied = "npc-died";
    public const string NpcRevived = "npc-revived";
    public const string GameScheduled = "game-scheduled";
    public const string GameMoved = "game-moved";
    public const string GameCancelled = "game-cancelled";
    public const string MemberJoined = "member-joined";
    public const string NpcTalked = "npc-talked";
    public const string ThreadStarted = "thread-started";
    public const string PollOpened = "poll-opened";
    public const string CheckRolled = "check-rolled";
    public const string MasterEntry = "master-entry";
    public const string MapLandOpened = "map-land-opened";
    public const string MapMarkerOpened = "map-marker-opened";
    public const string PartyArrived = "party-arrived";

    public static readonly string[] All =
    [
        CardAttached, CardDetached, ItemFound, ItemGiven, ItemReturned,
        ItemTakenBack, ItemDelivered, ItemIdentified, CurseRevealed, ItemDropped,
        Purchase, Sale, Deal, ServiceDone, Haggle, HeroTransfer, CoinsAdded, CoinsSpent, Revealed,
        ApprovalRequested, ApprovalGranted, ApprovalRejected,
        TransferPending, TransferFailed, TransferDone,
        LevelGranted, CharacterReleased, CharacterAdmitted, CharacterRejected,
        ChapterOpened, QuestOpened, QuestDone, QuestFailed, QuestDeclined,
        NpcDied, NpcRevived, GameScheduled, GameMoved, GameCancelled,
        MemberJoined, NpcTalked, ThreadStarted, PollOpened, CheckRolled, MasterEntry,
        MapLandOpened, MapMarkerOpened, PartyArrived,
    ];

    public static bool IsKnown(string? kind) => kind is null || All.Contains(kind);
}
