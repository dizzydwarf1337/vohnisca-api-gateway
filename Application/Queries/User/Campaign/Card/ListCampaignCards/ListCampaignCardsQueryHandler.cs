using Application.Core.ApiResponse;
using Application.Core.Localization;
using Application.Interfaces.RpcClients;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.Queries.User.Campaign.Card.ListCampaignCards;

public class ListCampaignCardsQueryHandler : IRequestHandler<ListCampaignCardsQuery, ApiResponse<object>>
{
    private const string Failed = "Error listing campaign cards";
    private readonly ICampaignRpcClient _campaignRpcClient;
    private readonly IWorkshopRpcClient _workshop;
    private readonly ILogger<ListCampaignCardsQueryHandler> _logger;

    public ListCampaignCardsQueryHandler(ICampaignRpcClient campaignRpcClient, IWorkshopRpcClient workshop, ILogger<ListCampaignCardsQueryHandler> logger)
        => (_campaignRpcClient, _workshop, _logger) = (campaignRpcClient, workshop, logger);

    public async Task<ApiResponse<object>> Handle(ListCampaignCardsQuery request, CancellationToken cancellationToken)
    {
        var filters = new Dictionary<string, object>();
        if (request.Search is not null) filters["search"] = request.Search;
        if (await CatalogMatches.Find(_workshop, _logger, request.Locale, request.Search, request.Token!, cancellationToken) is { } entryIds)
            filters["entryIds"] = entryIds;
        if (request.Visibility is not null) filters["visibility"] = request.Visibility;
        if (request.Roles is not null) filters["roles"] = request.Roles;
        if (request.CreatureTypes is not null) filters["creatureTypes"] = request.CreatureTypes;
        if (request.ChallengeRatings is not null) filters["challengeRatings"] = request.ChallengeRatings;
        if (request.ItemMode is not null) filters["itemMode"] = request.ItemMode;
        if (request.FilterContainer) filters["containerId"] = request.ContainerId!;
        Task<RpcResult<CardsResponse>> Page(int page, int pageSize) => _campaignRpcClient.ListCampaignCards(request.CampaignId, request.Kind,
            request.ChapterId, request.AllChapters, page, pageSize, request.Token, filters);
        if (request.Paged)
            return (await Page(request.Page, request.PageSize)).ToApiResponse<CardsResponse, object>(x => x, Failed);

        // A bare list has nowhere to say that there is more: it is always all of them.
        var cards = new List<CampaignCardData>();
        for (var page = 1; ; page++)
        {
            var result = await Page(page, ListCampaignCardsQueryValidator.LargestPage);
            if (result.Data is not { } read) return result.ToApiResponse<CardsResponse, object>(x => x.Items, Failed);
            cards.AddRange(read.Items);
            if (!read.HasNextPage) return ApiResponse<object>.Success(cards);
        }
    }
}
