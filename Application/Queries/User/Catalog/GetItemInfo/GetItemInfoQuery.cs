using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;

namespace Application.Queries.User.Catalog.GetItemInfo;

// An item's details for a window; with a character, also of what it holds.
public class GetItemInfoQuery : UserRequest<CatalogItemInfo>
{
    public Guid ItemId { get; set; }
    public Guid? CharacterId { get; set; }
}
