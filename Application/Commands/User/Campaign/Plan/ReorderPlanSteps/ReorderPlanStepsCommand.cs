using System.Text.Json;
using System.Text.Json.Serialization;
using Application.Core.Mediatr.Requests.UserRequest;

namespace Application.Commands.User.Campaign.Plan.ReorderPlanSteps;

public class ReorderPlanStepsCommand : UserRequest<JsonElement?>
{
    [JsonIgnore] public Guid CampaignId { get; set; }
    [JsonIgnore] public Guid PlanId { get; set; }
    public int? ExpectedVersion { get; set; }
    public List<Guid>? StepIds { get; set; }
}
