using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;

namespace Application.Queries.User.Session.GetEffectInfo;

// What is written of the spell, the feature or the item an effect comes of (EffectRowData.SourceId).
public class GetEffectInfoQuery : UserRequest<EffectInfoData>
{
    public Guid SessionId { get; set; }
    public Guid SourceId { get; set; }
}
