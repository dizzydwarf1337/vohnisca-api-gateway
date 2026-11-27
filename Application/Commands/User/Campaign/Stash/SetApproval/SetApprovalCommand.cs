using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;
using System.Text.Json.Serialization;

namespace Application.Commands.User.Campaign.Stash.SetApproval;

public class SetApprovalCommand : UserRequest<StashData>
{
    [JsonIgnore] public Guid StashId { get; set; }
    public bool? RequireApproval { get; set; }
}
