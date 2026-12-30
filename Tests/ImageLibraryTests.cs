using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using Application.Commands.User.Campaign.Image.UploadCampaignImage;
using vohnisca_api_gateway.Controllers.User.WorkshopService;
using System.Reflection;
using Application.Queries.User.Workshop;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Primitives;
using ImageMagick;
using vohnisca_api_gateway.Controllers;
using vohnisca_api_gateway.Core.Requests;

namespace Tests;

public class ImageLibraryTests
{
    private static MagickImage Solid(uint width, uint height, byte r, byte g, byte b, byte a = 255)
        => new(MagickColor.FromRgba(r, g, b, a), width, height);

    private static MemoryStream Saved(IMagickImage<byte> image, MagickFormat format)
    {
        var stream = new MemoryStream();
        image.Write(stream, format);
        stream.Position = 0;
        return stream;
    }

    // Add a minimal, independent EXIF IFD: the JPEG writer otherwise normalizes orientation.
    private static MemoryStream OrientedJpeg(IMagickImage<byte> sample, byte orientation)
    {
        using var jpeg = Saved(sample, MagickFormat.Jpeg);
        byte[] app1 = [0xff, 0xe1, 0, 34, 69, 120, 105, 102, 0, 0,
            73, 73, 42, 0, 8, 0, 0, 0, 1, 0, 18, 1, 3, 0, 1, 0, 0, 0,
            orientation, 0, 0, 0, 0, 0, 0, 0];
        return new MemoryStream([0xff, 0xd8, .. app1, .. jpeg.ToArray().Skip(2)]);
    }

    private static IMagickColor<byte> At(IMagickImage<byte> image, int x, int y)
    {
        using var pixels = image.GetPixels();
        return pixels.GetPixel(x, y).ToColor()!;
    }

    [Fact]
    public async Task ResizesStripsMetadataAndRetainsAlpha()
    {
        using var image = Solid(2400, 1200, 12, 14, 53, 105);
        var exif = new ExifProfile();
        exif.SetValue(ExifTag.Artist, "private");
        image.SetProfile(exif);
        using var input = Saved(image, MagickFormat.Png);
        var result = await GetFileContent.CompressAsync(input, "image/png", default);
        Assert.InRange(result.Length, 1, 150 * 1024);
        using var decoded = new MagickImage(result);
        Assert.Equal(MagickFormat.WebP, decoded.Format);
        Assert.Null(decoded.GetExifProfile());
        Assert.Equal(1600u, decoded.Width);
        Assert.Equal(800u, decoded.Height);
        Assert.Equal(105, At(decoded, 50, 50).A);
    }

    [Fact]
    public async Task RejectsMimeMismatchAnimationAndExcessiveDimensions()
    {
        using var image = Solid(32, 32, 0, 0, 0, 0);
        await Reject(Saved(image, MagickFormat.Png), "image/jpeg");
        using var animation = new MagickImageCollection();
        animation.Add(Solid(32, 32, 250, 10, 10));
        animation.Add(Solid(32, 32, 10, 10, 250));
        var gif = new MemoryStream();
        animation.Write(gif, MagickFormat.Gif);
        gif.Position = 0;
        await Reject(gif, "image/gif");
        using var wide = Solid(8193, 10, 0, 0, 0);
        await Reject(Saved(wide, MagickFormat.Png), "image/png");
        await Reject(new MemoryStream([0, 1, 2]), "image/png");
        await Reject(new MemoryStream(new byte[10 * 1024 * 1024 + 1]), "image/jpeg");
    }

    [Fact]
    public async Task RejectsFormatsOutsideTheFourBeforeDecoding()
    {
        // Untrusted formats ImageMagick could otherwise pick by content never reach it, whatever the declared type.
        var svg = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"10\" height=\"10\"><rect width=\"10\" height=\"10\"/></svg>"u8.ToArray();
        await Reject(new MemoryStream(svg), "image/png");
        var mvg = "push graphic-context\nviewbox 0 0 10 10\nimage over 0,0 0,0 'https://example.invalid/x.png'\npop graphic-context\n"u8.ToArray();
        await Reject(new MemoryStream(mvg), "image/jpeg");
        using var bmp = Solid(16, 16, 10, 20, 30);
        await Reject(Saved(bmp, MagickFormat.Bmp), "image/png");
        using var tiff = Solid(16, 16, 10, 20, 30);
        await Reject(Saved(tiff, MagickFormat.Tiff), "image/jpeg");
    }

