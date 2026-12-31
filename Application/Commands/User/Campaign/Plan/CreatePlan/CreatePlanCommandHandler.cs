using System.Text.Json;
using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Campaign.Plan.CreatePlan;

public class CreatePlanCommandHandler : IRequestHandler<CreatePlanCommand, ApiResponse<JsonElement?>>
{
    private readonly ICampaignRpcClient _campaign;

    public CreatePlanCommandHandler(ICampaignRpcClient campaign) { _campaign = campaign; }

    public async Task<ApiResponse<JsonElement?>> Handle(CreatePlanCommand request, CancellationToken cancellationToken)
    {
        var call = new PlanCall(request.CampaignId, request.IdempotencyKey)
            .With("title", request.Title)
            .With("chapterId", request.ChapterId)
            .With("materialChapterIds", request.MaterialChapterIds)
            .With("stepsFromChapter", request.StepsFromChapter);
        return (await _campaign.CreatePlan(call, request.Token!)).ToApiResponse(r => (JsonElement?)r.GetProperty("plan"), "Error in CreatePlan");
    }
}
