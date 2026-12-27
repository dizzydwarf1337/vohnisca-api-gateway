using System.Text.Json;
using Application.Core.Requests;
using Application.Core.Responses;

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
    Task<RpcResult<GetFriendRequestsResult>> GetFriendRequests(PaginationSpecification pagination, string token);
    Task<RpcResult<GetFriendRequestsResult>> GetSentFriendRequests(PaginationSpecification pagination, string token);
    Task<RpcResult<GetFriendsResult>> GetFriends(PaginationSpecification pagination, string token);
    Task<RpcResult<DefaultRpcResponse>> UpdateUserData(UpdateUserDataRequest userData, string token);
    Task<RpcResult<GetUserResult>> GetUser(Guid id, string token);
    Task<RpcResult<DefaultRpcResponse>> DeleteProfilePicture(string token);
    Task<RpcResult<NotificationPage>> ListMyNotifications(int page, bool unreadOnly, string token);
    Task<RpcResult<NotificationCount>> UnreadCount(string? locale, string token);
    Task<RpcResult<bool>> MarkRead(List<Guid>? ids, bool? all, string? seenAt, string token);
    Task<RpcResult<NotificationSettings>> GetNotificationSettings(string token);
    Task<RpcResult<NotificationSettings>> SetNotificationSettings(bool? mailEnabled, List<NotificationKind>? kinds, string token);
    Task<RpcResult<bool>> UnsubscribeFromMail(string key);
}

// The moments stay the strings they came as: the site sends CreatedAt back to say up to where it has read, to the microsecond.
public record NotificationRow(Guid Id, string Code, JsonElement Args, string? Link, Guid? CampaignId, Guid? ActorId, int Count, string CreatedAt, string? ReadAt);

public record NotificationPage(int Page, int PageSize, bool HasNextPage, int PagesCount, List<NotificationRow> Items);

public record NotificationCount(int Unread);

// Mail is null for a kind that sends no letters; in a change null leaves what there is.
public record NotificationKind(string Code, bool? Site, bool? Mail);

public record NotificationSettings(bool MailEnabled, List<NotificationKind> Kinds);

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
    int FriendsOnline
);

public record UserData(
    Guid Id,
    string UserName,
    string Bio,
    string ProfilePicturePath,
    DateTime CreatedAt,
    bool IsFriends
);

public record FriendRequest(Guid Id, string UserName, string Status, DateTime SentAt, DateTime? StatusChangedAt);

public record Friend(Guid Id, string UserName, string ProfilePicturePath, DateTime? LastSeen);