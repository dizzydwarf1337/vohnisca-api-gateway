using System.Text.Json;
using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Campaign.Plan.UpdatePlanMaterial;

public class UpdatePlanMaterialCommandHandler : IRequestHandler<UpdatePlanMaterialCommand, ApiResponse<JsonElement?>>
{
    private readonly ICampaignRpcClient _campaign;

    public UpdatePlanMaterialCommandHandler(ICampaignRpcClient campaign) { _campaign = campaign; }

    public async Task<ApiResponse<JsonElement?>> Handle(UpdatePlanMaterialCommand request, CancellationToken cancellationToken)
    {
        var call = new PlanCall(request.CampaignId, request.IdempotencyKey)
            .With("planId", request.PlanId)
            .With("materialId", request.MaterialId)
            .With("expectedVersion", request.ExpectedVersion)
            .With("cardId", request.CardId)
            .With("note", request.Note);
        return (await _campaign.UpdatePlanMaterial(call, request.Token!)).ToApiResponse(r => (JsonElement?)r.GetProperty("plan"), "Error in UpdatePlanMaterial");
    }
}
