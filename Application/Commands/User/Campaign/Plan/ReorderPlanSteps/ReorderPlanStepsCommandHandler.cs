using System.Text.Json;
using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Campaign.Plan.ReorderPlanSteps;

public class ReorderPlanStepsCommandHandler : IRequestHandler<ReorderPlanStepsCommand, ApiResponse<JsonElement?>>
{
    private readonly ICampaignRpcClient _campaign;

    public ReorderPlanStepsCommandHandler(ICampaignRpcClient campaign) { _campaign = campaign; }

    public async Task<ApiResponse<JsonElement?>> Handle(ReorderPlanStepsCommand request, CancellationToken cancellationToken)
    {
        var call = new PlanCall(request.CampaignId, request.IdempotencyKey)
            .With("planId", request.PlanId)
            .With("expectedVersion", request.ExpectedVersion)
            .With("stepIds", request.StepIds);
        return (await _campaign.ReorderPlanSteps(call, request.Token!)).ToApiResponse(r => (JsonElement?)r.GetProperty("plan"), "Error in ReorderPlanSteps");
    }
}
