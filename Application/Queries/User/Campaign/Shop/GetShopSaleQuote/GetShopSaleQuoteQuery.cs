using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;

namespace Application.Queries.User.Campaign.Shop.GetShopSaleQuote;

public class GetShopSaleQuoteQuery : UserRequest<ShopSaleQuoteData>
{
    public Guid CardId { get; set; }
    public Guid CharacterId { get; set; }
    public Guid ItemRefId { get; set; }
    public Guid? InstanceId { get; set; }
}
