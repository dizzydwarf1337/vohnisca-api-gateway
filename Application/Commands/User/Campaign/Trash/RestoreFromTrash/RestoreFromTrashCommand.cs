using System.Text.Json;
using Application.Core.Mediatr.Requests.UserRequest;

namespace Application.Commands.User.Campaign.Trash.RestoreFromTrash;

public class RestoreFromTrashCommand : UserRequest<JsonElement?>
{
    public Guid CampaignId { get; set; }
    public Guid DeletionId { get; set; }
}
