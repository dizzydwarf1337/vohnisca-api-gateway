using Application.Commands.User.Campaign.Card.SaveCardStatBlock;
using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Campaign.Campaign.CopyCampaign;

// A campaign of the community becomes the taker's own, in two services: the workshop copies what its cards stand on, the campaign service the
// campaign, with the new ids in place of the old. Both know a repeat by the key: sent again with it after a failure, a press finishes the same
// copy. With another key, or if the author has published a new version before the campaign was made, it makes another set of the workshop's
// copies, and those of the first stay with the taker: nothing removes them.
public class CopyCampaignCommandHandler(ICampaignRpcClient campaign, IWorkshopRpcClient workshop)
    : IRequestHandler<CopyCampaignCommand, ApiResponse<CampaignData>>
{
    public async Task<ApiResponse<CampaignData>> Handle(CopyCampaignCommand request, CancellationToken cancellationToken)
    {
        var (id, token) = (request.CampaignId, request.Token!);
        var key = request.IdempotencyKey ?? Guid.NewGuid().ToString();

        // A press sent again may have its campaign already, whatever became of the source since (taken back, published anew, or the taker plays
        // in it). Asked first: of a new version the workshop would make copies nothing needs.
        if (request.IdempotencyKey is not null)
        {
            var finished = await campaign.CopyCampaign(id, key, new(), token);
            if (finished.IsSuccess || !finished.Declined()) return finished.ToApiResponse(x => x.Campaign, "Error copying the campaign");
        }
        var asked = await campaign.Item("GetCampaignSources", new() { ["campaignId"] = id }, token);
        if (!asked.IsSuccess) return ApiResponse<CampaignData>.From(asked);
        var made = await workshop.CopyThings("CopyForCampaign", asked.Data, refs => new { campaignId = id, key, refs }, token);
        if (!made.IsSuccess) return ApiResponse<CampaignData>.From(made);

        var result = await campaign.CopyCampaign(id, key, made.Data!, token);
        // The campaign service hears of the workshop's changes seconds later. Not a final word, then: the client is to keep its key and repeat.
        if (result.Is("campaign.copy-incomplete")) return ApiResponse<CampaignData>.From(result, statusCode: 503);
        return result.ToApiResponse(x => x.Campaign, "Error copying the campaign");
    }
}
