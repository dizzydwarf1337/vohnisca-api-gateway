using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;
using Application.Core.Responses;
using MediatR;

namespace Application.Commands.User.Campaign.Shop.DeleteShopCard;

public class DeleteShopCardCommand : UserRequest<Unit>
{
    public Guid CardId { get; set; }
}

