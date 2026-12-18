using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;

namespace Application.Queries.User.Session.GetCampaignHistory;

// The campaign's sessions over, newest first, and its totals (to its members).
public class GetCampaignHistoryQuery : UserRequest<CampaignHistoryData>
{
    public Guid CampaignId { get; set; }
    // How many sessions, newest first (none: the session service's default).
    public int? Take { get; set; }
    // How many of the newest to pass over first: the page of the Sessions tab (none: from the newest).
    public int? Skip { get; set; }
    // That one session only, however many came after it (closing a plan's episode from the archive).
    public Guid? SessionId { get; set; }
}
