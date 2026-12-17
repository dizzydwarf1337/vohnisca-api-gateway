using System.Text.Json;
using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Campaign.Studio.Pin;

public class PinCommandHandler : IRequestHandler<PinCommand, ApiResponse<JsonElement?>>
{
    private readonly ICampaignRpcClient _campaign;

    public PinCommandHandler(ICampaignRpcClient campaign) { _campaign = campaign; }

    public async Task<ApiResponse<JsonElement?>> Handle(PinCommand request, CancellationToken cancellationToken)
        => (await _campaign.Pin(new PlanCall(request.CampaignId).With("targetType", request.TargetType).With("targetId", request.TargetId), request.Token!)).ToApiResponse(r => (JsonElement?)r, "Error in Pin");
}
