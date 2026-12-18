using System.Text.Json;
using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using Application.Commands.User.Campaign.Plan;
using MediatR;

namespace Application.Commands.User.Campaign.Plan.SetPlanStepState;

public class SetPlanStepStateCommandHandler : IRequestHandler<SetPlanStepStateCommand, ApiResponse<JsonElement?>>
{
    private readonly ICampaignRpcClient _campaign;
    private readonly ISessionRpcClient _sessions;

    public SetPlanStepStateCommandHandler(ICampaignRpcClient campaign, ISessionRpcClient sessions) { _campaign = campaign; _sessions = sessions; }

    public async Task<ApiResponse<JsonElement?>> Handle(SetPlanStepStateCommand request, CancellationToken cancellationToken)
    {
        var call = new PlanCall(request.CampaignId, request.IdempotencyKey)
            .With("planId", request.PlanId)
            .With("stepId", request.StepId)
            .With("expectedVersion", request.ExpectedVersion)
            .With("state", request.State);
        var table = await PlanTable.Read(_sessions, request.CampaignId, request.Token!);
        if (!table.IsSuccess) return ApiResponse<JsonElement?>.Failure(table.Error!, table.StatusCode);
        call.With("table", table.Data?.Param());
        return (await _campaign.SetPlanStepState(call, request.Token!)).ToApiResponse(r => (JsonElement?)r.GetProperty("plan"), "Error in SetPlanStepState");
    }
}
