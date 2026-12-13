using Application.Interfaces.RpcClients;
using Application.Commands.User.Campaign.Image.UploadCampaignImage;
using vohnisca_api_gateway.Controllers.User.WorkshopService;
using System.Reflection;
using Application.Queries.User.Workshop;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Primitives;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Metadata.Profiles.Exif;
using SixLabors.ImageSharp.Metadata.Profiles.Icc;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.PixelFormats;
using vohnisca_api_gateway.Controllers;
using vohnisca_api_gateway.Core.Requests;

namespace Tests;

public class ImageLibraryTests
{
    [Fact]
    public async Task ResizesStripsMetadataAndRetainsAlpha()
    {
        using var image = new Image<Rgba32>(2400, 1200, new Rgba32(12, 14, 53, 105));
        image.Metadata.ExifProfile = new ExifProfile();
        image.Metadata.ExifProfile.SetValue(ExifTag.Artist, "private");
        using var input = new MemoryStream();
        image.SaveAsPng(input);
        input.Position = 0;
        var result = await GetFileContent.CompressAsync(input, "image/png", default);
        Assert.InRange(result.Length, 1, 150 * 1024);
        using var decoded = Image.Load<Rgba32>(result);
        Assert.Equal("image/webp", decoded.Metadata.DecodedImageFormat!.DefaultMimeType);
        Assert.Null(decoded.Metadata.ExifProfile);
        Assert.Equal(1600, decoded.Width);
        Assert.Equal(800, decoded.Height);
        Assert.Equal(105, decoded[50, 50].A);
    }

    [Fact]
    public async Task RejectsMimeMismatchAnimationAndExcessiveDimensions()
    {
        using var image = new Image<Rgba32>(32, 32);
        using var input = new MemoryStream();
        image.SaveAsPng(input);
        input.Position = 0;
        await Reject(input, "image/jpeg");
        image.Frames.AddFrame(image.Frames.RootFrame);
        input.SetLength(0);
        image.SaveAsGif(input);
        input.Position = 0;
        await Reject(input, "image/gif");
        using var wide = new Image<Rgba32>(8193, 10);
        input.SetLength(0);
        wide.SaveAsPng(input);
        input.Position = 0;
        await Reject(input, "image/png");
        await Reject(new MemoryStream([0, 1, 2]), "image/png");
        await Reject(new MemoryStream(new byte[10 * 1024 * 1024 + 1]), "image/jpeg");
    }

    [Fact]
    public async Task CompressesTenMiBAndRejectsBrokenImage()
    {
        using var sample = new Image<Rgba32>(400, 400, new Rgba32(100, 120, 132, 96));
        using var stream = new MemoryStream();
        sample.SaveAsPng(stream);
        stream.SetLength(10 * 1024 * 1024);
        using var multipart = new MultipartFormDataContent();
        multipart.Add(new ByteArrayContent(stream.ToArray()), "file", "portrait.png");
        multipart.Add(new StringContent("Forest"), "tags");
        multipart.Add(new StringContent("Scout"), "name");
        Assert.InRange(multipart.Headers.ContentLength!.Value, stream.Length + 1, GetFileContent.MultipartLimit);
        stream.Position = 0;
        var bytes = await GetFileContent.CompressAsync(stream, "image/png", default);
        Assert.InRange(bytes.Length, 1, 300 * 1024);
        using var decoded = Image.Load<Rgba32>(bytes);
        Assert.Equal(96, decoded[2, 2].A);
        await Reject(new MemoryStream(stream.ToArray()[..20]), "image/png");
    }

