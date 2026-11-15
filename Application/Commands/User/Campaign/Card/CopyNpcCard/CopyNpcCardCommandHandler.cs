using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Campaign.Card.CopyNpcCard;

public class CopyNpcCardCommandHandler : IRequestHandler<CopyNpcCardCommand, ApiResponse<CampaignCardData>>
{
    private readonly ICampaignRpcClient _campaignRpcClient;

    public CopyNpcCardCommandHandler(ICampaignRpcClient campaignRpcClient)
        => _campaignRpcClient = campaignRpcClient;

    public async Task<ApiResponse<CampaignCardData>> Handle(CopyNpcCardCommand request, CancellationToken cancellationToken)
    {
        var result = await _campaignRpcClient.CopyNpcCard(request.CardId, request.ChapterId, request.Token);
        return result.ToApiResponse(x => x.Card, "Error copying NPC card");
    }
}
