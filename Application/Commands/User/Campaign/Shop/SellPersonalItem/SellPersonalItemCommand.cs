using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;

namespace Application.Commands.User.Campaign.Shop.SellPersonalItem;

public class SellPersonalItemCommand : UserRequest<ShopPurchaseData>
{
    public Guid CardId { get; set; }
    public Guid CharacterId { get; set; }
    public Guid ItemRefId { get; set; }
    public Guid? InstanceId { get; set; }
    public int Quantity { get; set; } = 1;
}

