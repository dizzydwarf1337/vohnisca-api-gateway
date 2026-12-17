using System.Text.Json;
using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Campaign.Plan.ReorderPlanMaterials;

public class ReorderPlanMaterialsCommandHandler : IRequestHandler<ReorderPlanMaterialsCommand, ApiResponse<JsonElement?>>
{
    private readonly ICampaignRpcClient _campaign;

    public ReorderPlanMaterialsCommandHandler(ICampaignRpcClient campaign) { _campaign = campaign; }

    public async Task<ApiResponse<JsonElement?>> Handle(ReorderPlanMaterialsCommand request, CancellationToken cancellationToken)
    {
        var call = new PlanCall(request.CampaignId, request.IdempotencyKey)
            .With("planId", request.PlanId)
            .With("expectedVersion", request.ExpectedVersion)
            .With("stepId", request.StepId)
            .With("materialIds", request.MaterialIds);
        return (await _campaign.ReorderPlanMaterials(call, request.Token!)).ToApiResponse(r => (JsonElement?)r.GetProperty("plan"), "Error in ReorderPlanMaterials");
    }
}
