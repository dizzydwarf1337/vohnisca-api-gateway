using System.Text.Json;
using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Queries.User.Campaign.Plan.ListCardPlanUsages;

public class ListCardPlanUsagesQueryHandler : IRequestHandler<ListCardPlanUsagesQuery, ApiResponse<JsonElement?>>
{
    private readonly ICampaignRpcClient _campaign;

    public ListCardPlanUsagesQueryHandler(ICampaignRpcClient campaign) { _campaign = campaign; }

    public async Task<ApiResponse<JsonElement?>> Handle(ListCardPlanUsagesQuery request, CancellationToken cancellationToken)
    {
        var call = new PlanCall(request.CampaignId, null)
            .With("cardId", request.CardId);
        return (await _campaign.ListCardPlanUsages(call, request.Token!)).ToApiResponse(r => (JsonElement?)r.GetProperty("usages"), "Error in ListCardPlanUsages");
    }
}
