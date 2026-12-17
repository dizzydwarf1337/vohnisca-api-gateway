using System.Text.Json;
using System.Text.Json.Serialization;
using Application.Core.Mediatr.Requests.UserRequest;

namespace Application.Commands.User.Campaign.Plan.UpdatePlanEpisode;

public class UpdatePlanEpisodeCommand : UserRequest<JsonElement?>
{
    [JsonIgnore] public Guid CampaignId { get; set; }
    [JsonIgnore] public Guid PlanId { get; set; }
    [JsonIgnore] public Guid EpisodeId { get; set; }
    public int? ExpectedVersion { get; set; }
    public JsonElement EndStepId { get; set; }
    public JsonElement Recap { get; set; }
    public JsonElement RecapFormat { get; set; }
}
