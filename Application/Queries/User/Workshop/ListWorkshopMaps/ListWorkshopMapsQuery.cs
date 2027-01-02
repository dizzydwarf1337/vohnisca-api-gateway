using Application.Core.Mediatr.Requests.UserRequest;
using Application.Core.Responses;
using Application.Interfaces.RpcClients;

namespace Application.Queries.User.Workshop.ListWorkshopMaps;

public class ListWorkshopMapsQuery : UserRequest<PaginationResponse<WorkshopMapRow>>
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 50;
    public bool Mine { get; set; }
    // "all" by default (what the viewer can see); also "mine", "system", "global" — the workshop decides.
    public string? Scope { get; set; }
    public string? Search { get; set; }
    // The viewer's language: of a ready map, the workshop lists the copy in it.
    public string? Locale { get; set; }
    public string[]? Labels { get; set; }
}
