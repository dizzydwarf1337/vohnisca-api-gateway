using System.Text.Json;
using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Campaign.Plan.AddPlanStep;

public class AddPlanStepCommandHandler : IRequestHandler<AddPlanStepCommand, ApiResponse<JsonElement?>>
{
    private readonly ICampaignRpcClient _campaign;

    public AddPlanStepCommandHandler(ICampaignRpcClient campaign) { _campaign = campaign; }

    public async Task<ApiResponse<JsonElement?>> Handle(AddPlanStepCommand request, CancellationToken cancellationToken)
    {
        var call = new PlanCall(request.CampaignId, request.IdempotencyKey)
            .With("planId", request.PlanId)
            .With("expectedVersion", request.ExpectedVersion)
            .With("title", request.Title)
            .With("afterStepId", request.AfterStepId)
            .With("description", request.Description)
            .With("descriptionFormat", request.DescriptionFormat)
            .With("gmNotes", request.GmNotes)
            .With("gmNotesFormat", request.GmNotesFormat)
            .With("sceneCardId", request.SceneCardId)
            .With("chapterId", request.ChapterId)
            .With("chapterHeading", request.ChapterHeading)
            .With("chapterHeadingIndex", request.ChapterHeadingIndex);
        return (await _campaign.AddPlanStep(call, request.Token!)).ToApiResponse(r => (JsonElement?)r.GetProperty("plan"), "Error in AddPlanStep");
    }
}
