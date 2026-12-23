using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;

namespace Application.Commands.User.Session.SetTokenLight;

// A token's light: the GM sets Bright / Dim (feet); a player lights an item its character carries (stage 9: the item's own
// light, by InstanceId — the inventory row's itemId), or none to put it out.
public class SetTokenLightCommand : UserRequest<SessionSceneData>
{
    public Guid SessionId { get; set; }
    public Guid TokenId { get; set; }
    public int Bright { get; set; }
    public int Dim { get; set; }
    public Guid? InstanceId { get; set; }
}
