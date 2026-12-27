using System.Text.Json;
using Application.Core.ApiResponse;
using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Queries.User.Campaign.Card.ListSourceUses;

// Where a workshop entry stands: what a person is told before they delete it (ITM-16).
public class ListSourceUsesQuery : UserRequest<JsonElement?>
{
    public Guid RefId { get; init; }
}

public class ListSourceUsesQueryHandler(ICampaignRpcClient campaign) : IRequestHandler<ListSourceUsesQuery, ApiResponse<JsonElement?>>
{
    public async Task<ApiResponse<JsonElement?>> Handle(ListSourceUsesQuery request, CancellationToken cancellationToken)
        => (await campaign.ListSourceUses(request.RefId, request.Token!)).ToApiResponse(x => (JsonElement?)x, "Error listing where it is used");
}
