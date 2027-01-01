using System.Text.Json;
using Application.Commands.User.Campaign.Card.SaveCardStatBlock;
using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Campaign.Campaign.PublishCampaign;

// The community gets the campaign as it is now, and keeps it so until the next press: the workshop freezes what its cards stand on, the
// campaign service the campaign. Each press is a version of its own; the one before goes when this one is ready.
public class PublishCampaignCommandHandler(ICampaignRpcClient campaign, IWorkshopRpcClient workshop)
    : IRequestHandler<PublishCampaignCommand, ApiResponse<JsonElement?>>
{
    public async Task<ApiResponse<JsonElement?>> Handle(PublishCampaignCommand request, CancellationToken cancellationToken)
    {
        var (campaignId, token, version) = (request.CampaignId, request.Token!, Guid.NewGuid());

        // The campaign service is told of the version before anything is made for it: should the press end halfway, it has it cleared away.
        var asked = await campaign.Item("GetCampaignSources", new() { ["campaignId"] = campaignId, ["toPublish"] = true, ["version"] = version }, token);
        if (!asked.IsSuccess) return ApiResponse<JsonElement?>.From(asked);
        var frozen = await workshop.CopyThings("FreezeCampaign", asked.Data, refs => new { campaignId, version, refs }, token);
        if (!frozen.IsSuccess) return ApiResponse<JsonElement?>.From(frozen);

        var result = await campaign.PublishCampaign(campaignId, version, frozen.Data!, token);
        // The campaign service hears of the workshop's changes seconds later: the press is to be repeated.
        if (result.Is("campaign.copy-incomplete")) return ApiResponse<JsonElement?>.From(result, statusCode: 503);
        return result.ToApiResponse(said => (JsonElement?)said, "Error publishing the campaign");
    }
}
