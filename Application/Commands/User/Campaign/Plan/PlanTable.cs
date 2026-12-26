using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using Application.Queries.User.Session.GetCampaignSession;

namespace Application.Commands.User.Campaign.Plan;

// The campaign's open session as the session service says it is (08-contract.md §5.3): the only source of the
// `table` campaign-service trusts for a plan's progress. A client never names it — whatever session id a
// request carries is checked against this.
public static class PlanTable
{
    public sealed record Open(Guid SessionId, Guid GmUserId, string Status)
    {
        public Dictionary<string, object> Param() => new() { ["sessionId"] = SessionId, ["gmUserId"] = GmUserId, ["status"] = Status };
    }

    public static async Task<RpcResult<Open?>> Read(ISessionRpcClient sessions, Guid campaignId, string token)
    {
        var answer = await sessions.GetCampaignSession(new GetCampaignSessionQuery { CampaignId = campaignId }, token);
        if (!answer.IsSuccess) return RpcResult<Open?>.Failure(answer.Error ?? Errors.Unexpected.Saying("Could not read the campaign's session"), answer.StatusCode);

        return RpcResult<Open?>.Success(answer.Data?.Session is { } s && s.CampaignId == campaignId ? new Open(s.Id, s.GmUserId, s.Status) : null);
    }
}
