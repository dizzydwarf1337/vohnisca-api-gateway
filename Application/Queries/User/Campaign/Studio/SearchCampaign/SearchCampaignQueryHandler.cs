using System.Text.Json;
using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Queries.User.Campaign.Studio.SearchCampaign;

public class SearchCampaignQueryHandler : IRequestHandler<SearchCampaignQuery, ApiResponse<JsonElement?>>
{
    private readonly ICampaignRpcClient _campaign;

    public SearchCampaignQueryHandler(ICampaignRpcClient campaign) { _campaign = campaign; }

    public async Task<ApiResponse<JsonElement?>> Handle(SearchCampaignQuery request, CancellationToken cancellationToken)
        => (await _campaign.SearchCampaign(new PlanCall(request.CampaignId).With("query", request.Q).With("limit", request.Limit), request.Token!)).ToApiResponse(r => (JsonElement?)r, "Error in SearchCampaign");
}
