using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;

namespace Application.Commands.User.Campaign.Card.CopyNpcCard;

public class CopyNpcCardCommand : UserRequest<CampaignCardData>
{
    public Guid CardId { get; set; }
    public Guid? ChapterId { get; set; }
}
