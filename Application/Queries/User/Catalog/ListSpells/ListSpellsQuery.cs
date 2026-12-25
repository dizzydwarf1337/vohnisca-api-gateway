using Application.Core.Mediatr.Requests.UserRequest;
using Application.Core.Responses;
using Application.Interfaces.RpcClients;

namespace Application.Queries.User.Catalog.ListSpells;

public class ListSpellsQuery : UserRequest<PaginationResponse<SpellListRow>>
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 100;
    public int? Level { get; set; }
    public int? MaxLevel { get; set; }
    public List<Guid>? ClassIds { get; set; }
    public bool NoReaction { get; set; }
    public string? Search { get; set; }
    // The language Search is written in.
    public string? Locale { get; set; }
    public string? Scope { get; set; }
}