    [Fact]
    public async Task CompressesTenMiBAndRejectsBrokenImage()
    {
        using var sample = Solid(400, 400, 100, 120, 132, 96);
        using var stream = Saved(sample, MagickFormat.Png);
        stream.SetLength(10 * 1024 * 1024);
        using var multipart = new MultipartFormDataContent();
        multipart.Add(new ByteArrayContent(stream.ToArray()), "file", "portrait.png");
        multipart.Add(new StringContent("Forest"), "tags");
        multipart.Add(new StringContent("Scout"), "name");
        Assert.InRange(multipart.Headers.ContentLength!.Value, stream.Length + 1, GetFileContent.MultipartLimit);
        stream.Position = 0;
        var bytes = await GetFileContent.CompressAsync(stream, "image/png", default);
        Assert.InRange(bytes.Length, 1, 300 * 1024);
        using var decoded = new MagickImage(bytes);
        Assert.Equal(96, At(decoded, 2, 2).A);
        await Reject(new MemoryStream(stream.ToArray()[..20]), "image/png");
    }

    [Theory]
    [InlineData("image/webp")]
    [InlineData("image/jpeg")]
    [InlineData("image/png")]
    public async Task MultipartWithColorProfileProducesMetadataFreeLibraryPicture(string mime)
    {
        using var sample = Solid(160, 90, 100, 120, 132, 96);
        // ICCP chunk from a solid-color Chromium canvas.toDataURL("image/webp").
        const string srgb =
            "AAAByAAAAAAEMAAAbW50clJHQiBYWVogB+AAAQABAAAAAAAAYWNzcAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA" +
            "AAEAAPbWAAEAAAAA0y0AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAJ" +
            "ZGVzYwAAAPAAAAAkclhZWgAAARQAAAAUZ1hZWgAAASgAAAAUYlhZWgAAATwAAAAUd3RwdAAAAVAAAAAUclRSQwAA" +
            "AWQAAAAoZ1RSQwAAAWQAAAAoYlRSQwAAAWQAAAAoY3BydAAAAYwAAAA8bWx1YwAAAAAAAAABAAAADGVuVVMAAAAI" +
            "AAAAHABzAFIARwBCWFlaIAAAAAAAAG+iAAA49QAAA5BYWVogAAAAAAAAYpkAALeFAAAY2lhZWiAAAAAAAAAkoAAA" +
            "D4QAALbPWFlaIAAAAAAAAPbWAAEAAAAA0y1wYXJhAAAAAAAEAAAAAmZmAADypwAADVkAABPQAAAKWwAAAAAAAAAA" +
            "bWx1YwAAAAAAAAABAAAADGVuVVMAAAAgAAAAHABHAG8AbwBnAGwAZQAgAEkAbgBjAC4AIAAyADAAMQA2";
        sample.SetProfile(new ColorProfile(Convert.FromBase64String(srgb)));
        var format = mime switch { "image/webp" => MagickFormat.WebP, "image/png" => MagickFormat.Png, _ => MagickFormat.Jpeg };
        using var input = Saved(sample, format);
        var original = input.ToArray();
        using (var source = new MagickImage(original))
            Assert.NotNull(source.GetColorProfile());
        var file = new FormFile(input, 0, input.Length, "file", "portrait")
            { Headers = new HeaderDictionary(), ContentType = mime };
        var bytes = await GetFileContent.CompressAsync(file, default);
        Assert.InRange(bytes.Length, 1, 300 * 1024);
        using var frames = new MagickImageCollection(bytes);
        Assert.Single(frames);
        var decoded = frames[0];
        Assert.Equal(MagickFormat.WebP, decoded.Format);
        Assert.Null(decoded.GetColorProfile());
        Assert.Null(decoded.GetExifProfile());
        Assert.Null(decoded.GetXmpProfile());
        Assert.Null(decoded.GetIptcProfile());
        if (mime != "image/jpeg") Assert.Equal(96, At(decoded, 2, 2).A);
    }

    // The three JPEG colour encodings ImageSharp's test covered: 4:2:0 YCbCr, luminance only, plain RGB.
    [Theory]
    [InlineData("YCbCr420")]
    [InlineData("Luminance")]
    [InlineData("Rgb")]
    public async Task JpegOrientationAppliedBeforeMetadataRemoval(string color)
    {
        using var sample = Solid(600, 400, 20, 40, 100);
        if (color == "YCbCr420") sample.Settings.SetDefine(MagickFormat.Jpeg, "sampling-factor", "2x2,1x1,1x1");
        if (color == "Luminance") sample.ColorType = ColorType.Grayscale;
        if (color == "Rgb") sample.Settings.SetDefine(MagickFormat.Jpeg, "colorspace", "2");
        using var input = OrientedJpeg(sample, 6);
        var bytes = await GetFileContent.CompressAsync(input, "image/jpeg", default);
        using var info = new MagickImage(bytes);
        Assert.Equal((400u, 600u), (info.Width, info.Height));
        Assert.Null(info.GetExifProfile());
    }

