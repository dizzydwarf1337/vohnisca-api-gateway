using Application.Commands.User.Campaign.Card.SaveCardStatBlock;
using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Campaign.Card.SetCardSource;

public class SetCardSourceCommandHandler(ICampaignRpcClient campaign, IWorkshopRpcClient workshop) : IRequestHandler<SetCardSourceCommand, ApiResponse<CampaignCardData>>
{
    public async Task<ApiResponse<CampaignCardData>> Handle(SetCardSourceCommand request, CancellationToken cancellationToken)
    {
        // Left out, it would go on as an id of zeros.
        if (request.RefId == Guid.Empty) return ApiResponse<CampaignCardData>.Failure(Errors.Required.Saying("Choose what the card is of"), 400);
        return (await campaign.WithSource(workshop, request.RefId, request.Token!, () => campaign.SetCardSource(request.CardId, request.RefId, request.Token!)))
            .ToApiResponse(x => x.Card, "Error in SetCardSource");
    }
}
