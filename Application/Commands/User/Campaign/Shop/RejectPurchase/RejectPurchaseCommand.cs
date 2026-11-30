using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;
using Application.Core.Responses;
using MediatR;

namespace Application.Commands.User.Campaign.Shop.RejectPurchase;

public class RejectPurchaseCommand : UserRequest<ShopPurchaseData>
{
    public Guid PurchaseId { get; set; }
    public string? Reason { get; set; }
}

