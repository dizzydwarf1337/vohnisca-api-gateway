using System.Text.Json;
using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Campaign.Trash.RestoreFromTrash;

public class RestoreFromTrashCommandHandler(ICampaignRpcClient campaign) : IRequestHandler<RestoreFromTrashCommand, ApiResponse<JsonElement?>>
{
    public async Task<ApiResponse<JsonElement?>> Handle(RestoreFromTrashCommand request, CancellationToken cancellationToken)
        => (await campaign.RestoreFromTrash(request.CampaignId, request.DeletionId, request.Token!)).ToApiResponse(r => (JsonElement?)r, "Error in RestoreFromTrash");
}
