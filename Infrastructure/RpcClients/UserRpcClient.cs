using Application.Core.Requests;
using Application.Core.Responses;
using Application.Interfaces.RpcClients;
using Application.Queries.User.User.Blocks;
using Application.Queries.User.User.Chats;
using Application.Queries.User.User.Friends.GetFriends;
using Application.Queries.User.User.Notifications;
using Application.Queries.User.User.Search;
using Application.Queries.User.User.Settings;
using Application.Queries.User.User.Stats;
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

    public Task<RpcResult<GetFriendRequestsResult>> GetFriendRequests(PaginationSpecification pagination, bool onlyPending, string token)
        => SendRpcRequest<GetFriendRequestsResult>("ReceivedFriendRequests",
            new Dictionary<string, object> { { "Pagination", pagination }, { "OnlyPending", onlyPending } }, token: token);

    public Task<RpcResult<GetFriendRequestsResult>> GetSentFriendRequests(PaginationSpecification pagination, bool onlyPending,
        string token)
        => SendRpcRequest<GetFriendRequestsResult>("SentFriendRequests",
            new Dictionary<string, object> { { "Pagination", pagination }, { "OnlyPending", onlyPending } }, token: token);

    public Task<RpcResult<GetFriendsResult>> GetFriends(GetFriendsQuery request, string token)
        => SendRpcRequest<GetFriendsResult>("GetFriends", ToDict(request), token: token);

    public Task<RpcResult<DefaultRpcResponse>> UpdateUserData(UpdateUserDataRequest userData, string token)
        => SendRpcRequest<DefaultRpcResponse>("UpdateUserData",
            new Dictionary<string, object> { { "UserData", userData } }, token: token);

    public Task<RpcResult<GetUserResult>> GetUser(Guid id, string token)
        => SendRpcRequest<GetUserResult>("GetUser", new Dictionary<string, object> { { "Id", id } }, token: token);

    public Task<RpcResult<DefaultRpcResponse>> DeleteProfilePicture(string token)
        => SendRpcRequest<DefaultRpcResponse>("DeleteProfilePicture", token: token);

    public Task<RpcResult<UserSettings>> GetSettings(GetSettings request, string token)
        => SendData<UserSettings>("GetSettings", request, token);

    public Task<RpcResult<bool>> UpdateSettings(UpdateSettings request, string token)
        => SendCommand("UpdateSettings", request, token);

    public Task<RpcResult<FoundUser[]>> SearchUsers(SearchUsers request, string token)
        => SendData<FoundUser[]>("SearchUsers", request, token);

    public Task<RpcResult<UserStats>> GetUserStats(GetUserStats request, string token)
        => SendData<UserStats>("GetUserStats", request, token);

    public Task<RpcResult<BlockedUser[]>> GetBlockedUsers(GetBlockedUsers request, string token)
        => SendData<BlockedUser[]>("GetBlockedUsers", request, token);

    public Task<RpcResult<bool>> BlockUser(BlockUser request, string token)
        => SendCommand("BlockUser", request, token);

    public Task<RpcResult<bool>> UnblockUser(UnblockUser request, string token)
        => SendCommand("UnblockUser", request, token);

    public Task<RpcResult<PaginationResponse<UserNotification>>> GetNotifications(GetNotifications request, string token)
        => SendData<PaginationResponse<UserNotification>>("GetNotifications", request, token);

    public Task<RpcResult<bool>> ReadNotification(ReadNotification request, string token)
        => SendCommand("MarkNotificationAsRead", request, token);

    public Task<RpcResult<bool>> ReadAllNotifications(ReadAllNotifications request, string token)
        => SendCommand("MarkAllNotificationsAsRead", request, token);

    public Task<RpcResult<ChatView[]>> GetChats(GetChats request, string token)
        => SendData<ChatView[]>("GetChats", request, token);

    public Task<RpcResult<ChatView>> OpenChat(OpenChat request, string token)
        => SendData<ChatView>("OpenChat", new { UserId = request.WithUserId }, token);

    public Task<RpcResult<MessagePage>> GetMessages(GetMessages request, string token)
        => SendData<MessagePage>("GetMessages", request, token);

    public Task<RpcResult<ChatMessage>> SendMessage(SendMessage request, string token)
        => SendData<ChatMessage>("SendMessage", request, token);

    public Task<RpcResult<bool>> ReadChat(ReadChat request, string token)
        => SendCommand("ReadChat", request, token);

    public Task<RpcResult<bool>> DeleteMessage(DeleteMessage request, string token)
        => SendCommand("DeleteMessage", request, token);
}
