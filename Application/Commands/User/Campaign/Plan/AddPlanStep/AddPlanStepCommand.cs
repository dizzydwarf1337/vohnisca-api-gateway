using System.Text.Json;
using System.Text.Json.Serialization;
using Application.Core.Mediatr.Requests.UserRequest;

namespace Application.Commands.User.Campaign.Plan.AddPlanStep;

public class AddPlanStepCommand : UserRequest<JsonElement?>
{
    [JsonIgnore] public Guid CampaignId { get; set; }
    [JsonIgnore] public Guid PlanId { get; set; }
    public int? ExpectedVersion { get; set; }
    public string? Title { get; set; }
    public JsonElement AfterStepId { get; set; }
    public JsonElement Description { get; set; }
    public JsonElement DescriptionFormat { get; set; }
    public JsonElement GmNotes { get; set; }
    public JsonElement GmNotesFormat { get; set; }
    public JsonElement SceneCardId { get; set; }
    public JsonElement ChapterId { get; set; }
    public JsonElement ChapterHeading { get; set; }
    public JsonElement ChapterHeadingIndex { get; set; }
}
