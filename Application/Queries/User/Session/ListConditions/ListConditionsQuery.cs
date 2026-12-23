using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;

namespace Application.Queries.User.Session.ListConditions;

// Stage 7: the conditions of a session's table — the SRD's and its GM's own (names, rule text, icon keys).
public class ListConditionsQuery : UserRequest<List<ConditionInfoData>>
{
    public Guid SessionId { get; set; }
}
