using System.Text.Json;
using System.Text.Json.Serialization;
using Application.Core.Mediatr.Requests.UserRequest;

namespace Application.Commands.User.Campaign.Plan.UpdatePlan;

public class UpdatePlanCommand : UserRequest<JsonElement?>
{
    [JsonIgnore] public Guid CampaignId { get; set; }
    [JsonIgnore] public Guid PlanId { get; set; }
    public int? ExpectedVersion { get; set; }
    public JsonElement Title { get; set; }
    public JsonElement ChapterId { get; set; }
    public JsonElement Summary { get; set; }
    public JsonElement SummaryFormat { get; set; }
    public JsonElement GmNotes { get; set; }
    public JsonElement GmNotesFormat { get; set; }
    public JsonElement Status { get; set; }
}
