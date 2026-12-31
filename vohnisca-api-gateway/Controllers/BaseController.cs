using Application.Queries.User.Workshop;
using vohnisca_api_gateway.Core.Requests;
using Application.Core.ApiResponse;
using Application.Core.Localization;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace vohnisca_api_gateway.Controllers;

[Route("api")]
[ApiController]
public class BaseController : Controller
{
    private IMediator? _mediator;
    private IMediator Mediator => _mediator ??= HttpContext.RequestServices.GetRequiredService<IMediator>();

    // The language the client asks in (?locale=): the names of the catalog, its search and its copies. Anything but one
    // supported value is none.
    protected string? Locale => Request.Query["locale"] is [var locale] ? SupportedLocale.Of(locale) : null;

    protected async Task<IActionResult> HandleResponse<T>(IRequest<ApiResponse<T>> command)
    {
        var result = await Send(command);
        return StatusCode(result.StatusCode, result);
    }

    // A refusal of the gateway's own, read off the request before any service is asked.
    protected IActionResult Refused(ApiError error, int status = 422) => StatusCode(status, ApiResponse<bool>.Failure(error, status));

    // For an action whose answer is not the envelope — a picture, which the browser wants as bytes.
    protected async Task<ApiResponse<T>> Send<T>(IRequest<ApiResponse<T>> request)
    {
        var result = await Mediator.Send(request);
        // A service's JSON-RPC error code (-32603…) is no HTTP status: Kestrel would write it into
        // the status line as is and the ingress would drop the answer ("protocol error").
        if (result.StatusCode is < 100 or > 599) result.StatusCode = 502;
        return result;
    }

    protected async Task<(byte[]? Data, string? Mime, string? Url)> PictureAsync(
        IFormFile? file, string purpose = "copy")
    {
        var ct = HttpContext.RequestAborted;
        var form = await Request.ReadFormAsync(ct);
        if (!form.TryGetValue("imageId", out var value))
            return file is null ? (null, null, null)
                : (await GetFileContent.CompressAsync(file, ct), "image/webp", null);

        if (file != null || !Guid.TryParse(value, out var id) || id == Guid.Empty)
            throw new PictureException(Errors.ImageSource);

        var result = await Send(new ResolveImage { ImageId = id, Purpose = purpose == "attachment" ? "reference" : purpose });
        if (!result.IsSuccess || result.Value is null)
            throw new PictureException(new ApiError("Picture unavailable. Choose another picture.", result.ErrorCode ?? Errors.ImageUnavailable.Code, result.Args),
                result.IsSuccess ? 404 : result.StatusCode);

        var picture = result.Value;
        if (purpose == "attachment" && picture.Url is { Length: > 0 } && picture.Data is null)
            return (id.ToByteArray(), "application/vnd.vohnisca.artwork", null);
        if (purpose != "copy" && picture.Url is { Length: > 0 } url && picture.Data is null)
            return (null, null, url);
        if (picture.Data is not { Length: > 0 } data || picture.MimeType is null)
            throw new PictureException(Errors.ImageUnavailable.Saying("This picture is unavailable."), 404);

        // A private campaign attachment needs its own ACL. Never re-upload the original to R2.
        if (picture.MimeType == "image/webp" && data.Length <= 300 * 1024)
            return (data, picture.MimeType, null);
        using var stream = new MemoryStream(data);
        return (await GetFileContent.CompressAsync(stream, picture.MimeType, ct), "image/webp", null);
    }
}
