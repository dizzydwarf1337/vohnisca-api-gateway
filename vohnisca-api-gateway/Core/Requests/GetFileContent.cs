using ImageMagick;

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
    private const int MaxSide = 8192;
    private const long MaxPixels = 32_000_000;
    private static readonly SemaphoreSlim Slots = new(2);
    private static readonly SemaphoreSlim LargeDecode = new(1);

    // A second line behind the checks below, for the whole process: ImageMagick refuses anything larger outright. Above the
    // checks' own limits, so an image just over them is told why rather than failing with a library error.
    static GetFileContent()
    {
        ResourceLimits.Width = 10_000;
        ResourceLimits.Height = 10_000;
        ResourceLimits.ListLength = 16;
    }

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
            stream.Position = 0;
            var data = new byte[stream.Length];
            await stream.ReadExactlyAsync(data, ct);
            // The format is settled by our own reading of the signature, before ImageMagick sees a byte: it is then told
            // that one coder, so it never picks one by content (SVG, MVG, MSL, PostScript... are never reached).
            if (Sniff(data) is not { } format || MimeOf(format) != mime)
                throw new PictureException("Choose a JPEG, PNG, GIF or WebP matching its file type.");
            var settings = new MagickReadSettings { Format = format, FrameIndex = 0, FrameCount = 2 };

            uint width, height;
            using (var probe = new MagickImageCollection())
            {
                // Ping reads the headers, not the raster.
                probe.Ping(data, settings);
                if (probe.Count != 1)
                    throw new PictureException("Choose a still image. Animated pictures are not supported.");
                (width, height) = (probe[0].Width, probe[0].Height);
            }
            if ((long)width * height > MaxPixels || Math.Max(width, height) > MaxSide)
                throw new PictureException("The image must be at most 32 MP and 8192 pixels per side.");

            if ((long)width * height > 16_000_000)
            {
                await LargeDecode.WaitAsync(ct);
                largeSlot = true;
            }
            using var images = new MagickImageCollection();
            images.Read(data, settings);
            if (images.Count != 1)
                throw new PictureException("Choose a still image. Animated pictures are not supported.");
            var image = images[0];
            // EXIF orientation first, then every profile (EXIF, ICC, XMP, IPTC) and comment goes: storage keeps none.
            image.AutoOrient();
            image.Strip();
            using var buffer = new MemoryStream();
            foreach (var (edge, quality) in new[] { (1600, 86), (1280, 80), (1024, 76), (800, 72), (600, 68), (448, 65) })
            {
                ct.ThrowIfCancellationRequested();
                if (Math.Max(image.Width, image.Height) > edge)
                    image.Resize(new MagickGeometry((uint)edge, (uint)edge));
                image.Quality = (uint)quality;
                buffer.SetLength(0);
                image.Write(buffer, MagickFormat.WebP);
                if (buffer.Length <= Target)
                    return buffer.ToArray();
            }
            throw new PictureException("Could not optimize this image safely. Choose another picture.");
        }
        catch (Exception e) when (e is MagickException or NotSupportedException or ArgumentException
            or IOException or OverflowException)
        {
            throw new PictureException("Could not decode this picture. Choose a valid JPEG, PNG, GIF or WebP.");
        }
        finally
        {
            if (largeSlot) LargeDecode.Release();
            Slots.Release();
        }
    }

    private static MagickFormat? Sniff(ReadOnlySpan<byte> data)
    {
        if (data.StartsWith(new byte[] { 0xFF, 0xD8, 0xFF })) return MagickFormat.Jpeg;
        if (data.StartsWith(new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A })) return MagickFormat.Png;
        if (data.StartsWith("GIF87a"u8) || data.StartsWith("GIF89a"u8)) return MagickFormat.Gif;
        if (data.Length >= 12 && data.StartsWith("RIFF"u8) && data[8..12].SequenceEqual("WEBP"u8)) return MagickFormat.WebP;
        return null;
    }

    private static string MimeOf(MagickFormat format) => format switch
    {
        MagickFormat.Jpeg => "image/jpeg",
        MagickFormat.Png => "image/png",
        MagickFormat.Gif => "image/gif",
        _ => "image/webp",
    };
}
