using System.Text.Json;
using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Campaign.Studio.Unpin;

public class UnpinCommandHandler : IRequestHandler<UnpinCommand, ApiResponse<JsonElement?>>
{
    private readonly ICampaignRpcClient _campaign;

    public UnpinCommandHandler(ICampaignRpcClient campaign) { _campaign = campaign; }

    public async Task<ApiResponse<JsonElement?>> Handle(UnpinCommand request, CancellationToken cancellationToken)
        => (await _campaign.Unpin(new PlanCall(request.CampaignId).With("pinId", request.PinId), request.Token!)).ToApiResponse(r => (JsonElement?)r, "Error in Unpin");
}
