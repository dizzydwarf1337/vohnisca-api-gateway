using Application.Core.Requests;
using Application.Interfaces.RpcClients;
using Microsoft.Extensions.Configuration;

namespace Infrastructure.RpcClients;

public class UserRpcClient : DotnetRpcClient, IUserRpcClient
{
    public UserRpcClient(IConfiguration configuration)
        : base(configuration["RpcServices:UserService"] ?? throw new Exception("UserService URI not set"))
    {
    }

    public Task<RpcResult<GetMeResult>> GetMe(string token)
        => SendRpcRequest<GetMeResult>("GetMe", token: token);

    public Task<RpcResult<DefaultRpcResponse>> SendFriendRequest(string userName, string token)
        => SendRpcRequest<DefaultRpcResponse>("SendFriendRequest",
            new Dictionary<string, object> { { "UserName", userName } }, token: token);

    public Task<RpcResult<DefaultRpcResponse>> AcceptFriendRequest(Guid id, string token)
        => SendRpcRequest<DefaultRpcResponse>("AcceptFriendRequest", new Dictionary<string, object> { { "Id", id } },
            token: token);

    public Task<RpcResult<DefaultRpcResponse>> RejectFriendRequest(Guid id, string token)
        => SendRpcRequest<DefaultRpcResponse>("RejectFriendRequest", new Dictionary<string, object> { { "Id", id } },
            token: token);

    public Task<RpcResult<DefaultRpcResponse>> CancelFriendRequest(Guid id, string token)
        => SendRpcRequest<DefaultRpcResponse>("CancelFriendRequest", new Dictionary<string, object> { { "Id", id } },
            token: token);

    public Task<RpcResult<DefaultRpcResponse>> DeleteFriendRequest(Guid id, string token)
        => SendRpcRequest<DefaultRpcResponse>("DeleteFriendRequest", new Dictionary<string, object> { { "Id", id } },
            token: token);

    public Task<RpcResult<DefaultRpcResponse>> DeleteFriend(Guid id, string token)
        => SendRpcRequest<DefaultRpcResponse>("DeleteFriend", new Dictionary<string, object> { { "Id", id } },
            token: token);

    public Task<RpcResult<GetFriendRequestsResult>> GetFriendRequests(PaginationSpecification pagination, string token)
        => SendRpcRequest<GetFriendRequestsResult>("ReceivedFriendRequests",
            new Dictionary<string, object> { { "Pagination", pagination } }, token: token);

    public Task<RpcResult<GetFriendRequestsResult>> GetSentFriendRequests(PaginationSpecification pagination,
        string token)
        => SendRpcRequest<GetFriendRequestsResult>("SentFriendRequests",
            new Dictionary<string, object> { { "Pagination", pagination } }, token: token);

    public Task<RpcResult<GetFriendsResult>> GetFriends(PaginationSpecification pagination, string token)
        => SendRpcRequest<GetFriendsResult>("GetFriends",
            new Dictionary<string, object> { { "Pagination", pagination } }, token: token);

    public Task<RpcResult<DefaultRpcResponse>> UpdateUserData(UpdateUserDataRequest userData, string token)
        => SendRpcRequest<DefaultRpcResponse>("UpdateUserData",
            new Dictionary<string, object> { { "UserData", userData } }, token: token);

    public Task<RpcResult<GetUserResult>> GetUser(Guid id, string token)
        => SendRpcRequest<GetUserResult>("GetUser", new Dictionary<string, object> { { "Id", id } }, token: token);

    public Task<RpcResult<DefaultRpcResponse>> DeleteProfilePicture(string token)
        => SendRpcRequest<DefaultRpcResponse>("DeleteProfilePicture", token: token);

    public Task<RpcResult<NotificationPage>> ListMyNotifications(int page, bool unreadOnly, string token)
        => SendData<NotificationPage>("ListMyNotifications", new { page, unreadOnly }, token);

    public Task<RpcResult<NotificationCount>> UnreadCount(string? locale, string token)
        => SendData<NotificationCount>("UnreadCount", new { locale }, token);

    public Task<RpcResult<bool>> MarkRead(List<Guid>? ids, bool? all, string? seenAt, string token)
        => SendCommand("MarkRead", new { ids, all, seenAt }, token);

    // The service reads no parameters here: an empty request would not be found.
    public async Task<RpcResult<NotificationSettings>> GetNotificationSettings(string token)
    {
        var answer = await SendRpcRequest<RpcDataResponse<NotificationSettings>>("GetNotificationSettings", token: token);
        return answer is { IsSuccess: true, Data: not null }
            ? RpcResult<NotificationSettings>.Success(answer.Data.Data) : RpcResult<NotificationSettings>.Failure(answer.Error, ToHttpStatus(answer));
    }

    public Task<RpcResult<NotificationSettings>> SetNotificationSettings(bool? mailEnabled, List<NotificationKind>? kinds, string token)
        => SendData<NotificationSettings>("SetNotificationSettings", new { mailEnabled, kinds }, token);

    public Task<RpcResult<bool>> UnsubscribeFromMail(string key) => SendCommand("UnsubscribeFromMail", new { key }, token: "");
}