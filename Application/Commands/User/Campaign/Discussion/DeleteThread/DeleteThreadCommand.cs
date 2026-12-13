using Application.Core.Mediatr.Requests.UserRequest;
using MediatR;

namespace Application.Commands.User.Campaign.Discussion.DeleteThread;

public class DeleteThreadCommand : UserRequest<Unit>
{
    public Guid ThreadId { get; set; }
}
