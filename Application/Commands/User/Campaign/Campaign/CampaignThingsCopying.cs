using System.Text.Json;
using Application.Interfaces.RpcClients;

namespace Application.Commands.User.Campaign.Campaign;

public record CampaignRef(string Kind, Guid Id);

// What a campaign's cards stand on, copied by the workshop for whoever the method is about: a taker or a published version.
public static class CampaignThingsCopying
{
    private sealed record Sources(CampaignRef[]? Refs);

    // sources: the answer of GetCampaignSources. A campaign of the catalog's things alone asks nothing of the workshop.
    public static async Task<RpcResult<CampaignThings>> CopyThings(this IWorkshopRpcClient workshop, string method, JsonElement sources,
        Func<CampaignRef[], object> request, string token)
    {
        if (sources.Deserialize<Sources>(JsonSerializerOptions.Web)?.Refs is not { Length: > 0 } refs) return RpcResult<CampaignThings>.Success(new());
        var copied = await workshop.Builder(method, JsonSerializer.SerializeToElement(request(refs), JsonSerializerOptions.Web), token);
        return copied.IsSuccess
            ? RpcResult<CampaignThings>.Success(copied.Data.Deserialize<CampaignThings>(JsonSerializerOptions.Web) ?? new())
            : RpcResult<CampaignThings>.Failure(copied.Error, copied.StatusCode);
    }
}
