using System.Text.Json;
using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Queries.User.Campaign.Studio.ListBacklinks;

public class ListBacklinksQueryHandler : IRequestHandler<ListBacklinksQuery, ApiResponse<JsonElement?>>
{
    private readonly ICampaignRpcClient _campaign;

    public ListBacklinksQueryHandler(ICampaignRpcClient campaign) { _campaign = campaign; }

    public async Task<ApiResponse<JsonElement?>> Handle(ListBacklinksQuery request, CancellationToken cancellationToken)
        => (await _campaign.ListBacklinks(new PlanCall(request.CampaignId).With("targetType", request.TargetType).With("targetId", request.TargetId), request.Token!)).ToApiResponse(r => (JsonElement?)r, "Error in ListBacklinks");
}
