using System.Text.Json;
using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using Application.Commands.User.Campaign.Plan;
using MediatR;

namespace Application.Commands.User.Campaign.Plan.SetSessionActivePlan;

public class SetSessionActivePlanCommandHandler : IRequestHandler<SetSessionActivePlanCommand, ApiResponse<JsonElement?>>
{
    private readonly ICampaignRpcClient _campaign;
    private readonly ISessionRpcClient _sessions;

    public SetSessionActivePlanCommandHandler(ICampaignRpcClient campaign, ISessionRpcClient sessions) { _campaign = campaign; _sessions = sessions; }

    public async Task<ApiResponse<JsonElement?>> Handle(SetSessionActivePlanCommand request, CancellationToken cancellationToken)
    {
        var call = new PlanCall(request.CampaignId, request.IdempotencyKey)
            .With("sessionId", request.SessionId)
            .With("planId", request.PlanId);
        var table = await PlanTable.Read(_sessions, request.CampaignId, request.Token!);
        if (!table.IsSuccess) return ApiResponse<JsonElement?>.Failure(table.Error!, table.StatusCode);
        if (table.Data is not { } open || open.SessionId != request.SessionId)
            return ApiResponse<JsonElement?>.Failure(PlanTable.NotOpen, 409);
        call.With("table", table.Data?.Param());
        return (await _campaign.SetSessionActivePlan(call, request.Token!)).ToApiResponse(r => (JsonElement?)r.GetProperty("sessionPlans"), "Error in SetSessionActivePlan");
    }
}
