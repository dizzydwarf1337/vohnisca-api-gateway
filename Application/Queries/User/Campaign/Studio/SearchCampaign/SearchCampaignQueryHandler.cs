using System.Text.Json;
using Application.Core.ApiResponse;
using Application.Core.Localization;
using Application.Interfaces.RpcClients;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.Queries.User.Campaign.Studio.SearchCampaign;

public class SearchCampaignQueryHandler : IRequestHandler<SearchCampaignQuery, ApiResponse<JsonElement?>>
{
    private readonly ICampaignRpcClient _campaign;
    private readonly IWorkshopRpcClient _workshop;
    private readonly ILogger<SearchCampaignQueryHandler> _logger;

    public SearchCampaignQueryHandler(ICampaignRpcClient campaign, IWorkshopRpcClient workshop, ILogger<SearchCampaignQueryHandler> logger)
        => (_campaign, _workshop, _logger) = (campaign, workshop, logger);

    public async Task<ApiResponse<JsonElement?>> Handle(SearchCampaignQuery request, CancellationToken cancellationToken)
    {
        var entryIds = await CatalogMatches.Find(_workshop, _logger, request.Locale, request.Q, request.Token!, cancellationToken);
        var call = new PlanCall(request.CampaignId).With("query", request.Q).With("limit", request.Limit).With("entryIds", entryIds).With("inTexts", request.InTexts);
        return (await _campaign.SearchCampaign(call, request.Token!)).ToApiResponse(r => (JsonElement?)r, "Error in SearchCampaign");
    }
}
