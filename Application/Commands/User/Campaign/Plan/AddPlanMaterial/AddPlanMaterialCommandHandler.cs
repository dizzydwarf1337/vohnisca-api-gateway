using System.Text.Json;
using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Campaign.Plan.AddPlanMaterial;

public class AddPlanMaterialCommandHandler : IRequestHandler<AddPlanMaterialCommand, ApiResponse<JsonElement?>>
{
    private readonly ICampaignRpcClient _campaign;

    public AddPlanMaterialCommandHandler(ICampaignRpcClient campaign) { _campaign = campaign; }

    public async Task<ApiResponse<JsonElement?>> Handle(AddPlanMaterialCommand request, CancellationToken cancellationToken)
    {
        var call = new PlanCall(request.CampaignId, request.IdempotencyKey)
            .With("planId", request.PlanId)
            .With("expectedVersion", request.ExpectedVersion)
            .With("stepId", request.StepId)
            .With("cardId", request.CardId)
            .With("note", request.Note);
        return (await _campaign.AddPlanMaterial(call, request.Token!)).ToApiResponse(r => (JsonElement?)r.GetProperty("plan"), "Error in AddPlanMaterial");
    }
}
