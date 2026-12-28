using Application.Commands.User.Character.RestCharacter;
using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Queries.User.Character.GetRestSwaps;

public class GetRestSwapsQueryHandler(ICharacterRpcClient client, ICampaignRpcClient? campaigns = null)
    : IRequestHandler<GetRestSwapsQuery, ApiResponse<List<RestSwapRow>>>
{
    public async Task<ApiResponse<List<RestSwapRow>>> Handle(GetRestSwapsQuery request, CancellationToken cancellationToken)
    {
        var master = await CampaignMaster.Verified(campaigns, request.CampaignId, request.UserId, request.Token!);
        var result = await client.GetRestSwaps(request.CharacterId, request.LongRest, master, request.Token!);
        return result.ToApiResponse(x => x, "Error getting what a rest can change");
    }
}
