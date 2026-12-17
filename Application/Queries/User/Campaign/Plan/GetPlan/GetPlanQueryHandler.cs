using System.Text.Json;
using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Queries.User.Campaign.Plan.GetPlan;

public class GetPlanQueryHandler : IRequestHandler<GetPlanQuery, ApiResponse<JsonElement?>>
{
    private readonly ICampaignRpcClient _campaign;

    public GetPlanQueryHandler(ICampaignRpcClient campaign) { _campaign = campaign; }

    public async Task<ApiResponse<JsonElement?>> Handle(GetPlanQuery request, CancellationToken cancellationToken)
    {
        var call = new PlanCall(request.CampaignId, null)
            .With("planId", request.PlanId);
        return (await _campaign.GetPlan(call, request.Token!)).ToApiResponse(r => (JsonElement?)r.GetProperty("plan"), "Error in GetPlan");
    }
}
