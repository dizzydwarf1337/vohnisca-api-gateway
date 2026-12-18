using System.Text.Json;
using System.Text.Json.Serialization;
using Application.Core.Mediatr.Requests.UserRequest;

namespace Application.Queries.User.Campaign.Permission.GetMyPermissions;

public class GetMyPermissionsQuery : UserRequest<JsonElement?>
{
    [JsonIgnore] public Guid CampaignId { get; set; }
}
