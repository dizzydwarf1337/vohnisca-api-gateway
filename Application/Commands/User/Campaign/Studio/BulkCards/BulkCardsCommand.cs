using System.Text.Json;
using System.Text.Json.Serialization;
using Application.Core.Mediatr.Requests.UserRequest;

namespace Application.Commands.User.Campaign.Studio.BulkCards;

public class BulkCardsCommand : UserRequest<JsonElement?>
{
    [JsonIgnore] public Guid CampaignId { get; set; }
    public string? Action { get; set; }
    public List<Guid>? CardIds { get; set; }
    public bool? IsPublic { get; set; }
    public Guid? ChapterId { get; set; }
}
