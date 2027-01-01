using System.Globalization;
using System.Text.Json.Nodes;
using Application.Core.ApiResponse;
using ImageMagick;
using vohnisca_api_gateway.Controllers.User.WorkshopService;

namespace vohnisca_api_gateway.Core.Requests;

public static class WorldMapInput
{
    private const int MaxTiles = 16, MaxTileSide = 512, MaxTileBytes = 300 * 1024;

    // Nullable: a place left out would read as 0/0/0 and take that tile's place in the set.
    public sealed record TilePlace(int? Z, int? X, int? Y);
    public sealed record TilesPayload(Guid? LayerId, List<TilePlace>? Tiles);

    // "cx0,cy0,cx1,cy1" in chunks, negative ones too. None: the whole layer. A rect that doesn't read is refused rather than
    // dropped: dropped, it would be the whole layer too.
    public static bool TryRect(string? text, out int[]? rect)
    {
        rect = null;
        if (string.IsNullOrEmpty(text)) return true;
        var parts = text.Split(',');
        var values = new int[parts.Length];
        for (var i = 0; i < parts.Length; i++)
            if (!int.TryParse(parts[i].Trim(), NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out values[i])) return false;
        if (values.Length != 4) return false;
        rect = values;
        return true;
    }

    public sealed record MapObjectRef(Guid CardId, Guid ObjectId);

    // "cardId:objectId,…" — the places a text mentions. Refused rather than dropped when a pair doesn't read, as a rect is: dropped, the
    // client couldn't tell a bad ref from a hidden place. How many — the campaign service's limit.
    public static bool TryRefs(string? text, out List<MapObjectRef>? refs)
    {
        refs = null;
        if (string.IsNullOrEmpty(text)) return true;
        var list = new List<MapObjectRef>();
        foreach (var pair in text.Split(','))
        {
            var ids = pair.Split(':');
            if (ids.Length != 2 || !Guid.TryParseExact(ids[0].Trim(), "D", out var card) || !Guid.TryParseExact(ids[1].Trim(), "D", out var obj)) return false;
            list.Add(new MapObjectRef(card, obj));
        }
        refs = list;
        return true;
    }

    public static JsonObject RectObject(int[] rect) => new() { ["cx0"] = rect[0], ["cy0"] = rect[1], ["cx1"] = rect[2], ["cy1"] = rect[3] };

    // The tiles of "payload" and "files", in the same order, as the workshop's AddWorldMapTiles takes them: the bytes as they came, in
    // base64. A tile is cut by the browser and never encoded again (05-contract.md §9), so it is checked here, not compressed.
    public static async Task<(JsonObject? Body, ApiError? Refusal)> TilesAsync(string? payload, IReadOnlyList<IFormFile> files, CancellationToken ct)
    {
        if (payload is null || WorkshopPayload.Read<TilesPayload>(payload) is not { LayerId: { } layerId, Tiles: { } places }
            || places.Any(p => p is not { Z: not null, X: not null, Y: not null }))
            return (null, Errors.InvalidRequest.Saying("Send the tiles' payload: { layerId, tiles: [{ z, x, y }] }"));
        if (places.Count is 0 or > MaxTiles || places.Count != files.Count) return (null, Errors.WorldMapTileCount);

        var tiles = new JsonArray();
        for (var i = 0; i < places.Count; i++)
        {
            var file = files[i];
            if (file.Length is <= 0 or > MaxTileBytes) return (null, Errors.WorldMapTile);
            var data = new byte[file.Length];
            await using (var stream = file.OpenReadStream()) await stream.ReadExactlyAsync(data, ct);
            if (!ValidTile(data)) return (null, Errors.WorldMapTile);
            tiles.Add(new JsonObject { ["z"] = places[i].Z, ["x"] = places[i].X, ["y"] = places[i].Y, ["data"] = Convert.ToBase64String(data) });
        }
        return (new JsonObject { ["layerId"] = layerId, ["tiles"] = tiles }, null);
    }

    // The workshop's own check (WorldMapTileImage): a still WebP with no ICC, EXIF or XMP, of up to 512 px a side. The signature is
    // ours to read, so ImageMagick is told the one coder and never picks another by content; Ping reads the headers only.
    private static bool ValidTile(byte[] data)
    {
        if (data.Length < 21 || !data.AsSpan(0, 4).SequenceEqual("RIFF"u8) || !data.AsSpan(8, 4).SequenceEqual("WEBP"u8)) return false;
        if (data.AsSpan(12, 4).SequenceEqual("VP8X"u8) && (data[20] & 0x2e) != 0) return false;
        try
        {
            using var probe = new MagickImageCollection();
            probe.Ping(data, new MagickReadSettings { Format = MagickFormat.WebP, FrameCount = 2 });
            return probe.Count == 1 && probe[0].Width <= MaxTileSide && probe[0].Height <= MaxTileSide;
        }
        catch (MagickException)
        {
            return false;
        }
    }
}
