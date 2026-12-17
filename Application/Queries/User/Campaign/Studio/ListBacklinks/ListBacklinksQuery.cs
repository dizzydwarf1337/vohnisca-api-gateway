using System.Text.Json;
using System.Text.Json.Serialization;
using Application.Core.Mediatr.Requests.UserRequest;

namespace Application.Queries.User.Campaign.Studio.ListBacklinks;

public class ListBacklinksQuery : UserRequest<JsonElement?>
{
    [JsonIgnore] public Guid CampaignId { get; set; }
    public string? TargetType { get; set; }
    public Guid TargetId { get; set; }
}
