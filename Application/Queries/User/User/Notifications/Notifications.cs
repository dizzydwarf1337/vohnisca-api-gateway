using System.Text.Json;
using Application.Core.ApiResponse;
using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;
using Application.Core.Requests;
using Application.Core.Responses;
using MediatR;

namespace Application.Queries.User.User.Notifications;

public sealed record NotificationActor(Guid Id, string UserName, string ProfilePicturePath);
public sealed record UserNotification(Guid Id, string Kind, string Title, string Content, bool IsRead, DateTime CreatedAt, NotificationActor? Actor,
    Guid? SubjectId, Dictionary<string, string>? Args, string? Code, JsonElement? EventArgs, string? Link, Guid? CampaignId, int Count);

public sealed class GetNotifications : UserRequest<PaginationResponse<UserNotification>>
{
    public required PaginationSpecification Pagination { get; init; }
}

public sealed class ReadNotification : UserRequest<bool>
{
    public required Guid NotificationId { get; init; }
}

public sealed class ReadAllNotifications : UserRequest<bool>;

public sealed class NotificationHandlers(IUserRpcClient users) :
    IRequestHandler<GetNotifications, ApiResponse<PaginationResponse<UserNotification>>>,
    IRequestHandler<ReadNotification, ApiResponse<bool>>,
    IRequestHandler<ReadAllNotifications, ApiResponse<bool>>
{
    public async Task<ApiResponse<PaginationResponse<UserNotification>>> Handle(GetNotifications request, CancellationToken ct)
        => (await users.GetNotifications(request, request.Token!)).ToApiResponse(x => x);

    public async Task<ApiResponse<bool>> Handle(ReadNotification request, CancellationToken ct)
        => (await users.ReadNotification(request, request.Token!)).ToApiResponse(x => x);

    public async Task<ApiResponse<bool>> Handle(ReadAllNotifications request, CancellationToken ct)
        => (await users.ReadAllNotifications(request, request.Token!)).ToApiResponse(x => x);
}
