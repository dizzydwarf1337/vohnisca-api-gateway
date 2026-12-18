using System.Text.Json;
using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Queries.User.Campaign.Plan.ListPlans;

public class ListPlansQueryHandler : IRequestHandler<ListPlansQuery, ApiResponse<JsonElement?>>
{
    private readonly ICampaignRpcClient _campaign;

    public ListPlansQueryHandler(ICampaignRpcClient campaign) { _campaign = campaign; }

    public async Task<ApiResponse<JsonElement?>> Handle(ListPlansQuery request, CancellationToken cancellationToken)
    {
        var filters = new Dictionary<string, object>();
        if (request.Status is { Count: > 0 } status) filters["status"] = status;
        if (request.ChapterId is { } chapter) filters["chapterId"] = chapter;
        if (!string.IsNullOrWhiteSpace(request.Search)) filters["search"] = request.Search;
        var call = new PlanCall(request.CampaignId)
            .With("filters", filters.Count > 0 ? filters : null)
            .With("page", request.Page)
            .With("pageSize", request.PageSize)
            .With("sortBy", request.SortBy)
            .With("sortDir", request.SortDir);
        return (await _campaign.ListPlans(call, request.Token!)).ToApiResponse(r => (JsonElement?)r, "Error in ListPlans");
    }
}
