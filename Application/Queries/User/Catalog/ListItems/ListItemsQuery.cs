using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;

namespace Application.Queries.User.Catalog.ListItems;

public class ListItemsQuery : UserRequest<ItemListPage>
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 100;
    // "all" by default (what the viewer can see); also "mine", "system", "global" — the workshop decides.
    public string? Scope { get; set; }
    public string? Search { get; set; }
    // The language Search is written in.
    public string? Locale { get; set; }
    // "name" or "text"; none: the workshop's old search of both at once.
    public string? Match { get; set; }
    public bool Grouped { get; set; }
    public string? FamilyKey { get; set; }
    public string[]? Categories { get; set; }
    public string[]? Rarities { get; set; }
    public bool? RequiresAttunement { get; set; }
    public int? MinValueInCopper { get; set; }
    public int? MaxValueInCopper { get; set; }
    public string[]? Labels { get; set; }
}
