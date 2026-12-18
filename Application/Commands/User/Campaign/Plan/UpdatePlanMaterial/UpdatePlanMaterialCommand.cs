using System.Text.Json;
using System.Text.Json.Serialization;
using Application.Core.Mediatr.Requests.UserRequest;

namespace Application.Commands.User.Campaign.Plan.UpdatePlanMaterial;

public class UpdatePlanMaterialCommand : UserRequest<JsonElement?>
{
    [JsonIgnore] public Guid CampaignId { get; set; }
    [JsonIgnore] public Guid PlanId { get; set; }
    [JsonIgnore] public Guid MaterialId { get; set; }
    public int? ExpectedVersion { get; set; }
    public JsonElement CardId { get; set; }
    public JsonElement Note { get; set; }
}
