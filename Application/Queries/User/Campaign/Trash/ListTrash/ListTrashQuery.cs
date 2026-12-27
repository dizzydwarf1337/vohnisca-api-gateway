using System.Text.Json;
using Application.Core.Mediatr.Requests.UserRequest;

namespace Application.Queries.User.Campaign.Trash.ListTrash;

public class ListTrashQuery : UserRequest<JsonElement?>
{
    public Guid CampaignId { get; set; }
}
