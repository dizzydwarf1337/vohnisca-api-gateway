using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;
using Application.Core.Responses;
using MediatR;

namespace Application.Commands.User.Campaign.Shop.CancelPurchase;

public class CancelPurchaseCommand : UserRequest<ShopPurchaseData>
{
    public Guid PurchaseId { get; set; }
}

