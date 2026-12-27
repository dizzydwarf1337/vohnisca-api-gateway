using Application.Core.ApiResponse;
using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Campaign.Item.TransferToHero;

public record HeroTransferData(Guid TransferId);

// A hero gives a thing or coins to another one of the campaign. Both sheets are the character service's, and so are the checks.
public class TransferToHeroCommand : UserRequest<HeroTransferData>
{
    public Guid CampaignId { get; set; }
    public Guid FromCharacterId { get; set; }
    public Guid ToCharacterId { get; set; }
    public Guid? ItemId { get; set; }
    public int? Quantity { get; set; }
    // In copper.
    public int? Coins { get; set; }
}

public class TransferToHeroCommandHandler(ICharacterRpcClient characters) : IRequestHandler<TransferToHeroCommand, ApiResponse<HeroTransferData>>
{
    public async Task<ApiResponse<HeroTransferData>> Handle(TransferToHeroCommand request, CancellationToken ct)
        => (await characters.TransferToHero(request, request.Token)).ToApiResponse(said => said, "Error giving to another hero");
}
