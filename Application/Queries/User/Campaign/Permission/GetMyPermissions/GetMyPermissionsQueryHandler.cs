using System.Text.Json;
using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Queries.User.Campaign.Permission.GetMyPermissions;

public class GetMyPermissionsQueryHandler : IRequestHandler<GetMyPermissionsQuery, ApiResponse<JsonElement?>>
{
    private readonly ICampaignRpcClient _campaign;

    public GetMyPermissionsQueryHandler(ICampaignRpcClient campaign) { _campaign = campaign; }

    public async Task<ApiResponse<JsonElement?>> Handle(GetMyPermissionsQuery request, CancellationToken cancellationToken)
        => (await _campaign.GetMyPermissions(new PlanCall(request.CampaignId), request.Token!)).ToApiResponse(r => (JsonElement?)r, "Error in GetMyPermissions");
}
