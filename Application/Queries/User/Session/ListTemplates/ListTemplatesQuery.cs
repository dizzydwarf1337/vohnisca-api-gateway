using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;

namespace Application.Queries.User.Session.ListTemplates;

// Stage 6 (09-stage6-contract): the stat blocks an open Template choice (Key) of a spell or a feature (SourceId)
// may take; the server filters by the kind, the challenge, the forms known and the target, if picked.
public class ListTemplatesQuery : UserRequest<List<CreatureTemplateData>>
{
    public Guid SessionId { get; set; }
    public Guid CharacterId { get; set; }
    public Guid SourceId { get; set; }
    public Guid Key { get; set; }
    public Guid? TargetTokenId { get; set; }
    public string? Search { get; set; }
    // The language Search is written in.
    public string? Locale { get; set; }
}
