using System.Text.Json;
using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Queries.User.Campaign.Trash.ListTrash;

public class ListTrashQueryHandler(ICampaignRpcClient campaign) : IRequestHandler<ListTrashQuery, ApiResponse<JsonElement?>>
{
    public async Task<ApiResponse<JsonElement?>> Handle(ListTrashQuery request, CancellationToken cancellationToken)
        => (await campaign.ListTrash(request.CampaignId, request.Token!)).ToApiResponse(r => (JsonElement?)r, "Error in ListTrash");
}
