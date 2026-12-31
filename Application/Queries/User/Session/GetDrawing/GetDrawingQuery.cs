using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;

namespace Application.Queries.User.Session.GetDrawing;

// What is drawn on the table, as the user may see it.
public class GetDrawingQuery : UserRequest<DrawingData>
{
    public Guid SessionId { get; set; }
}
