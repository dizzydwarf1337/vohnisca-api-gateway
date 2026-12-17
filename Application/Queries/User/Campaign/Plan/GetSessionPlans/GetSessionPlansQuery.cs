using System.Text.Json;
using System.Text.Json.Serialization;
using Application.Core.Mediatr.Requests.UserRequest;

namespace Application.Queries.User.Campaign.Plan.GetSessionPlans;

public class GetSessionPlansQuery : UserRequest<JsonElement?>
{
    [JsonIgnore] public Guid CampaignId { get; set; }
    [JsonIgnore] public Guid SessionId { get; set; }
}
