using System.Text.Json;
using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using Application.Commands.User.Campaign.Plan;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.Commands.User.Campaign.Plan.SetSessionActivePlan;

public class SetSessionActivePlanCommandHandler : IRequestHandler<SetSessionActivePlanCommand, ApiResponse<JsonElement?>>
{
    private readonly ICampaignRpcClient _campaign;
    private readonly ISessionRpcClient _sessions;
    private readonly IUserRpcClient _users;
    private readonly ILogger<SetSessionActivePlanCommandHandler> _log;

    public SetSessionActivePlanCommandHandler(ICampaignRpcClient campaign, ISessionRpcClient sessions, IUserRpcClient users, ILogger<SetSessionActivePlanCommandHandler> log)
    { _campaign = campaign; _sessions = sessions; _users = users; _log = log; }

    public async Task<ApiResponse<JsonElement?>> Handle(SetSessionActivePlanCommand request, CancellationToken cancellationToken)
    {
        var call = new PlanCall(request.CampaignId, request.IdempotencyKey)
            .With("sessionId", request.SessionId)
            .With("planId", request.PlanId);
        var table = await PlanTable.Read(_sessions, request.CampaignId, request.Token!);
        if (!table.IsSuccess) return ApiResponse<JsonElement?>.From(table);
        if (table.Data is not { } open || open.SessionId != request.SessionId)
            return ApiResponse<JsonElement?>.Failure(Errors.SessionNotOpen, 409);
        call.With("table", table.Data?.Param());
        var chosen = await _campaign.SetSessionActivePlan(call, request.Token!);
        if (chosen.IsSuccess)
        {
            // Null or left out takes the plan off: the table then plays no session of the schedule.
            Guid? planId = request.PlanId.ValueKind == JsonValueKind.String && request.PlanId.TryGetGuid(out var id) ? id : null;
            // The plan is already chosen, so a failure is only logged: a missed link leaves the scheduled session
            // unmarked; a missed unlink lets this table's game mark the taken-off plan's session played.
            var linked = await _users.LinkGameSession(request.CampaignId, planId, request.SessionId, request.Token!);
            if (!linked.IsSuccess)
                _log.LogError("Session {Session} of campaign {Campaign} is not linked to the schedule of plan {Plan}: {Error}", request.SessionId, request.CampaignId, planId, linked.Error);
        }
        return chosen.ToApiResponse(r => (JsonElement?)r.GetProperty("sessionPlans"), "Error in SetSessionActivePlan");
    }
}
