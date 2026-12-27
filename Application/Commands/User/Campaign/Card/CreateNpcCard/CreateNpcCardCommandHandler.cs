using Application.Commands.User.Campaign.Card.SaveCardStatBlock;
using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Campaign.Card.CreateNpcCard;

public class CreateNpcCardCommandHandler : IRequestHandler<CreateNpcCardCommand, ApiResponse<CampaignCardData>>
{
    private readonly ICampaignRpcClient _campaignRpcClient;
    private readonly IWorkshopRpcClient _workshop;

    public CreateNpcCardCommandHandler(ICampaignRpcClient campaignRpcClient, IWorkshopRpcClient workshop)
        => (_campaignRpcClient, _workshop) = (campaignRpcClient, workshop);

    public async Task<ApiResponse<CampaignCardData>> Handle(CreateNpcCardCommand request, CancellationToken cancellationToken)
    {
        var result = await _campaignRpcClient.WithSource(_workshop, request.RefId, request.Token!, () => _campaignRpcClient.CreateNpcCard(
            request.CampaignId, request.ChapterId, request.RefId, request.Title,
            request.Content, request.ContentFormat, request.ImageId, request.Token!, request.IsPublic, request.GmNote));
        return result.ToApiResponse(x => x.Card, "Error creating npc card");
    }
}
