using Application.Core.ApiResponse;
using Application.Queries.User.Workshop;
using Microsoft.AspNetCore.Mvc;
using vohnisca_api_gateway.Core.Requests;

namespace vohnisca_api_gateway.Controllers.User.WorkshopService;

[Route("workshop/images")]
public sealed class ImagesController : BaseController
{
    public sealed record NameBody(string? Name);

    [HttpGet]
    public Task<IActionResult> List([FromQuery] bool mine, [FromQuery] string? kind,
        [FromQuery] string? search, [FromQuery] string? tag, [FromQuery] string? tag2,
        [FromQuery] int page = 1, [FromQuery] string? source = null, [FromQuery] string[]? tags = null)
        => HandleResponse(new ListImages
        {
            Source = source, Tags = tags ?? [], Mine = mine, Kind = kind, Search = search, Tag = tag, Tag2 = tag2, Page = page, Locale = Locale
        });

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Preview(Guid id, [FromQuery] bool thumbnail = false)
    {
        var result = await Send(new ResolveImage { ImageId = id, Purpose = thumbnail ? "thumbnail" : "preview" });
        if (!result.IsSuccess) return StatusCode(result.StatusCode, result);
        if (result.Value?.Data is not { Length: > 0 } bytes ||
            result.Value.MimeType is not ("image/jpeg" or "image/png" or "image/webp" or "image/gif"))
            return NotFound();
        Response.Headers.CacheControl = "private, no-store";
        Response.Headers.XContentTypeOptions = "nosniff";
        return File(bytes, result.Value.MimeType);
    }

    [HttpPut("{id:guid}/tags")]
    public Task<IActionResult> UpdateTags(Guid id, [FromBody] string[] tags)
    {
        if (id == Guid.Empty || !ImageTags.Valid(tags))
            throw new PictureException(Errors.ImageTags);
        return HandleResponse(new SetImageTags { ImageId = id, Tags = tags });
    }

    [HttpPut("{id:guid}/name")]
    public Task<IActionResult> Rename(Guid id, NameBody body) => HandleResponse(new RenameImage { ImageId = id, Name = Named(body.Name) });

    [HttpDelete("{id:guid}")]
    public Task<IActionResult> Delete(Guid id) => HandleResponse(new DeleteImage { ImageId = id });

    [HttpPost("")]
    [HttpPost("/workshop/image")]
    public async Task<IActionResult> Upload([FromForm] string name, [FromForm] IFormFile file, [FromForm] string[]? tags = null)
    {
        name = Named(name);
        if (!ImageTags.Valid(tags ?? []))
            throw new PictureException(Errors.ImageTags);
        var data = await GetFileContent.CompressAsync(file, HttpContext.RequestAborted);
        return await HandleResponse(new AddImage { Name = name, Data = data, Tags = tags ?? [] });
    }

    private static string Named(string? name)
        => name?.Trim() switch
        {
            null or "" => throw new PictureException(Errors.ImageNameRequired),
            { Length: > 100 } => throw new PictureException(Errors.ImageNameTooLong),
            var trimmed => trimmed,
        };
}
