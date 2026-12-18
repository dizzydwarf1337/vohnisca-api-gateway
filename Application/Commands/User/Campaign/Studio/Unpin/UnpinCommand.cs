using System.Text.Json;
using System.Text.Json.Serialization;
using Application.Core.Mediatr.Requests.UserRequest;

namespace Application.Commands.User.Campaign.Studio.Unpin;

public class UnpinCommand : UserRequest<JsonElement?>
{
    [JsonIgnore] public Guid CampaignId { get; set; }
    [JsonIgnore] public long PinId { get; set; }
}
