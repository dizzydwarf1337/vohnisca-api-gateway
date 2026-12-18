using System.Text.Json;
using System.Text.Json.Serialization;
using Application.Core.Mediatr.Requests.UserRequest;

namespace Application.Queries.User.Campaign.Permission.ListPermissionChanges;

public class ListPermissionChangesQuery : UserRequest<JsonElement?>
{
    [JsonIgnore] public Guid CampaignId { get; set; }
    public int? Page { get; set; }
    public int? PageSize { get; set; }
}
