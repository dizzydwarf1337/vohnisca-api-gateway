using System.Text.Json;
using System.Text.Json.Serialization;
using Application.Core.Mediatr.Requests.UserRequest;

namespace Application.Commands.User.Campaign.Plan.SetPlanStepState;

public class SetPlanStepStateCommand : UserRequest<JsonElement?>
{
    [JsonIgnore] public Guid CampaignId { get; set; }
    [JsonIgnore] public Guid PlanId { get; set; }
    [JsonIgnore] public Guid StepId { get; set; }
    public int? ExpectedVersion { get; set; }
    public string? State { get; set; }
}
