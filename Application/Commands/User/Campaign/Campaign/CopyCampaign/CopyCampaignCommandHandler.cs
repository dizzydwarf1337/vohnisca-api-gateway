using System.Text.Json;
using Application.Commands.User.Campaign.Card.SaveCardStatBlock;
using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Campaign.Campaign.CopyCampaign;

// A campaign of the community becomes the taker's own, in two services: the workshop copies what its cards stand on, the campaign service the
// campaign, with the new ids in place of the old. Both know a repeat by the key: sent again with it after a failure, a press finishes the same
// copy. With another key it makes another set of the workshop's copies, and those of the first stay with the taker: nothing removes them.
public class CopyCampaignCommandHandler(ICampaignRpcClient campaign, IWorkshopRpcClient workshop)
    : IRequestHandler<CopyCampaignCommand, ApiResponse<CampaignData>>
{
    private sealed record Ref(string Kind, Guid Id);
    private sealed record Sources(Ref[]? Refs);
    private sealed record Made(CampaignCopyEntry[]? Copies, CampaignCopyLevel[]? Levels);

    public async Task<ApiResponse<CampaignData>> Handle(CopyCampaignCommand request, CancellationToken cancellationToken)
    {
        var (id, token) = (request.CampaignId, request.Token!);
        var key = request.IdempotencyKey ?? Guid.NewGuid().ToString();

        var asked = await campaign.Item("GetCampaignSources", new() { ["campaignId"] = id }, token);
        if (!asked.IsSuccess)
        {
            // A press sent again may have its campaign already, whatever became of the source since (taken back, or the taker plays in it).
            if (asked.Declined() && request.IdempotencyKey is not null && await campaign.CopyCampaign(id, key, [], [], token) is { IsSuccess: true } finished)
                return finished.ToApiResponse(x => x.Campaign);
            return ApiResponse<CampaignData>.From(asked);
        }
        var refs = asked.Data.Deserialize<Sources>(JsonSerializerOptions.Web)?.Refs ?? [];

        Made? made = null;
        if (refs.Length > 0)
        {
            var copied = await workshop.Builder("CopyForCampaign", JsonSerializer.SerializeToElement(new { campaignId = id, key, refs }, JsonSerializerOptions.Web), token);
            if (!copied.IsSuccess) return ApiResponse<CampaignData>.From(copied);
            made = copied.Data.Deserialize<Made>(JsonSerializerOptions.Web);
        }

        var result = await campaign.CopyCampaign(id, key, made?.Copies ?? [], made?.Levels ?? [], token);
        // The campaign service hears of the workshop's changes seconds later. Not a final word, then: the client is to keep its key and repeat.
        if (result.Is("campaign.copy-incomplete")) return ApiResponse<CampaignData>.From(result, statusCode: 503);
        return result.ToApiResponse(x => x.Campaign, "Error copying the campaign");
    }
}
