using System.Text.Json;
using System.Text.Json.Serialization;
using Application.Core.Mediatr.Requests.UserRequest;

namespace Application.Commands.User.Campaign.Plan.CreatePlan;

public class CreatePlanCommand : UserRequest<JsonElement?>
{
    [JsonIgnore] public Guid CampaignId { get; set; }
    public string? Title { get; set; }
    public JsonElement ChapterId { get; set; }
    public JsonElement MaterialChapterIds { get; set; }
    public JsonElement StepsFromChapter { get; set; }
}
