using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;

namespace Application.Queries.User.Catalog.GetCatalogNames;

public class GetCatalogNamesQuery : UserRequest<CatalogNamesData>
{
    public string? Locale { get; set; }
}
