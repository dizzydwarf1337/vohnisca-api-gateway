using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;
using System.Text.Json.Serialization;

namespace Application.Commands.User.Campaign.Stash.SetItemsVisibility;

public class SetItemsVisibilityCommand : UserRequest<StashData>
{
    [JsonIgnore] public Guid StashId { get; set; }
    public List<Guid>? ItemIds { get; set; }
    public bool? IsOpen { get; set; }
}
