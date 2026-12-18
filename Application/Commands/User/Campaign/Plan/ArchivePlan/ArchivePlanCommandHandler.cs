using System.Text.Json;
using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Campaign.Plan.ArchivePlan;

public class ArchivePlanCommandHandler : IRequestHandler<ArchivePlanCommand, ApiResponse<JsonElement?>>
{
    private readonly ICampaignRpcClient _campaign;

    public ArchivePlanCommandHandler(ICampaignRpcClient campaign) { _campaign = campaign; }

    public async Task<ApiResponse<JsonElement?>> Handle(ArchivePlanCommand request, CancellationToken cancellationToken)
    {
        var call = new PlanCall(request.CampaignId, request.IdempotencyKey)
            .With("planId", request.PlanId)
            .With("expectedVersion", request.ExpectedVersion);
        return (await _campaign.ArchivePlan(call, request.Token!)).ToApiResponse(r => (JsonElement?)r.GetProperty("plan"), "Error in ArchivePlan");
    }
}
