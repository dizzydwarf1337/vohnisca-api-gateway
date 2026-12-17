using System.Text.Json;
using System.Text.Json.Serialization;
using Application.Core.Mediatr.Requests.UserRequest;

namespace Application.Commands.User.Campaign.Plan.RemovePlanMaterial;

public class RemovePlanMaterialCommand : UserRequest<JsonElement?>
{
    [JsonIgnore] public Guid CampaignId { get; set; }
    [JsonIgnore] public Guid PlanId { get; set; }
    [JsonIgnore] public Guid MaterialId { get; set; }
    [JsonIgnore] public int? ExpectedVersion { get; set; }
}
