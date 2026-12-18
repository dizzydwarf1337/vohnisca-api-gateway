using System.Text.Json;
using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using Application.Commands.User.Campaign.Plan;
using Application.Queries.User.Session.GetCampaignHistory;
using MediatR;

namespace Application.Commands.User.Campaign.Plan.ClosePlanEpisodesForSession;

public class ClosePlanEpisodesForSessionCommandHandler : IRequestHandler<ClosePlanEpisodesForSessionCommand, ApiResponse<JsonElement?>>
{
    private readonly ICampaignRpcClient _campaign;
    private readonly ISessionRpcClient _sessions;

    public ClosePlanEpisodesForSessionCommandHandler(ICampaignRpcClient campaign, ISessionRpcClient sessions) { _campaign = campaign; _sessions = sessions; }

    public async Task<ApiResponse<JsonElement?>> Handle(ClosePlanEpisodesForSessionCommand request, CancellationToken cancellationToken)
    {
        var call = new PlanCall(request.CampaignId, request.IdempotencyKey)
            .With("sessionId", request.SessionId);
        var table = await PlanTable.Read(_sessions, request.CampaignId, request.Token!);
        if (!table.IsSuccess) return ApiResponse<JsonElement?>.Failure(table.Error!, table.StatusCode);
        if (table.Data?.SessionId == request.SessionId) return ApiResponse<JsonElement?>.Failure(PlanTable.StillOpen, 409);
        // The archive's word over the client's: "ended" was played, "cancelled" a lobby called off.
        var archive = await _sessions.GetCampaignHistory(new GetCampaignHistoryQuery { CampaignId = request.CampaignId, SessionId = request.SessionId, Take = 1 }, request.Token!);
        // An archive that could not answer is not an archive without the session: the master's word is taken
        // only for the latter, or a lost reply would let a played evening be closed as called off.
        if (!archive.IsSuccess)
            return ApiResponse<JsonElement?>.Failure($"{PlanTable.ArchiveUnavailable} ({archive.Error})", archive.StatusCode is >= 400 and < 500 ? archive.StatusCode : 503);
        var record = archive.Data?.Sessions?.FirstOrDefault(s => s.Id == request.SessionId);
        if (record is null && request.Outcome is not ("played" or "cancelled"))
            return ApiResponse<JsonElement?>.Failure(PlanTable.NotInArchive, 409);
        call.With("outcome", record is null ? request.Outcome : record.Status == "ended" ? "played" : "cancelled")
            .With("source", record is null ? "manual" : "archive")
            .With("table", table.Data?.Param());
        return (await _campaign.ClosePlanEpisodesForSession(call, request.Token!)).ToApiResponse(r => (JsonElement?)r, "Error in ClosePlanEpisodesForSession");
    }
}
