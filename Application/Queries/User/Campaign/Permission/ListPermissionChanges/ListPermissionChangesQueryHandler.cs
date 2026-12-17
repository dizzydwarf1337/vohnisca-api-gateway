using System.Text.Json;
using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Queries.User.Campaign.Permission.ListPermissionChanges;

public class ListPermissionChangesQueryHandler : IRequestHandler<ListPermissionChangesQuery, ApiResponse<JsonElement?>>
{
    private readonly ICampaignRpcClient _campaign;

    public ListPermissionChangesQueryHandler(ICampaignRpcClient campaign) { _campaign = campaign; }

    public async Task<ApiResponse<JsonElement?>> Handle(ListPermissionChangesQuery request, CancellationToken cancellationToken)
        => (await _campaign.ListPermissionChanges(new PlanCall(request.CampaignId).With("page", request.Page).With("pageSize", request.PageSize), request.Token!)).ToApiResponse(r => (JsonElement?)r, "Error in ListPermissionChanges");
}
