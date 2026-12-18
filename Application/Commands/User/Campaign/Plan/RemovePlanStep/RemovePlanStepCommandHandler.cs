using System.Text.Json;
using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using Application.Commands.User.Campaign.Plan;
using MediatR;

namespace Application.Commands.User.Campaign.Plan.RemovePlanStep;

public class RemovePlanStepCommandHandler : IRequestHandler<RemovePlanStepCommand, ApiResponse<JsonElement?>>
{
    private readonly ICampaignRpcClient _campaign;
    private readonly ISessionRpcClient _sessions;

    public RemovePlanStepCommandHandler(ICampaignRpcClient campaign, ISessionRpcClient sessions) { _campaign = campaign; _sessions = sessions; }

    public async Task<ApiResponse<JsonElement?>> Handle(RemovePlanStepCommand request, CancellationToken cancellationToken)
    {
        var call = new PlanCall(request.CampaignId, request.IdempotencyKey)
            .With("planId", request.PlanId)
            .With("stepId", request.StepId)
            .With("expectedVersion", request.ExpectedVersion);
        var table = await PlanTable.Read(_sessions, request.CampaignId, request.Token!);
        if (!table.IsSuccess) return ApiResponse<JsonElement?>.Failure(table.Error!, table.StatusCode);
        call.With("table", table.Data?.Param());
        return (await _campaign.RemovePlanStep(call, request.Token!)).ToApiResponse(r => (JsonElement?)r.GetProperty("plan"), "Error in RemovePlanStep");
    }
}
