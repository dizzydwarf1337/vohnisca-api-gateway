using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Queries.User.Campaign.Card.ListCampaignCards;

public class ListCampaignCardsQueryHandler : IRequestHandler<ListCampaignCardsQuery, ApiResponse<object>>
{
    private readonly ICampaignRpcClient _campaignRpcClient;

    public ListCampaignCardsQueryHandler(ICampaignRpcClient campaignRpcClient)
        => _campaignRpcClient = campaignRpcClient;

    public async Task<ApiResponse<object>> Handle(ListCampaignCardsQuery request, CancellationToken cancellationToken)
    {
        var filters = new Dictionary<string, object>();
        if (request.Search is not null) filters["search"] = request.Search;
        if (request.Visibility is not null) filters["visibility"] = request.Visibility;
        if (request.Roles is not null) filters["roles"] = request.Roles;
        if (request.CreatureTypes is not null) filters["creatureTypes"] = request.CreatureTypes;
        if (request.ChallengeRatings is not null) filters["challengeRatings"] = request.ChallengeRatings;
        if (request.ItemMode is not null) filters["itemMode"] = request.ItemMode;
        if (request.FilterContainer) filters["containerId"] = request.ContainerId!;
        var result = await _campaignRpcClient.ListCampaignCards(request.CampaignId, request.Kind, request.ChapterId,
            request.AllChapters, request.Page, request.PageSize, request.Token, filters);
        return result.ToApiResponse<CardsResponse, object>(x => request.Paged ? x : x.Items, "Error listing campaign cards");
    }
}
