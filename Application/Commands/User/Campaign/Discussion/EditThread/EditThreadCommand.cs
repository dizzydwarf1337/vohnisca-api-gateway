using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;

namespace Application.Commands.User.Campaign.Discussion.EditThread;

public class EditThreadCommand : UserRequest<ThreadData>
{
    public Guid ThreadId { get; set; }
    public string Title { get; set; } = string.Empty;
}
