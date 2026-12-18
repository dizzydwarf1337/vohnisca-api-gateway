using System.Text.Json;
using System.Text.Json.Serialization;
using Application.Core.Mediatr.Requests.UserRequest;

namespace Application.Commands.User.Campaign.Plan.AddPlanMaterial;

public class AddPlanMaterialCommand : UserRequest<JsonElement?>
{
    [JsonIgnore] public Guid CampaignId { get; set; }
    [JsonIgnore] public Guid PlanId { get; set; }
    public int? ExpectedVersion { get; set; }
    public JsonElement StepId { get; set; }
    public Guid? CardId { get; set; }
    public JsonElement Note { get; set; }
}
