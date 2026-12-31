using Application.Core.ApiResponse;
using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.User.Schedule;

public sealed record RepeatRule(string Kind, int Every = 1, string[]? Days = null, DateOnly? Until = null, int? Count = null);

// Answers with the session's id.
public sealed class PlanSession : UserRequest<Guid>
{
    public Guid CampaignId { get; init; }
    public string? Title { get; init; }
    public string? Notes { get; init; }
    public string? Place { get; init; }
    public DateTimeOffset StartsAt { get; init; }
    public string TimeZone { get; init; } = "";
    public int Minutes { get; init; }
    public int? MinPlayers { get; init; }
    public int? AnswerHours { get; init; }
    public RepeatRule? Repeat { get; init; }
    public Guid? PlanId { get; init; }
}

public sealed class SetSessionPlan : UserRequest<bool>
{
    public Guid Id { get; set; }
    // Left out, the plan is taken off the session.
    public Guid? PlanId { get; init; }
}

public sealed class ChangeSession : UserRequest<bool>
{
    public Guid Id { get; set; }
    public string? Title { get; init; }
    public string? Notes { get; init; }
    public string? Place { get; init; }
    public DateTimeOffset StartsAt { get; init; }
    public string TimeZone { get; init; } = "";
    public int Minutes { get; init; }
    public int? MinPlayers { get; init; }
    public int? AnswerHours { get; init; }
    // With those after it in its series.
    public bool Following { get; init; }
}

public sealed class CancelSession : UserRequest<bool>
{
    public Guid Id { get; set; }
    public string? Reason { get; init; }
    public bool Following { get; init; }
}

public sealed class RestoreSession : UserRequest<bool>
{
    public required Guid Id { get; init; }
}

public sealed class AnswerSession : UserRequest<bool>
{
    public Guid Id { get; set; }
    // Left out, the answer is taken back.
    public string? Answer { get; init; }
    public string? Comment { get; init; }
    public bool Following { get; init; }
}

// Answers with how many were asked again.
public sealed class NudgeSession : UserRequest<int>
{
    public required Guid Id { get; init; }
}

public sealed class StartPoll : UserRequest<Guid>
{
    public Guid CampaignId { get; init; }
    public string? Title { get; init; }
    public string? Notes { get; init; }
    public int Minutes { get; init; }
    public string TimeZone { get; init; } = "";
    public DateTimeOffset? ClosesAt { get; init; }
    public DateTimeOffset[] Times { get; init; } = [];
}

public sealed record OptionVote(Guid OptionId, string Kind);

public sealed class VotePoll : UserRequest<bool>
{
    public Guid Id { get; set; }
    public OptionVote[] Votes { get; init; } = [];
}

// Answers with the planned session's id.
public sealed class SettlePoll : UserRequest<Guid>
{
    public Guid Id { get; set; }
    public Guid OptionId { get; init; }
    public string? Place { get; init; }
}

public sealed class DropPoll : UserRequest<bool>
{
    public required Guid Id { get; init; }
}

public sealed class AddBusyTime : UserRequest<Guid>
{
    public DateTimeOffset From { get; init; }
    public DateTimeOffset To { get; init; }
    public string? Note { get; init; }
}

public sealed class DeleteBusyTime : UserRequest<bool>
{
    public required Guid Id { get; init; }
}

public sealed class RenewCalendarKey : UserRequest<string>;

public sealed class ScheduleCommandHandlers(IUserRpcClient users) :
    IRequestHandler<PlanSession, ApiResponse<Guid>>,
    IRequestHandler<ChangeSession, ApiResponse<bool>>,
    IRequestHandler<SetSessionPlan, ApiResponse<bool>>,
    IRequestHandler<CancelSession, ApiResponse<bool>>,
    IRequestHandler<RestoreSession, ApiResponse<bool>>,
    IRequestHandler<AnswerSession, ApiResponse<bool>>,
    IRequestHandler<NudgeSession, ApiResponse<int>>,
    IRequestHandler<StartPoll, ApiResponse<Guid>>,
    IRequestHandler<VotePoll, ApiResponse<bool>>,
    IRequestHandler<SettlePoll, ApiResponse<Guid>>,
    IRequestHandler<DropPoll, ApiResponse<bool>>,
    IRequestHandler<AddBusyTime, ApiResponse<Guid>>,
    IRequestHandler<DeleteBusyTime, ApiResponse<bool>>,
    IRequestHandler<RenewCalendarKey, ApiResponse<string>>
{
    public async Task<ApiResponse<Guid>> Handle(PlanSession request, CancellationToken ct)
        => (await users.PlanSession(request, request.Token!)).ToApiResponse(x => x);

    public async Task<ApiResponse<bool>> Handle(ChangeSession request, CancellationToken ct)
        => (await users.ChangeSession(request, request.Token!)).ToApiResponse(x => x);

    public async Task<ApiResponse<bool>> Handle(SetSessionPlan request, CancellationToken ct)
        => (await users.SetSessionPlan(request, request.Token!)).ToApiResponse(x => x);

    public async Task<ApiResponse<bool>> Handle(CancelSession request, CancellationToken ct)
        => (await users.CancelSession(request, request.Token!)).ToApiResponse(x => x);

    public async Task<ApiResponse<bool>> Handle(RestoreSession request, CancellationToken ct)
        => (await users.RestoreSession(request, request.Token!)).ToApiResponse(x => x);

    public async Task<ApiResponse<bool>> Handle(AnswerSession request, CancellationToken ct)
        => (await users.AnswerSession(request, request.Token!)).ToApiResponse(x => x);

    public async Task<ApiResponse<int>> Handle(NudgeSession request, CancellationToken ct)
        => (await users.NudgeSession(request, request.Token!)).ToApiResponse(x => x);

    public async Task<ApiResponse<Guid>> Handle(StartPoll request, CancellationToken ct)
        => (await users.StartPoll(request, request.Token!)).ToApiResponse(x => x);

    public async Task<ApiResponse<bool>> Handle(VotePoll request, CancellationToken ct)
        => (await users.VotePoll(request, request.Token!)).ToApiResponse(x => x);

    public async Task<ApiResponse<Guid>> Handle(SettlePoll request, CancellationToken ct)
        => (await users.SettlePoll(request, request.Token!)).ToApiResponse(x => x);

    public async Task<ApiResponse<bool>> Handle(DropPoll request, CancellationToken ct)
        => (await users.DropPoll(request, request.Token!)).ToApiResponse(x => x);

    public async Task<ApiResponse<Guid>> Handle(AddBusyTime request, CancellationToken ct)
        => (await users.AddBusyTime(request, request.Token!)).ToApiResponse(x => x);

    public async Task<ApiResponse<bool>> Handle(DeleteBusyTime request, CancellationToken ct)
        => (await users.DeleteBusyTime(request, request.Token!)).ToApiResponse(x => x);

    public async Task<ApiResponse<string>> Handle(RenewCalendarKey request, CancellationToken ct)
        => (await users.RenewCalendarKey(request, request.Token!)).ToApiResponse(x => x);
}
