using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;
using Application.Core.Responses;
using MediatR;

namespace Application.Queries.User.Campaign.Shop.GetShopPurchase;

public class GetShopPurchaseQuery : UserRequest<ShopPurchaseData>
{
    public Guid PurchaseId { get; set; }
}

