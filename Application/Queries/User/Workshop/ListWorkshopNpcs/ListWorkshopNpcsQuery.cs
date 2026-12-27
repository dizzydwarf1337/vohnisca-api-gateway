using Application.Core.Mediatr.Requests.UserRequest;
using Application.Core.Responses;
using Application.Interfaces.RpcClients;

namespace Application.Queries.User.Workshop.ListWorkshopNpcs;

public class ListWorkshopNpcsQuery : UserRequest<PaginationResponse<WorkshopNpcRow>>
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 50;
    public bool Mine { get; set; }
    // "all" by default (what the viewer can see); also "mine", "system", "global" — the workshop decides.
    public string? Scope { get; set; }
    public string? Search { get; set; }
    // The language Search is written in.
    public string? Locale { get; set; }
    public string? Role { get; set; }
    public string? CreatureType { get; set; }
    public double? ChallengeRating { get; set; }
    public string[]? Roles { get; set; }
    public string[]? CreatureTypes { get; set; }
    public double[]? ChallengeRatings { get; set; }
    public string[]? Labels { get; set; }
}
