using System.Text.Json;
using System.Text.Json.Nodes;
using Application.Core.ApiResponse;
using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Queries.User.Campaign.Community;

public class ListCommunityCampaignsQuery : UserRequest<JsonElement?>
{
    public required Dictionary<string, object> Parameters { get; init; }
}

public class GetCommunityCampaignQuery : UserRequest<JsonElement?>
{
    public Guid CampaignId { get; init; }
}

// The campaigns shown to the community, in the campaign service's own words. It knows their authors by the ids: the names and the
// pictures are the user service's, asked for once for the whole page. What stays out of a copy is told to the creator by both: the campaign
// service knows what the campaign names, the workshop what that stands on (a class's spell list, the maps of a world's regions).
public class CommunityCampaignsHandler(ICampaignRpcClient campaign, IUserRpcClient users, IWorkshopRpcClient workshop) :
    IRequestHandler<ListCommunityCampaignsQuery, ApiResponse<JsonElement?>>,
    IRequestHandler<GetCommunityCampaignQuery, ApiResponse<JsonElement?>>
{
    public Task<ApiResponse<JsonElement?>> Handle(ListCommunityCampaignsQuery request, CancellationToken cancellationToken)
        => Ask("ListCommunityCampaigns", request.Parameters, request.Token!, said => said["items"] as JsonArray ?? [], _ => Task.FromResult<ApiResponse<JsonElement?>?>(null));

    public Task<ApiResponse<JsonElement?>> Handle(GetCommunityCampaignQuery request, CancellationToken cancellationToken)
        => Ask("GetCommunityCampaign", new() { ["campaignId"] = request.CampaignId }, request.Token!, said => [said],
            said => AddUnpublished(said, request.CampaignId, request.Token!));

    // add: what else goes into the answer; not null: why it couldn't be.
    private async Task<ApiResponse<JsonElement?>> Ask(string method, Dictionary<string, object> parameters, string token, Func<JsonObject, IEnumerable<JsonNode?>> rows,
        Func<JsonObject, Task<ApiResponse<JsonElement?>?>> add)
    {
        var found = await campaign.Item(method, parameters, token);
        if (!found.IsSuccess || JsonSerializer.SerializeToNode(found.Data) is not JsonObject said)
            return ApiResponse<JsonElement?>.From(found, Errors.Unexpected.Saying($"Error in {method}"));
        if (await add(said) is { } refused) return refused;
        await Introduce(rows(said).OfType<JsonObject>().ToList(), token);
        return ApiResponse<JsonElement?>.Success(JsonSerializer.SerializeToElement(said));
    }

    // The workshop away: nobody knows what stays behind, and that is the answer. A list with holes would be taken for the whole one.
    private async Task<ApiResponse<JsonElement?>?> AddUnpublished(JsonObject said, Guid campaignId, string token)
    {
        if (said["leftOut"] is not JsonArray left) return null;
        var known = left.OfType<JsonObject>().ToDictionary(one => $"{one["id"]}".ToLowerInvariant(), one => (bool?)one["isMine"] == true);
        var named = known.Where(one => one.Value && Guid.TryParse(one.Key, out _)).Select(one => one.Key);
        var found = await workshop.Builder("ListUnpublishedOfCampaign", JsonSerializer.SerializeToElement(new { campaignId, named }), token);
        // One taken from another author is never published, so nothing is told of what its copies would lack.
        if (found.Error?.Code == "community.taken-not-published") return null;
        if (!found.IsSuccess) return ApiResponse<JsonElement?>.From(found, Errors.Unexpected.Saying("Error in ListUnpublishedOfCampaign"));
        foreach (var one in found.Data.GetProperty("items").EnumerateArray())
            if (!known.ContainsKey(one.GetProperty("id").GetString()!.ToLowerInvariant()))
                left.Add(new JsonObject
                {
                    ["kind"] = one.GetProperty("kind").GetString(), ["id"] = one.GetProperty("id").GetString(), ["name"] = one.GetProperty("name").GetString(),
                    ["isMine"] = true, ["isTaken"] = one.GetProperty("isTaken").GetBoolean(),
                });
        return null;
    }

    // Whoever is deleted is left without a name. The user service away: the page is shown all the same, with what the row had.
    private async Task Introduce(List<JsonObject> rows, string token)
    {
        var owners = rows.ToDictionary(row => row, row => Guid.TryParse((string?)row["owner"]?["id"], out var id) ? id : Guid.Empty);
        var ids = owners.Values.Where(id => id != Guid.Empty).Distinct().ToList();
        if (ids.Count == 0) return;
        var people = (await users.GetPeople(ids, token)).Data?.ToDictionary(p => p.Id);
        foreach (var (row, id) in owners)
        {
            var person = people?.GetValueOrDefault(id);
            var known = people is null ? (string?)row["owner"]?["userName"] : person?.UserName;
            row["owner"] = new JsonObject { ["id"] = id.ToString(), ["userName"] = known ?? "", ["profilePicturePath"] = person?.ProfilePicturePath ?? "" };
        }
    }
}
