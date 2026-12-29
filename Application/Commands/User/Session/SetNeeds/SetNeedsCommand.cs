using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;

namespace Application.Commands.User.Session.SetNeeds;

// Hunger and thirst on or off, and whether there is plenty of food or water around the party (the GM's).
public class SetNeedsCommand : UserRequest<SessionData>
{
    public Guid SessionId { get; set; }
    public bool On { get; set; }
    public bool FoodAround { get; set; }
    public bool WaterAround { get; set; }
}
