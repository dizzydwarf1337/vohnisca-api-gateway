using System.Text.Json;
using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Campaign.Plan.RestorePlan;

public class RestorePlanCommandHandler : IRequestHandler<RestorePlanCommand, ApiResponse<JsonElement?>>
{
    private readonly ICampaignRpcClient _campaign;

    public RestorePlanCommandHandler(ICampaignRpcClient campaign) { _campaign = campaign; }

    public async Task<ApiResponse<JsonElement?>> Handle(RestorePlanCommand request, CancellationToken cancellationToken)
    {
        var call = new PlanCall(request.CampaignId, request.IdempotencyKey)
            .With("planId", request.PlanId)
            .With("expectedVersion", request.ExpectedVersion);
        return (await _campaign.RestorePlan(call, request.Token!)).ToApiResponse(r => (JsonElement?)r.GetProperty("plan"), "Error in RestorePlan");
    }
}
