using System.Text.Json;
using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Campaign.Studio.BulkCards;

public class BulkCardsCommandHandler : IRequestHandler<BulkCardsCommand, ApiResponse<JsonElement?>>
{
    private readonly ICampaignRpcClient _campaign;

    public BulkCardsCommandHandler(ICampaignRpcClient campaign) { _campaign = campaign; }

    public async Task<ApiResponse<JsonElement?>> Handle(BulkCardsCommand request, CancellationToken cancellationToken)
    {
        var call = new PlanCall(request.CampaignId)
            .With("action", request.Action)
            .With("cardIds", request.CardIds)
            .With("isPublic", request.IsPublic)
            .With("chapterId", request.ChapterId);
        return (await _campaign.BulkCards(call, request.Token!)).ToApiResponse(r => (JsonElement?)r, "Error in BulkCards");
    }
}
