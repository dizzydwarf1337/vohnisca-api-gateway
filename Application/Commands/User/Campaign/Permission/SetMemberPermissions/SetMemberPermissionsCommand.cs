using System.Text.Json;
using System.Text.Json.Serialization;
using Application.Core.Mediatr.Requests.UserRequest;

namespace Application.Commands.User.Campaign.Permission.SetMemberPermissions;

// Stage 09: the creator saves a co-master's whole set; the campaign service checks every key and the version.
public class SetMemberPermissionsCommand : UserRequest<JsonElement?>
{
    [JsonIgnore] public Guid CampaignId { get; set; }
    [JsonIgnore] public Guid TargetUserId { get; set; }
    public List<string>? Permissions { get; set; }
    public string? Template { get; set; }
    public long? ExpectedVersion { get; set; }
}