    [Fact]
    public async Task LargeMirroredJpegIsOrientedOnceAndFitsTheLibrary()
    {
        using var sample = Solid(6000, 4000, 250, 12, 12);
        using (var right = Solid(3000, 4000, 10, 10, 240))
            sample.Composite(right, 3000, 0, CompositeOperator.Over);
        using var stream = OrientedJpeg(sample, 2);
        var output = await GetFileContent.CompressAsync(stream, "image/jpeg", default);
        Assert.InRange(output.Length, 1, 300 * 1024);
        using var decoded = new MagickImage(output);
        Assert.Equal(1600u, decoded.Width);
        Assert.InRange(decoded.Height, 1066u, 1067u);
        Assert.True(At(decoded, 50, 20).B > 200);
        Assert.True(At(decoded, 1550, 20).R > 200);
        Assert.Null(decoded.GetExifProfile());
    }

    private static Task<PictureException> Reject(Stream stream, string mime)
        => Assert.ThrowsAsync<PictureException>(() => GetFileContent.CompressAsync(stream, mime, default));

    [Fact]
    public void CampaignReferencesRequireExactlyOneNonemptyIdentifier()
    {
        var validator = new UploadCampaignImageCommandValidator();
        var cmd = new UploadCampaignImageCommand
        {
            CampaignId = Guid.NewGuid(), MimeType = "application/vnd.vohnisca.artwork",
            Data = Guid.NewGuid().ToByteArray()
        };
        Assert.True(validator.Validate(cmd).IsValid);
        cmd.Data = new byte[16];
        Assert.False(validator.Validate(cmd).IsValid);
        cmd.Data = new byte[32];
        Assert.False(validator.Validate(cmd).IsValid);
    }

    private sealed class TestController : BaseController
    {
        public Task Choose(IFormFile? file) => PictureAsync(file, "character");
    }

    [Fact]
    public async Task RejectsInvalidAndConflictingSelectionsBeforeRpc()
    {
        var http = new DefaultHttpContext();
        var controller = new TestController { ControllerContext = new ControllerContext { HttpContext = http } };
        http.Request.Form = new FormCollection(new Dictionary<string, StringValues> { ["imageId"] = "unknown" });
        await Assert.ThrowsAsync<PictureException>(() => controller.Choose(null));
        http.Request.Form = new FormCollection(new Dictionary<string, StringValues> { ["imageId"] = Guid.NewGuid().ToString() });
        await Assert.ThrowsAsync<PictureException>(() => controller.Choose(new FormFile(Stream.Null, 0, 0, "file", "x")));
    }

    public class UploadRpc : DispatchProxy
    {
        public RpcResult<Guid> Result { get; set; } = RpcResult<Guid>.Success(Guid.NewGuid());

        protected override object? Invoke(MethodInfo? method, object?[]? args)
        {
            Assert.Equal(nameof(IWorkshopRpcClient.AddImage), method!.Name);
            Assert.Equal("image/webp", Assert.IsType<AddImage>(args![0]).MimeType);
            Assert.Equal("viewer", args[1]);
            return Task.FromResult(Result);
        }
    }

    [Fact]
    public async Task BothUploadRoutesUseOneCommandAndPreserveSafeErrors()
    {
        var controller = typeof(ImagesController);
        Assert.Equal("workshop/images", controller.GetCustomAttribute<RouteAttribute>(inherit: false)!.Template);
        var routes = controller.GetMethod(nameof(ImagesController.Upload))!.GetCustomAttributes<HttpPostAttribute>();
        Assert.Contains(routes, r => r.Template == "");
        Assert.Contains(routes, r => r.Template == "/workshop/image");
        var client = DispatchProxy.Create<IWorkshopRpcClient, UploadRpc>();
        var fake = (UploadRpc)client;
        var handler = new ImageHandlers(client);
        var command = new AddImage { Name = "Portrait", Data = [1], Token = "viewer" };
        Assert.Equal(fake.Result.Data, (await handler.Handle(command, default)).Value);
        fake.Result = RpcResult<Guid>.Failure("Invalid picture", 422);
        var invalid = await handler.Handle(command, default);
        Assert.Equal(422, invalid.StatusCode);
        Assert.Equal("Invalid picture", invalid.Error);
        fake.Result = RpcResult<Guid>.Failure("private transport details", 500);
        Assert.Equal("Could not save this picture.", (await handler.Handle(command, default)).Error);
    }

