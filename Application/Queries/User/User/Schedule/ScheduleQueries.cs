using Application.Core.ApiResponse;
using Application.Core.Mediatr.Requests.PublicRequest;
using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Queries.User.User.Schedule;

public sealed class GetSchedule : UserRequest<UserSchedule>
{
    public required DateTimeOffset From { get; init; }
    public required DateTimeOffset To { get; init; }
}

public sealed class GetUpcomingSessions : UserRequest<PlannedSession[]>
{
    public Guid? CampaignId { get; init; }
    public int Take { get; init; } = 3;
}

public sealed class GetPlannedSession : UserRequest<PlannedSession>
{
    public required Guid Id { get; init; }
}

public sealed class GetSessionPoll : UserRequest<SessionPoll>
{
    public required Guid Id { get; init; }
}

public sealed class GetPartyAvailability : UserRequest<MemberAvailability[]>
{
    public required Guid CampaignId { get; init; }
    public required DateTimeOffset From { get; init; }
    public required DateTimeOffset To { get; init; }
}

// The secret part of the calendar's address; empty while there is none.
public sealed class GetCalendarKey : UserRequest<string>;

// Asked by a calendar application, which has the key and no token.
public sealed class GetCalendar : PublicRequest<string>
{
    public required string Key { get; init; }
}

public sealed class ScheduleQueryHandlers(IUserRpcClient users) :
    IRequestHandler<GetSchedule, ApiResponse<UserSchedule>>,
    IRequestHandler<GetUpcomingSessions, ApiResponse<PlannedSession[]>>,
    IRequestHandler<GetPlannedSession, ApiResponse<PlannedSession>>,
    IRequestHandler<GetSessionPoll, ApiResponse<SessionPoll>>,
    IRequestHandler<GetPartyAvailability, ApiResponse<MemberAvailability[]>>,
    IRequestHandler<GetCalendarKey, ApiResponse<string>>,
    IRequestHandler<GetCalendar, ApiResponse<string>>
{
    public async Task<ApiResponse<UserSchedule>> Handle(GetSchedule request, CancellationToken ct)
        => (await users.GetSchedule(request, request.Token!)).ToApiResponse(x => x);

    public async Task<ApiResponse<PlannedSession[]>> Handle(GetUpcomingSessions request, CancellationToken ct)
        => (await users.GetUpcomingSessions(request, request.Token!)).ToApiResponse(x => x);

    public async Task<ApiResponse<PlannedSession>> Handle(GetPlannedSession request, CancellationToken ct)
        => (await users.GetPlannedSession(request, request.Token!)).ToApiResponse(x => x);

    public async Task<ApiResponse<SessionPoll>> Handle(GetSessionPoll request, CancellationToken ct)
        => (await users.GetSessionPoll(request, request.Token!)).ToApiResponse(x => x);

    public async Task<ApiResponse<MemberAvailability[]>> Handle(GetPartyAvailability request, CancellationToken ct)
        => (await users.GetPartyAvailability(request, request.Token!)).ToApiResponse(x => x);

    public async Task<ApiResponse<string>> Handle(GetCalendarKey request, CancellationToken ct)
        => (await users.GetCalendarKey(request, request.Token!)).ToApiResponse(x => x);

    public async Task<ApiResponse<string>> Handle(GetCalendar request, CancellationToken ct)
        => (await users.GetCalendar(request)).ToApiResponse(x => x);
}
