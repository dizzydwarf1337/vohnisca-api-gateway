using System.Text.Json;
using System.Text.Json.Serialization;
using Application.Core.Mediatr.Requests.UserRequest;

namespace Application.Commands.User.Campaign.Plan.ClosePlanEpisodesForSession;

public class ClosePlanEpisodesForSessionCommand : UserRequest<JsonElement?>
{
    [JsonIgnore] public Guid CampaignId { get; set; }
    [JsonIgnore] public Guid SessionId { get; set; }
    public string? Outcome { get; set; }
}
