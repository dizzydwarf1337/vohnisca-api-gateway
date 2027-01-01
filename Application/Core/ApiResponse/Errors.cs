namespace Application.Core.ApiResponse;

// The gateway's own refusals. A code is what the client translates and branches on: once released, neither it nor the names
// of its args change. The same meaning in a service has the same code.
public static class Errors
{
    public static readonly ApiError Unauthorized = ApiError.Of("common.unauthorized", "Unauthorized");
    public static readonly ApiError Unexpected = ApiError.Of("common.unexpected", "An unexpected error occurred");
    public static readonly ApiError ServiceUnavailable = ApiError.Of("common.service-unavailable", "The service is unavailable");
    public static readonly ApiError InvalidRequest = ApiError.Of("common.invalid-request", "The request is invalid");
    public static readonly ApiError RepeatKey = ApiError.Of("common.repeat-key", "Idempotency-Key must be a UUID. Refresh the form before starting an operation; retry an uncertain operation with its original key.");
    public static readonly ApiError PreviewDenied = ApiError.Of("preview.denied", "preview.denied: a preview is read-only");

    public static readonly ApiError ValidationFailed = ApiError.Of("validation.failed", "Validation failed");
    public static readonly ApiError Required = ApiError.Of("validation.required", "The field is required");

    public static readonly ApiError CardNotFound = ApiError.Of("card.not-found", "Card not found");
    public static readonly ApiError NpcChanged = ApiError.Of("npc.changed", "This NPC has been changed since you opened it");
    public static ApiError SourceShared(int count) => ApiError.Of("card.source-shared", $"{count} cards have this NPC: change them all or this one only", new { Count = count });
    public static readonly ApiError ItemChanged = ApiError.Of("item.changed", "This item has been changed since you opened it");
    public static ApiError ItemShared(int count) => ApiError.Of("card.item-shared", $"{count} cards have this item: change them all or this one only", new { Count = count });
    public static readonly ApiError ChapterNotFound = ApiError.Of("chapter.not-found", "Chapter not found");
    public static readonly ApiError CharacterNotFound = ApiError.Of("character.not-found", "Character not found");
    public static readonly ApiError CharacterNotYours = ApiError.Of("character.not-yours", "The character belongs to another user");
    public static readonly ApiError CharacterNotInCampaign = ApiError.Of("character.not-in-campaign", "The character must belong to this campaign");
    public static readonly ApiError PlayerRequired = ApiError.Of("campaign.player-required", "Player participation required");

    public static readonly ApiError ItemUnavailable = ApiError.Of("inventory.item-unavailable", "Choose a resolved, unequipped inventory item");
    public static readonly ApiError ShopRecipient = ApiError.Of("shop.choose-recipient", "Choose one character or stash");
    public static readonly ApiError HeldItemUnavailable = ApiError.Of("shop.held-item-unavailable", "The held item is unavailable");
    public static readonly ApiError StashItemAndQuantity = ApiError.Of("stash.choose-item-and-quantity", "Choose an exact source item and a positive quantity");
    public static readonly ApiError StashItemAndCharacter = ApiError.Of("stash.choose-item-and-character", "Choose an item and a character");
    public static readonly ApiError ItemNotHeld = ApiError.Of("stash.item-not-held", "The item is not held by a character");
    public static readonly ApiError ReturnDenied = ApiError.Of("stash.return-denied", "Only the holder's player or a master who may hand out items returns it");

    public static readonly ApiError SessionNotOpen = ApiError.Of("session.not_open", "session.not_open: The session is not this campaign's open session");
    public static readonly ApiError SessionStillOpen = ApiError.Of("session.still_open", "session.still_open: The session is still open");
    public static readonly ApiError SessionNotInArchive = ApiError.Of("session.not_in_archive", "session.not_in_archive: The session is not in the campaign's archive; say how it ended");

    public static ApiError ArchiveUnavailable(ApiError? reason)
        => ApiError.Of("session.archive_unavailable", $"session.archive_unavailable: The session archive could not be read; try again ({reason})",
            reason is null ? null : new { Reason = new { reason.Code, reason.Args, reason.Text } });

    public static readonly ApiError ImageUnavailable = ApiError.Of("image.unavailable", "Picture unavailable.");
    public static readonly ApiError ImageSource = ApiError.Of("image.choose-source", "Choose one picture from the library or upload a file.");
    public static readonly ApiError ImageTooLarge = ApiError.Of("image.too-large", "Choose a picture up to 10 MiB.", new { Max = 10 });
    public static readonly ApiError ImageEmpty = ApiError.Of("image.empty", "Choose a non-empty image up to 10 MiB.");
    public static readonly ApiError ImageFormat = ApiError.Of("image.wrong-format", "Choose a JPEG, PNG, GIF or WebP.");
    public static readonly ApiError ImageFormatMismatch = ApiError.Of("image.format-mismatch", "Choose a JPEG, PNG, GIF or WebP matching its file type.");
    public static readonly ApiError ImageAnimated = ApiError.Of("image.animated", "Choose a still image. Animated pictures are not supported.");
    public static readonly ApiError ImageDimensions = ApiError.Of("image.too-many-pixels", "The image must be at most 32 MP and 8192 pixels per side.", new { MaxMegapixels = 32, MaxSide = 8192 });
    public static readonly ApiError ImageUnreadable = ApiError.Of("image.unreadable", "Could not decode this picture. Choose a valid JPEG, PNG, GIF or WebP.");
    public static readonly ApiError ImageNotOptimized = ApiError.Of("image.not-optimized", "Could not optimize this image safely. Choose another picture.");
    public static readonly ApiError ImageBusy = ApiError.Of("image.busy", "Image processing is busy. Please retry.");
    public static readonly ApiError ImageTags = ApiError.Of("image.wrong-tags", "Use up to 12 tags of 1–40 characters each.", new { Max = 12, MaxLength = 40 });
    public static readonly ApiError ImageNameRequired = Required.Saying("Enter a picture name of up to 100 characters.");
    public static readonly ApiError ImageNameTooLong = ApiError.Of("validation.too-long", "Enter a picture name of up to 100 characters.", new { Max = 100 });
    // The workshop's and the campaign service's own codes for the same refusals (world-map.bad-tile, map.invalid-rect).
    public static readonly ApiError WorldMapTile = ApiError.Of("world-map.bad-tile", "A tile is a WebP of up to 512 px a side and 300 KB", new { Side = 512, Kilobytes = 300 });
    public static readonly ApiError WorldMapTileCount = ApiError.Of("validation.out-of-range", "Send 1 to 16 tiles at a time, one file for each", new { Min = 1, Max = 16 });
    public static readonly ApiError MapRect = ApiError.Of("map.invalid-rect", "A rectangle of chunks is cx0, cy0, cx1, cy1.");
    public static readonly ApiError MapCardWorld = InvalidRequest.Saying("Choose a world or describe a new one");
    public static readonly ApiError MapObjectRefs = InvalidRequest.Saying("Places are cardId:objectId pairs, comma-separated");

    public static readonly ApiError ImageListFailed = ApiError.Of("image.list-failed", "Could not list pictures.");
    public static readonly ApiError ImageSaveFailed = ApiError.Of("image.save-failed", "Could not save this picture.");
    public static readonly ApiError ImageTagsFailed = ApiError.Of("image.tags-failed", "Could not update tags.");
}
