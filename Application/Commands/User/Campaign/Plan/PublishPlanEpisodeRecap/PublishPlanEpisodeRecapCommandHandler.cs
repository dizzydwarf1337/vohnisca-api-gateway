using System.Text.Json;
using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Campaign.Plan.PublishPlanEpisodeRecap;

public class PublishPlanEpisodeRecapCommandHandler : IRequestHandler<PublishPlanEpisodeRecapCommand, ApiResponse<JsonElement?>>
{
    private readonly ICampaignRpcClient _campaign;

    public PublishPlanEpisodeRecapCommandHandler(ICampaignRpcClient campaign) { _campaign = campaign; }

    public async Task<ApiResponse<JsonElement?>> Handle(PublishPlanEpisodeRecapCommand request, CancellationToken cancellationToken)
    {
        var call = new PlanCall(request.CampaignId, request.IdempotencyKey)
            .With("planId", request.PlanId)
            .With("episodeId", request.EpisodeId)
            .With("title", request.Title)
            .With("chapterId", request.ChapterId)
            .With("isPublic", request.IsPublic);
        return (await _campaign.PublishPlanEpisodeRecap(call, request.Token!)).ToApiResponse(r => (JsonElement?)r, "Error in PublishPlanEpisodeRecap");
    }
}
