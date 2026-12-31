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
// pictures are the user service's, asked for once for the whole page.
public class CommunityCampaignsHandler(ICampaignRpcClient campaign, IUserRpcClient users) :
    IRequestHandler<ListCommunityCampaignsQuery, ApiResponse<JsonElement?>>,
    IRequestHandler<GetCommunityCampaignQuery, ApiResponse<JsonElement?>>
{
    public Task<ApiResponse<JsonElement?>> Handle(ListCommunityCampaignsQuery request, CancellationToken cancellationToken)
        => Ask("ListCommunityCampaigns", request.Parameters, request.Token!, said => said["items"] as JsonArray ?? []);

    public Task<ApiResponse<JsonElement?>> Handle(GetCommunityCampaignQuery request, CancellationToken cancellationToken)
        => Ask("GetCommunityCampaign", new() { ["campaignId"] = request.CampaignId }, request.Token!, said => [said]);

    private async Task<ApiResponse<JsonElement?>> Ask(string method, Dictionary<string, object> parameters, string token, Func<JsonObject, IEnumerable<JsonNode?>> rows)
    {
        var found = await campaign.Item(method, parameters, token);
        if (!found.IsSuccess || JsonSerializer.SerializeToNode(found.Data) is not JsonObject said)
            return ApiResponse<JsonElement?>.From(found, Errors.Unexpected.Saying($"Error in {method}"));
        await Introduce(rows(said).OfType<JsonObject>().ToList(), token);
        return ApiResponse<JsonElement?>.Success(JsonSerializer.SerializeToElement(said));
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
