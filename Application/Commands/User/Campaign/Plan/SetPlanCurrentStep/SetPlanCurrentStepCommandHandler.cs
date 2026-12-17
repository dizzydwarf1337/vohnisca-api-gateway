using System.Text.Json;
using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using Application.Commands.User.Campaign.Plan;
using MediatR;

namespace Application.Commands.User.Campaign.Plan.SetPlanCurrentStep;

public class SetPlanCurrentStepCommandHandler : IRequestHandler<SetPlanCurrentStepCommand, ApiResponse<JsonElement?>>
{
    private readonly ICampaignRpcClient _campaign;
    private readonly ISessionRpcClient _sessions;

    public SetPlanCurrentStepCommandHandler(ICampaignRpcClient campaign, ISessionRpcClient sessions) { _campaign = campaign; _sessions = sessions; }

    public async Task<ApiResponse<JsonElement?>> Handle(SetPlanCurrentStepCommand request, CancellationToken cancellationToken)
    {
        var call = new PlanCall(request.CampaignId, request.IdempotencyKey)
            .With("planId", request.PlanId)
            .With("expectedVersion", request.ExpectedVersion)
            .With("stepId", request.StepId);
        var table = await PlanTable.Read(_sessions, request.CampaignId, request.Token!);
        if (!table.IsSuccess) return ApiResponse<JsonElement?>.Failure(table.Error!, table.StatusCode);
        call.With("table", table.Data?.Param());
        return (await _campaign.SetPlanCurrentStep(call, request.Token!)).ToApiResponse(r => (JsonElement?)r.GetProperty("plan"), "Error in SetPlanCurrentStep");
    }
}
