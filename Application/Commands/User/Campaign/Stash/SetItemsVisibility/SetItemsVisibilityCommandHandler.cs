using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Campaign.Stash.SetItemsVisibility;

public class SetItemsVisibilityCommandHandler(ICampaignRpcClient campaigns) : IRequestHandler<SetItemsVisibilityCommand, ApiResponse<StashData>>
{
    public async Task<ApiResponse<StashData>> Handle(SetItemsVisibilityCommand request, CancellationToken ct)
    {
        // Left out, it must not be read as "hide".
        if (request.StashId == Guid.Empty || request.ItemIds is not { Count: > 0 } || request.IsOpen is null)
            return ApiResponse<StashData>.Failure(Errors.Required.Saying("Choose the items and whether the players see them"), 400);
        var result = await campaigns.SetStashItemsVisibility(request.StashId, request.ItemIds.ToArray(), request.IsOpen.Value, request.Token);
        return result.ToApiResponse(x => x.Stash, "Could not save what the players see");
    }
}
