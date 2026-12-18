using System.Text.Json;
using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Queries.User.Campaign.Permission.GetPermissionRegistry;

public class GetPermissionRegistryQueryHandler : IRequestHandler<GetPermissionRegistryQuery, ApiResponse<JsonElement?>>
{
    private readonly ICampaignRpcClient _campaign;

    public GetPermissionRegistryQueryHandler(ICampaignRpcClient campaign) { _campaign = campaign; }

    public async Task<ApiResponse<JsonElement?>> Handle(GetPermissionRegistryQuery request, CancellationToken cancellationToken)
        => (await _campaign.GetPermissionRegistry(request.Token!)).ToApiResponse(r => (JsonElement?)r, "Error in GetPermissionRegistry");
}
