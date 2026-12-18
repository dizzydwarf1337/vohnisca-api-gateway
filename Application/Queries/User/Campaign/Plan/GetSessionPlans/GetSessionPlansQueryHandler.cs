using System.Text.Json;
using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using Application.Commands.User.Campaign.Plan;
using MediatR;

namespace Application.Queries.User.Campaign.Plan.GetSessionPlans;

public class GetSessionPlansQueryHandler : IRequestHandler<GetSessionPlansQuery, ApiResponse<JsonElement?>>
{
    private readonly ICampaignRpcClient _campaign;
    private readonly ISessionRpcClient _sessions;

    public GetSessionPlansQueryHandler(ICampaignRpcClient campaign, ISessionRpcClient sessions) { _campaign = campaign; _sessions = sessions; }

    public async Task<ApiResponse<JsonElement?>> Handle(GetSessionPlansQuery request, CancellationToken cancellationToken)
    {
        var call = new PlanCall(request.CampaignId, null)
            .With("sessionId", request.SessionId);
        var table = await PlanTable.Read(_sessions, request.CampaignId, request.Token!);
        if (!table.IsSuccess) return ApiResponse<JsonElement?>.Failure(table.Error!, table.StatusCode);
        if (table.Data is not { } open || open.SessionId != request.SessionId)
            return ApiResponse<JsonElement?>.Failure(PlanTable.NotOpen, 409);
        call.With("table", table.Data?.Param());
        return (await _campaign.GetSessionPlans(call, request.Token!)).ToApiResponse(r => (JsonElement?)r.GetProperty("sessionPlans"), "Error in GetSessionPlans");
    }
}
