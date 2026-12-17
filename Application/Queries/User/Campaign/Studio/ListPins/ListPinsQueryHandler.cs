using System.Text.Json;
using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Queries.User.Campaign.Studio.ListPins;

public class ListPinsQueryHandler : IRequestHandler<ListPinsQuery, ApiResponse<JsonElement?>>
{
    private readonly ICampaignRpcClient _campaign;

    public ListPinsQueryHandler(ICampaignRpcClient campaign) { _campaign = campaign; }

    public async Task<ApiResponse<JsonElement?>> Handle(ListPinsQuery request, CancellationToken cancellationToken)
        => (await _campaign.ListPins(new PlanCall(request.CampaignId), request.Token!)).ToApiResponse(r => (JsonElement?)r, "Error in ListPins");
}
