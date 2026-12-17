using System.Text.Json;
using System.Text.Json.Serialization;
using Application.Core.Mediatr.Requests.UserRequest;

namespace Application.Commands.User.Campaign.Plan.PublishPlanEpisodeRecap;

public class PublishPlanEpisodeRecapCommand : UserRequest<JsonElement?>
{
    [JsonIgnore] public Guid CampaignId { get; set; }
    [JsonIgnore] public Guid PlanId { get; set; }
    [JsonIgnore] public Guid EpisodeId { get; set; }
    public string? Title { get; set; }
    public JsonElement ChapterId { get; set; }
    public bool? IsPublic { get; set; }
}
