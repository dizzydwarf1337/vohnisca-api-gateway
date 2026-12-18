using System.Text.Json;
using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Queries.User.Campaign.Permission.ListCoMasters;

public class ListCoMastersQueryHandler : IRequestHandler<ListCoMastersQuery, ApiResponse<JsonElement?>>
{
    private readonly ICampaignRpcClient _campaign;

    public ListCoMastersQueryHandler(ICampaignRpcClient campaign) { _campaign = campaign; }

    public async Task<ApiResponse<JsonElement?>> Handle(ListCoMastersQuery request, CancellationToken cancellationToken)
        => (await _campaign.ListCoMasters(new PlanCall(request.CampaignId), request.Token!)).ToApiResponse(r => (JsonElement?)r.GetProperty("coMasters"), "Error in ListCoMasters");
}
