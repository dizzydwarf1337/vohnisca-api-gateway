using Application.Interfaces.RpcClients;
using Application.Queries.User.Session.GetCampaignSession;

namespace Application.Commands.User.Campaign.Plan;

// The campaign's open session as the session service says it is (08-contract.md §5.3): the only source of the
// `table` campaign-service trusts for a plan's progress. A client never names it — whatever session id a
// request carries is checked against this.
public static class PlanTable
{
    public const string NotOpen = "session.not_open: The session is not this campaign's open session";
    public const string StillOpen = "session.still_open: The session is still open";
    public const string ArchiveUnavailable = "session.archive_unavailable: The session archive could not be read; try again";
    public const string NotInArchive = "session.not_in_archive: The session is not in the campaign's archive; say how it ended";

    public sealed record Open(Guid SessionId, Guid GmUserId, string Status)
    {
        public Dictionary<string, object> Param() => new() { ["sessionId"] = SessionId, ["gmUserId"] = GmUserId, ["status"] = Status };
    }

    public static async Task<RpcResult<Open?>> Read(ISessionRpcClient sessions, Guid campaignId, string token)
    {
        var answer = await sessions.GetCampaignSession(new GetCampaignSessionQuery { CampaignId = campaignId }, token);
        if (!answer.IsSuccess) return RpcResult<Open?>.Failure(answer.Error ?? "Could not read the campaign's session", answer.StatusCode);

        return RpcResult<Open?>.Success(answer.Data?.Session is { } s && s.CampaignId == campaignId ? new Open(s.Id, s.GmUserId, s.Status) : null);
    }
}
