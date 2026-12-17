using System.Text.Json;
using System.Text.Json.Serialization;
using Application.Core.Mediatr.Requests.UserRequest;

namespace Application.Queries.User.Campaign.Permission.GetPermissionRegistry;

public class GetPermissionRegistryQuery : UserRequest<JsonElement?>
{
}
