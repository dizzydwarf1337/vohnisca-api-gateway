using System.Text.Json;
using System.Text.Json.Serialization;
using Application.Core.Mediatr.Requests.UserRequest;

namespace Application.Commands.User.Campaign.Plan.DeletePlan;

public class DeletePlanCommand : UserRequest<JsonElement?>
{
    [JsonIgnore] public Guid CampaignId { get; set; }
    [JsonIgnore] public Guid PlanId { get; set; }
    [JsonIgnore] public int? ExpectedVersion { get; set; }
}
