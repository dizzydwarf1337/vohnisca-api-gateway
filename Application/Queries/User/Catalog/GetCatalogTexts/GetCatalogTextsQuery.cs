using Application.Core.Mediatr.Requests.UserRequest;
using Application.Interfaces.RpcClients;

namespace Application.Queries.User.Catalog.GetCatalogTexts;

public class GetCatalogTextsQuery : UserRequest<CatalogTextsData>
{
    public string? Locale { get; set; }
    public List<string> Keys { get; set; } = [];
}
