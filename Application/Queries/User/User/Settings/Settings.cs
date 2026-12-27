using Application.Core.ApiResponse;
using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Queries.User.User.Settings;

public sealed record UserSettings(
    bool IsPrivate,
    bool HideOnline,
    bool HideCampaigns,
    bool HideStats,
    string FriendRequests,
    bool NotifyFriendRequests,
    bool NotifyFriendAccepted);

public sealed class GetSettings : UserRequest<UserSettings>;

// A field left out stays as it is.
public sealed class UpdateSettings : UserRequest<bool>
{
    public bool? IsPrivate { get; init; }
    public bool? HideOnline { get; init; }
    public bool? HideCampaigns { get; init; }
    public bool? HideStats { get; init; }
    public string? FriendRequests { get; init; }
    public bool? NotifyFriendRequests { get; init; }
    public bool? NotifyFriendAccepted { get; init; }
}

public sealed class SettingsHandlers(IUserRpcClient users) :
    IRequestHandler<GetSettings, ApiResponse<UserSettings>>,
    IRequestHandler<UpdateSettings, ApiResponse<bool>>
{
    public async Task<ApiResponse<UserSettings>> Handle(GetSettings request, CancellationToken ct)
        => (await users.GetSettings(request, request.Token!)).ToApiResponse(x => x);

    public async Task<ApiResponse<bool>> Handle(UpdateSettings request, CancellationToken ct)
        => (await users.UpdateSettings(request, request.Token!)).ToApiResponse(x => x);
}
