using Application.Core.Requests;
using Application.Core.Responses;
using Application.Queries.User.User.Blocks;
using Application.Queries.User.User.Chats;
using Application.Queries.User.User.Friends.GetFriends;
using Application.Queries.User.User.Notifications;
using Application.Queries.User.User.Search;
using Application.Queries.User.User.Settings;
using Application.Queries.User.User.Stats;

namespace Application.Interfaces.RpcClients;

public interface IUserRpcClient
{
    Task<RpcResult<GetMeResult>> GetMe(string token);
    Task<RpcResult<DefaultRpcResponse>> SendFriendRequest(string userName, string token);
    Task<RpcResult<DefaultRpcResponse>> AcceptFriendRequest(Guid id, string token);
    Task<RpcResult<DefaultRpcResponse>> RejectFriendRequest(Guid id, string token);
    Task<RpcResult<DefaultRpcResponse>> CancelFriendRequest(Guid id, string token);
    Task<RpcResult<DefaultRpcResponse>> DeleteFriendRequest(Guid id, string token);
    Task<RpcResult<DefaultRpcResponse>> DeleteFriend(Guid id, string token);
    Task<RpcResult<GetFriendRequestsResult>> GetFriendRequests(PaginationSpecification pagination, bool onlyPending, string token);
    Task<RpcResult<GetFriendRequestsResult>> GetSentFriendRequests(PaginationSpecification pagination, bool onlyPending, string token);
    Task<RpcResult<GetFriendsResult>> GetFriends(GetFriendsQuery request, string token);
    Task<RpcResult<DefaultRpcResponse>> UpdateUserData(UpdateUserDataRequest userData, string token);
    Task<RpcResult<GetUserResult>> GetUser(Guid id, string token);
    Task<RpcResult<DefaultRpcResponse>> DeleteProfilePicture(string token);

    Task<RpcResult<UserSettings>> GetSettings(GetSettings request, string token);
    Task<RpcResult<bool>> UpdateSettings(UpdateSettings request, string token);
    Task<RpcResult<FoundUser[]>> SearchUsers(SearchUsers request, string token);
    Task<RpcResult<UserStats>> GetUserStats(GetUserStats request, string token);
    Task<RpcResult<BlockedUser[]>> GetBlockedUsers(GetBlockedUsers request, string token);
    Task<RpcResult<bool>> BlockUser(BlockUser request, string token);
    Task<RpcResult<bool>> UnblockUser(UnblockUser request, string token);
    Task<RpcResult<PaginationResponse<UserNotification>>> GetNotifications(GetNotifications request, string token);
    Task<RpcResult<bool>> ReadNotification(ReadNotification request, string token);
    Task<RpcResult<bool>> ReadAllNotifications(ReadAllNotifications request, string token);
    Task<RpcResult<ChatView[]>> GetChats(GetChats request, string token);
    Task<RpcResult<ChatView>> OpenChat(OpenChat request, string token);
    Task<RpcResult<MessagePage>> GetMessages(GetMessages request, string token);
    Task<RpcResult<ChatMessage>> SendMessage(SendMessage request, string token);
    Task<RpcResult<bool>> ReadChat(ReadChat request, string token);
    Task<RpcResult<bool>> DeleteMessage(DeleteMessage request, string token);
}

public record GetMeResult(MeData Data, bool IsSuccess = true, string? Error = null, int StatusCode = 200)
    : DefaultRpcResponse(IsSuccess, Error, StatusCode);

public record GetFriendRequestsResult(
    PaginationResponse<FriendRequest> Data,
    bool IsSuccess = true,
    string? Error = null,
    int StatusCode = 200) : DefaultRpcResponse(IsSuccess, Error, StatusCode);

public record GetFriendsResult(
    PaginationResponse<Friend> Data,
    bool IsSuccess = true,
    string? Error = null,
    int StatusCode = 200) : DefaultRpcResponse(IsSuccess, Error, StatusCode);

public record GetUserResult(
    UserData Data,
    bool IsSuccess = true,
    string? Error = null,
    int StatusCode = 200
) : DefaultRpcResponse(IsSuccess, Error, StatusCode);

public record UpdateUserDataRequest(
    string UserName,
    string Bio,
    bool IsPrivate)
{
    public byte[]? ProfilePicture { get; set; }
    public string? ProfilePictureContentType { get; set; }
    public string? LibraryImageUrl { get; set; }
}

public record MeData(
    string Id,
    string UserName,
    string Email,
    string Bio,
    string ProfilePicturePath,
    bool IsPrivate,
    DateTime CreatedAt,
    bool HasUnreadNotifications,
    bool HasUnreadMessages,
    int FriendsOnline,
    int Friends,
    int PendingRequests,
    int UnreadNotifications,
    int UnreadMessages
);

public record UserData(
    Guid Id,
    string UserName,
    string Bio,
    string ProfilePicturePath,
    DateTime CreatedAt,
    bool IsFriends,
    bool IsClosed,
    string Relation,
    Guid? RequestId,
    bool CanRequest,
    bool StatsVisible,
    bool IsOnline,
    DateTime? LastSeen
);

public record FriendRequest(
    Guid Id,
    Guid UserId,
    string UserName,
    string ProfilePicturePath,
    string Status,
    DateTime SentAt,
    DateTime? StatusChangedAt);

public record Friend(
    Guid Id,
    string UserName,
    string ProfilePicturePath,
    DateTime? LastSeen,
    bool IsOnline,
    bool IsAtTable,
    string? Table);