    [Theory]
    [InlineData("image/webp")]
    [InlineData("image/jpeg")]
    [InlineData("image/png")]
    public async Task MultipartWithColorProfileProducesMetadataFreeLibraryPicture(string mime)
    {
        using var sample = new Image<Rgba32>(160, 90, new Rgba32(100, 120, 132, 96));
        // ICCP chunk from a solid-color Chromium canvas.toDataURL("image/webp").
        const string srgb =
            "AAAByAAAAAAEMAAAbW50clJHQiBYWVogB+AAAQABAAAAAAAAYWNzcAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA" +
            "AAEAAPbWAAEAAAAA0y0AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAJ" +
            "ZGVzYwAAAPAAAAAkclhZWgAAARQAAAAUZ1hZWgAAASgAAAAUYlhZWgAAATwAAAAUd3RwdAAAAVAAAAAUclRSQwAA" +
            "AWQAAAAoZ1RSQwAAAWQAAAAoYlRSQwAAAWQAAAAoY3BydAAAAYwAAAA8bWx1YwAAAAAAAAABAAAADGVuVVMAAAAI" +
            "AAAAHABzAFIARwBCWFlaIAAAAAAAAG+iAAA49QAAA5BYWVogAAAAAAAAYpkAALeFAAAY2lhZWiAAAAAAAAAkoAAA" +
            "D4QAALbPWFlaIAAAAAAAAPbWAAEAAAAA0y1wYXJhAAAAAAAEAAAAAmZmAADypwAADVkAABPQAAAKWwAAAAAAAAAA" +
            "bWx1YwAAAAAAAAABAAAADGVuVVMAAAAgAAAAHABHAG8AbwBnAGwAZQAgAEkAbgBjAC4AIAAyADAAMQA2";
        sample.Metadata.IccProfile = new IccProfile(Convert.FromBase64String(srgb));
        using var input = new MemoryStream();
        if (mime == "image/webp") sample.SaveAsWebp(input);
        else if (mime == "image/png") sample.SaveAsPng(input);
        else sample.SaveAsJpeg(input);
        var original = input.ToArray();
        using var source = Image.Load(original);
        Assert.NotNull(source.Metadata.IccProfile);
        input.Position = 0;
        var file = new FormFile(input, 0, input.Length, "file", "portrait")
            { Headers = new HeaderDictionary(), ContentType = mime };
        var bytes = await GetFileContent.CompressAsync(file, default);
        Assert.InRange(bytes.Length, 1, 300 * 1024);
        var metadata = Image.Identify(bytes).Metadata;
        Assert.Equal("image/webp", metadata.DecodedImageFormat!.DefaultMimeType);
        Assert.Null(metadata.IccProfile);
        Assert.Null(metadata.ExifProfile);
        Assert.Null(metadata.XmpProfile);
        Assert.Null(metadata.IptcProfile);
        using var decoded = Image.Load<Rgba32>(bytes);
        Assert.Single(decoded.Frames);
        if (mime != "image/jpeg") Assert.Equal(96, decoded[2, 2].A);
    }

    [Theory]
    [InlineData(JpegEncodingColor.YCbCrRatio420)]
    [InlineData(JpegEncodingColor.Luminance)]
    [InlineData(JpegEncodingColor.Rgb)]
    public async Task JpegOrientationAppliedBeforeMetadataRemoval(JpegEncodingColor color)
    {
        using var sample = new Image<Rgba32>(600, 400, new Rgba32(20, 40, 100));
        sample.Metadata.ExifProfile = new ExifProfile();
        sample.Metadata.ExifProfile.SetValue(ExifTag.Orientation, (ushort)6);
        using var input = new MemoryStream();
        sample.SaveAsJpeg(input, new JpegEncoder { ColorType = color });
        input.Position = 0;
        var bytes = await GetFileContent.CompressAsync(input, "image/jpeg", default);
        var info = Image.Identify(bytes);
        Assert.Equal((400, 600), (info.Width, info.Height));
        Assert.Null(info.Metadata.ExifProfile);
    }

    [Fact]
    public async Task LargeMirroredJpegIsOrientedOnceAndFitsTheLibrary()
    {
        using var sample = new Image<Rgba32>(6000, 4000, new Rgba32(250, 12, 12));
        sample.ProcessPixelRows(rows =>
        {
            for (var y = 0; y < rows.Height; y++)
                rows.GetRowSpan(y)[3000..].Fill(new Rgba32(10, 10, 240));
        });
        sample.Metadata.ExifProfile = new ExifProfile();
        sample.Metadata.ExifProfile.SetValue(ExifTag.Orientation, (ushort)2);
        using var stream = new MemoryStream();
        sample.SaveAsJpeg(stream);
        stream.Position = 0;
        var output = await GetFileContent.CompressAsync(stream, "image/jpeg", default);
        Assert.InRange(output.Length, 1, 300 * 1024);
        using var decoded = Image.Load<Rgba32>(output);
        Assert.Equal(1600, decoded.Width);
        Assert.InRange(decoded.Height, 1066, 1067);
        Assert.True(decoded[50, 20].B > 200);
        Assert.True(decoded[1550, 20].R > 200);
        Assert.Null(decoded.Metadata.ExifProfile);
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
