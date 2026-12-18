using System.Text.Json;
using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Campaign.Plan.UpdatePlan;

public class UpdatePlanCommandHandler : IRequestHandler<UpdatePlanCommand, ApiResponse<JsonElement?>>
{
    private readonly ICampaignRpcClient _campaign;

    public UpdatePlanCommandHandler(ICampaignRpcClient campaign) { _campaign = campaign; }

    public async Task<ApiResponse<JsonElement?>> Handle(UpdatePlanCommand request, CancellationToken cancellationToken)
    {
        var call = new PlanCall(request.CampaignId, request.IdempotencyKey)
            .With("planId", request.PlanId)
            .With("expectedVersion", request.ExpectedVersion)
            .With("title", request.Title)
            .With("chapterId", request.ChapterId)
            .With("summary", request.Summary)
            .With("summaryFormat", request.SummaryFormat)
            .With("gmNotes", request.GmNotes)
            .With("gmNotesFormat", request.GmNotesFormat)
            .With("status", request.Status);
        return (await _campaign.UpdatePlan(call, request.Token!)).ToApiResponse(r => (JsonElement?)r.GetProperty("plan"), "Error in UpdatePlan");
    }
}
