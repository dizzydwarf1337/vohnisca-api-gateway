using Application.Core.ApiResponse;
using Application.Core.Mediatr.Requests.PublicRequest;
using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.User.Notifications;

public class ListNotificationsQuery : UserRequest<NotificationPage>
{
    public int Page { get; init; } = 1;
    public bool UnreadOnly { get; init; }
}

public class CountNotificationsQuery : UserRequest<NotificationCount>
{
    public string? Locale { get; init; }
}

public class ReadNotificationsCommand : UserRequest<bool>
{
    public List<Guid>? Ids { get; init; }
    public bool? All { get; init; }
    public string? SeenAt { get; init; }
}

public class GetNotificationSettingsQuery : UserRequest<NotificationSettings>;

public class SetNotificationSettingsCommand : UserRequest<NotificationSettings>
{
    public bool? MailEnabled { get; init; }
    public List<NotificationKind>? Kinds { get; init; }
}

// From a letter, by the key in it alone.
public class UnsubscribeCommand : PublicRequest<bool>
{
    public required string Key { get; init; }
}

public class NotificationHandlers(IUserRpcClient users) :
    IRequestHandler<ListNotificationsQuery, ApiResponse<NotificationPage>>,
    IRequestHandler<CountNotificationsQuery, ApiResponse<NotificationCount>>,
    IRequestHandler<ReadNotificationsCommand, ApiResponse<bool>>,
    IRequestHandler<GetNotificationSettingsQuery, ApiResponse<NotificationSettings>>,
    IRequestHandler<SetNotificationSettingsCommand, ApiResponse<NotificationSettings>>,
    IRequestHandler<UnsubscribeCommand, ApiResponse<bool>>
{
    public async Task<ApiResponse<NotificationPage>> Handle(ListNotificationsQuery request, CancellationToken ct)
        => (await users.ListMyNotifications(request.Page, request.UnreadOnly, request.Token!)).ToApiResponse(said => said);

    public async Task<ApiResponse<NotificationCount>> Handle(CountNotificationsQuery request, CancellationToken ct)
        => (await users.UnreadCount(request.Locale, request.Token!)).ToApiResponse(said => said);

    public async Task<ApiResponse<bool>> Handle(ReadNotificationsCommand request, CancellationToken ct)
        => (await users.MarkRead(request.Ids, request.All, request.SeenAt, request.Token!)).ToApiResponse(said => said);

    public async Task<ApiResponse<NotificationSettings>> Handle(GetNotificationSettingsQuery request, CancellationToken ct)
        => (await users.GetNotificationSettings(request.Token!)).ToApiResponse(said => said);

    public async Task<ApiResponse<NotificationSettings>> Handle(SetNotificationSettingsCommand request, CancellationToken ct)
        => (await users.SetNotificationSettings(request.MailEnabled, request.Kinds, request.Token!)).ToApiResponse(said => said);

    public async Task<ApiResponse<bool>> Handle(UnsubscribeCommand request, CancellationToken ct)
        => (await users.UnsubscribeFromMail(request.Key)).ToApiResponse(said => said);
}
