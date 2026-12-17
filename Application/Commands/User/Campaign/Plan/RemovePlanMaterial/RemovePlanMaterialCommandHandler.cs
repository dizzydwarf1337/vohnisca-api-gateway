using System.Text.Json;
using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Campaign.Plan.RemovePlanMaterial;

public class RemovePlanMaterialCommandHandler : IRequestHandler<RemovePlanMaterialCommand, ApiResponse<JsonElement?>>
{
    private readonly ICampaignRpcClient _campaign;

    public RemovePlanMaterialCommandHandler(ICampaignRpcClient campaign) { _campaign = campaign; }

    public async Task<ApiResponse<JsonElement?>> Handle(RemovePlanMaterialCommand request, CancellationToken cancellationToken)
    {
        var call = new PlanCall(request.CampaignId, request.IdempotencyKey)
            .With("planId", request.PlanId)
            .With("materialId", request.MaterialId)
            .With("expectedVersion", request.ExpectedVersion);
        return (await _campaign.RemovePlanMaterial(call, request.Token!)).ToApiResponse(r => (JsonElement?)r.GetProperty("plan"), "Error in RemovePlanMaterial");
    }
}