    private const string Picture = "70a2ccc2-1013-4d2c-8b69-2782f0ade337";

    [Fact]
    public async Task ThePersonalPictureIsRenamedAndDeleted()
    {
        await using var host = await GatewayHost.Start();
        foreach (var method in new[] { "RenameImage", "DeleteImage" }) host.AnswerData(method, $"\"{Picture}\"");

        Assert.Equal(200, (await host.Send(HttpMethod.Put, $"/workshop/images/{Picture}/name", new { name = "  Лира  " })).Status);
        Assert.Equal((Picture, "Лира"), ((string?)host.Given("RenameImage")!["imageId"], (string?)host.Given("RenameImage")!["name"]));
        Assert.Equal(200, (await host.Send(HttpMethod.Put, $"/workshop/images/{Picture}/name", new { name = new string('x', 100) })).Status);
        Assert.Equal(200, (await host.Send(HttpMethod.Delete, $"/workshop/images/{Picture}")).Status);
        Assert.Equal(Picture, (string?)host.Given("DeleteImage")!["imageId"]);
    }

    [Fact]
    public async Task AWrongNameIsRefusedAsAtUpload()
    {
        foreach (var (name, error) in new[] { ("   ", Errors.ImageNameRequired), (null, Errors.ImageNameRequired), (new string('x', 101), Errors.ImageNameTooLong) })
            Assert.Same(error, (await Assert.ThrowsAsync<PictureException>(() => new ImagesController().Rename(Guid.NewGuid(), new(name)))).Error);
    }

    // The workshop's one refusal for another's picture, a shared one and none at all, as it writes it.
    [Theory]
    [InlineData("PUT", "/name", "RenameImage")]
    [InlineData("DELETE", "", "DeleteImage")]
    public async Task APictureOfSomeoneElseIsNotThere(string verb, string path, string method)
    {
        await using var host = await GatewayHost.Start();
        host.Answer(method, $$"""{"IsSuccess":false,"Data":"{{Guid.Empty}}","Error":"Image not found","StatusCode":0,"ErrorCode":"image.unavailable"}""");
        var (status, _, body) = await host.Send(new HttpMethod(verb), $"/workshop/images/{Picture}{path}", verb == "PUT" ? new { name = "Лира" } : null);
        Assert.Equal((400, "image.unavailable"), (status, body.GetProperty("errorCode").GetString()));
    }

    [Fact]
    public async Task TheRussianWordsOfTheCollectionReachTheClientUnderTheirTags()
    {
        await using var host = await GatewayHost.Start();
        host.AnswerData("ListImages", $$"""
            {"Items":[{"Id":"{{Picture}}","Name":"Dark Elf Blood Hunter 1","Kind":"character","Tags":["Dark Elf","Blood Hunter"],"Available":true,"Label":"Тёмный эльф, кровавый охотник 1"},
                      {"Id":"{{Picture}}","Name":"Лира","Kind":"personal","Tags":[],"Available":true,"Label":null}],
             "Total":2,"Page":1,"Tags":["Dark Elf"],"Races":["Dark Elf"],"Classes":["Blood Hunter"],"Labels":{"Dark Elf":"Тёмный эльф","Blood Hunter":"Кровавый охотник"} }
            """);
        var page = await host.Get("/workshop/images?locale=ru");
        Assert.Equal(["Тёмный эльф, кровавый охотник 1", null], page.GetProperty("items").EnumerateArray().Select(i => i.GetProperty("label").GetString()));
        Assert.Equal(["Dark Elf", "Blood Hunter"], page.GetProperty("labels").EnumerateObject().Select(l => l.Name));
        Assert.Equal("Тёмный эльф", page.GetProperty("labels").GetProperty("Dark Elf").GetString());
    }

    [Fact]
    public void BoundsCatalogInput()
    {
        var validator = new ListImagesValidator();
        Assert.True(validator.Validate(new ListImages { Kind = "character", Page = 3, Tag = "Elf", Tag2 = "Bard" }).IsValid);
        Assert.True(validator.Validate(new ListImages { Source = "all", Tags = ["Elf", "Forest", "Bard"] }).IsValid);
        Assert.False(validator.Validate(new ListImages { Source = "other" }).IsValid);
        Assert.False(validator.Validate(new ListImages { Tags = [" "] }).IsValid);
        Assert.False(validator.Validate(new ListImages { Page = 0 }).IsValid);
        Assert.False(validator.Validate(new ListImages { Kind = "unknown" }).IsValid);
        Assert.False(validator.Validate(new ListImages { Search = new string('x', 129) }).IsValid);
    }
}
