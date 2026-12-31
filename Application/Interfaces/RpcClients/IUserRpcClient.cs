using Application.Commands.User.User.RateUser;
using Application.Commands.User.User.Schedule;
using Application.Core.Requests;
using Application.Core.Responses;
using Application.Queries.User.User.Blocks;
using Application.Queries.User.User.Chats;
using Application.Queries.User.User.Friends.GetFriends;
using Application.Queries.User.User.Notifications;
using Application.Queries.User.User.Schedule;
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
    Task<RpcResult<RatedUser>> RateUser(RateUser request, string token);
    // The names and the pictures of several people at once; who is deleted isn't among them.
    Task<RpcResult<OwnerRef[]>> GetPeople(IReadOnlyCollection<Guid> ids, string token);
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

    Task<RpcResult<UserSchedule>> GetSchedule(GetSchedule request, string token);
    Task<RpcResult<PlannedSession[]>> GetUpcomingSessions(GetUpcomingSessions request, string token);
    Task<RpcResult<PlannedSession>> GetPlannedSession(GetPlannedSession request, string token);
    Task<RpcResult<SessionPoll>> GetSessionPoll(GetSessionPoll request, string token);
    Task<RpcResult<MemberAvailability[]>> GetPartyAvailability(GetPartyAvailability request, string token);
    Task<RpcResult<Guid>> PlanSession(PlanSession request, string token);
    Task<RpcResult<bool>> ChangeSession(ChangeSession request, string token);
    Task<RpcResult<bool>> SetSessionPlan(SetSessionPlan request, string token);
    Task<RpcResult<bool>> LinkGameSession(Guid campaignId, Guid? planId, Guid gameSessionId, string token);
    Task<RpcResult<bool>> CancelSession(CancelSession request, string token);
    Task<RpcResult<bool>> RestoreSession(RestoreSession request, string token);
    Task<RpcResult<bool>> AnswerSession(AnswerSession request, string token);
    Task<RpcResult<int>> NudgeSession(NudgeSession request, string token);
    Task<RpcResult<Guid>> StartPoll(StartPoll request, string token);
    Task<RpcResult<bool>> VotePoll(VotePoll request, string token);
    Task<RpcResult<Guid>> SettlePoll(SettlePoll request, string token);
    Task<RpcResult<bool>> DropPoll(DropPoll request, string token);
    Task<RpcResult<Guid>> AddBusyTime(AddBusyTime request, string token);
    Task<RpcResult<bool>> DeleteBusyTime(DeleteBusyTime request, string token);
    Task<RpcResult<string>> GetCalendarKey(GetCalendarKey request, string token);
    Task<RpcResult<string>> RenewCalendarKey(RenewCalendarKey request, string token);
    Task<RpcResult<string>> GetCalendar(GetCalendar request);

    Task<RpcResult<NotificationSettings>> GetNotificationSettings(string token);
    Task<RpcResult<NotificationSettings>> SetNotificationSettings(bool? mailEnabled, List<NotificationKind>? kinds, string token);
    Task<RpcResult<bool>> UnsubscribeFromMail(string key);
}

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
    int FriendsOnline,
    int Friends,
    int PendingRequests,
    int UnreadNotifications,
    int UnreadMessages,
    UserRatings? Ratings = null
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
    DateTime? LastSeen,
    UserRatings? Ratings = null
);

// As a GM and as a player. Null: a closed profile shows no rating to one who may not vote for it.
public record UserRatings(UserRating? Gm, UserRating? Player);

public record UserRating(int Up, int Down, int Score, int MyVote, bool CanVote);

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
