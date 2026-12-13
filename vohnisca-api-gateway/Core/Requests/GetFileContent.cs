using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats;
using SixLabors.ImageSharp.Formats.Webp;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;

namespace vohnisca_api_gateway.Core.Requests;

public sealed class PictureException(string message, int status = 400) : Exception(message)
{
    public int Status { get; } = status;
}

public static class GetFileContent
{
    private const int InputLimit = 10 * 1024 * 1024;
    public const int MultipartLimit = InputLimit + 1024 * 1024; // Room for form fields and boundaries.
    private const int Target = 300 * 1024;
    private static readonly SemaphoreSlim Slots = new(2);
    private static readonly SemaphoreSlim LargeDecode = new(1);

    public static async Task<byte[]> CompressAsync(IFormFile file, CancellationToken ct)
    {
        if (file.Length is <= 0 or > InputLimit)
            throw new PictureException("Choose a non-empty image up to 10 MiB.");
        await using var stream = file.OpenReadStream();
        return await CompressAsync(stream, file.ContentType, ct);
    }

    public static async Task<byte[]> CompressAsync(Stream stream, string mime, CancellationToken ct)
    {
        if (!stream.CanSeek || stream.Length is <= 0 or > InputLimit)
            throw new PictureException("Choose an image up to 10 MiB.");
        if (mime is not ("image/jpeg" or "image/png" or "image/webp" or "image/gif"))
            throw new PictureException("Choose a JPEG, PNG, GIF or WebP.");
        if (!await Slots.WaitAsync(0, ct))
            throw new PictureException("Image processing is busy. Please retry.", 429);
        var largeSlot = false;
        try
        {
            if ((await Image.DetectFormatAsync(stream, ct)).DefaultMimeType != mime)
                throw new PictureException("Choose a JPEG, PNG, GIF or WebP matching its file type.");
            stream.Position = 0;
            var info = await Image.IdentifyAsync(new DecoderOptions { SkipMetadata = true, MaxFrames = 2 }, stream, ct);
            if ((long)info.Width * info.Height > 32_000_000 || Math.Max(info.Width, info.Height) > 8192)
                throw new PictureException("The image must be at most 32 MP and 8192 pixels per side.");

            stream.Position = 0;
            // Some codecs allocate the entire raster even when TargetSize is set.
            if ((long)info.Width * info.Height > 16_000_000)
            {
                await LargeDecode.WaitAsync(ct);
                largeSlot = true;
            }
            var options = new DecoderOptions
            {
                MaxFrames = 2,
                TargetSize = Math.Max(info.Width, info.Height) > 1600 ? new Size(1600, 1600) : null
            };
            using var image = await Image.LoadAsync<Rgba32>(options, stream, ct);
            if (image.Frames.Count != 1)
                throw new PictureException("Choose a still image. Animated pictures are not supported.");
            image.Mutate(x => x.AutoOrient());
            // ImageSharp 3.1 writes ICCP even with SkipMetadata, including Chromium canvas sRGB.
            // Apply EXIF orientation first, then strip all profiles required absent by storage.
            image.Metadata.IccProfile = null;
            image.Metadata.ExifProfile = null;
            image.Metadata.XmpProfile = null;
            image.Metadata.IptcProfile = null;
            using var buffer = new MemoryStream();
            foreach (var (edge, quality) in new[] { (1600, 86), (1280, 80), (1024, 76), (800, 72), (600, 68), (448, 65) })
            {
                if (Math.Max(image.Width, image.Height) > edge)
                    image.Mutate(x => x.Resize(new ResizeOptions { Mode = ResizeMode.Max, Size = new Size(edge) }));
                buffer.SetLength(0);
                await image.SaveAsync(buffer, new WebpEncoder { Quality = quality, SkipMetadata = true }, ct);
                if (buffer.Length <= Target)
                    return buffer.ToArray();
            }
            throw new PictureException("Could not optimize this image safely. Choose another picture.");
        }
        catch (Exception e) when (e is UnknownImageFormatException or InvalidImageContentException
            or NotSupportedException or ArgumentException or IOException or OverflowException)
        {
            throw new PictureException("Could not decode this picture. Choose a valid JPEG, PNG, GIF or WebP.");
        }
        finally
        {
            if (largeSlot) LargeDecode.Release();
            Slots.Release();
        }
    }
}
