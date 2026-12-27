using Application.Core.ApiResponse;
using Application.Core.Mediatr.Requests.PublicRequest;
using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.User.Notifications;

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

public class NotificationSettingsHandlers(IUserRpcClient users) :
    IRequestHandler<GetNotificationSettingsQuery, ApiResponse<NotificationSettings>>,
    IRequestHandler<SetNotificationSettingsCommand, ApiResponse<NotificationSettings>>,
    IRequestHandler<UnsubscribeCommand, ApiResponse<bool>>
{
    public async Task<ApiResponse<NotificationSettings>> Handle(GetNotificationSettingsQuery request, CancellationToken ct)
        => (await users.GetNotificationSettings(request.Token!)).ToApiResponse(said => said);

    public async Task<ApiResponse<NotificationSettings>> Handle(SetNotificationSettingsCommand request, CancellationToken ct)
        => (await users.SetNotificationSettings(request.MailEnabled, request.Kinds, request.Token!)).ToApiResponse(said => said);

    public async Task<ApiResponse<bool>> Handle(UnsubscribeCommand request, CancellationToken ct)
        => (await users.UnsubscribeFromMail(request.Key)).ToApiResponse(said => said);
}
