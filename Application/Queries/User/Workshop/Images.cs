using Application.Core.ApiResponse;
using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;
using FluentValidation;
using MediatR;

namespace Application.Queries.User.Workshop;

public sealed record ImageGrid(int Columns, int Rows, int FeetPerCell);
// Label and Labels: the name of a shared picture and the tags of the collection in the asked language, when the workshop has words for it.
public sealed record ImageRow(Guid Id, string Name, string Kind, string[] Tags, bool Available, ImageGrid? Grid = null, string? Label = null);
public sealed record ImagePage(ImageRow[] Items, int Total, int Page, string[] Tags, string[] Races, string[] Classes, Dictionary<string, string>? Labels = null);
public sealed record ImageContent(byte[]? Data, string? MimeType, string? Url);

public sealed class ListImages : UserRequest<ImagePage>
{
    public string? Source { get; init; }
    public string[] Tags { get; init; } = [];
    public bool Mine { get; init; }
    public string? Kind { get; init; }
    public string? Search { get; init; }
    public string? Tag { get; init; }
    public string? Tag2 { get; init; }
    public int Page { get; init; } = 1;
    public string? Locale { get; init; }
}

public sealed class ListImagesValidator : AbstractValidator<ListImages>
{
    public ListImagesValidator()
    {
        RuleFor(x => x.Source).Must(s => s is null or "mine" or "all" or "vohnisca");
        RuleFor(x => x.Tags).Must(ImageTags.Valid);
        RuleFor(x => x.Page).InclusiveBetween(1, 1_000_000);
        RuleFor(x => x.Kind).Must(kind => kind is null or "" or "character" or "monster" or "item" or "spell" or "scene");
        RuleFor(x => x.Search).MaximumLength(128);
        RuleFor(x => x.Tag).MaximumLength(80);
        RuleFor(x => x.Tag2).MaximumLength(80);
    }
}

public sealed class ResolveImage : UserRequest<ImageContent>
{
    public required Guid ImageId { get; init; }
    public required string Purpose { get; init; }
}

public static class ImageTags
{
    public static bool Valid(string[]? tags) => tags is { Length: <= 12 } &&
        tags.All(t => !string.IsNullOrWhiteSpace(t) && t.Length <= 40 && !t.Any(char.IsControl));
}

public sealed class SetImageTags : UserRequest<Guid>
{
    public required Guid ImageId { get; init; }
    public required string[] Tags { get; init; }
}

public sealed class RenameImage : UserRequest<Guid>
{
    public required Guid ImageId { get; init; }
    public required string Name { get; init; }
}

public sealed class DeleteImage : UserRequest<Guid>
{
    public required Guid ImageId { get; init; }
}

public sealed class AddImage : UserRequest<Guid>
{
    public required string Name { get; init; }
    public string[] Tags { get; init; } = [];
    public required byte[] Data { get; init; }
    public string MimeType => "image/webp";
}

public sealed class ImageHandlers(IWorkshopRpcClient workshop) :
    IRequestHandler<ListImages, ApiResponse<ImagePage>>,
    IRequestHandler<ResolveImage, ApiResponse<ImageContent>>,
    IRequestHandler<SetImageTags, ApiResponse<Guid>>,
    IRequestHandler<RenameImage, ApiResponse<Guid>>,
    IRequestHandler<DeleteImage, ApiResponse<Guid>>,
    IRequestHandler<AddImage, ApiResponse<Guid>>
{
    public async Task<ApiResponse<ImagePage>> Handle(ListImages request, CancellationToken ct)
        => Response(await workshop.ListImages(request, request.Token!), Errors.ImageListFailed);

    public async Task<ApiResponse<ImageContent>> Handle(ResolveImage request, CancellationToken ct)
        => Response(await workshop.ResolveImage(request, request.Token!), Errors.ImageUnavailable);

    public async Task<ApiResponse<Guid>> Handle(AddImage request, CancellationToken ct)
        => Response(await workshop.AddImage(request, request.Token!), Errors.ImageSaveFailed);

    public async Task<ApiResponse<Guid>> Handle(SetImageTags request, CancellationToken ct)
        => Response(await workshop.SetImageTags(request, request.Token!), Errors.ImageTagsFailed);

    public async Task<ApiResponse<Guid>> Handle(RenameImage request, CancellationToken ct)
        => Response(await workshop.RenameImage(request, request.Token!), Errors.ImageSaveFailed);

    public async Task<ApiResponse<Guid>> Handle(DeleteImage request, CancellationToken ct)
        => (await workshop.DeleteImage(request, request.Token!)).ToApiResponse(x => x);

    private static ApiResponse<T> Response<T>(RpcResult<T> result, ApiError failure)
        => !result.IsSuccess && result.StatusCode >= 500
            ? ApiResponse<T>.Failure(failure.Over(result.Error), result.StatusCode)
            : result.ToApiResponse(x => x, failure);
}
