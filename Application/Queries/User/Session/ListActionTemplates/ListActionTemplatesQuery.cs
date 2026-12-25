using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;

namespace Application.Queries.User.Session.ListActionTemplates;

// The stat blocks an open Template choice (Key) of a creature's action (Shapechange of a dragon) may take, by the creature's
// Challenge Rating and its stat block's terms.
public class ListActionTemplatesQuery : UserRequest<List<CreatureTemplateData>>
{
    public Guid SessionId { get; set; }
    public Guid TokenId { get; set; }
    public Guid ActionId { get; set; }
    public Guid Key { get; set; }
    public Guid? TargetTokenId { get; set; }
    public string? Search { get; set; }
    // The language Search is written in.
    public string? Locale { get; set; }
}
