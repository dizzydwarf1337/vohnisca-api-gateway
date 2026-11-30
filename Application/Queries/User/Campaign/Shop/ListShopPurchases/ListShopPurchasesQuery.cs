using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;
using Application.Core.Responses;
using MediatR;

namespace Application.Queries.User.Campaign.Shop.ListShopPurchases;

public class ListShopPurchasesQuery : UserRequest<PaginationResponse<ShopPurchaseData>>
{
    public Guid CampaignId { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 50;
    public string? Status { get; set; }
}

