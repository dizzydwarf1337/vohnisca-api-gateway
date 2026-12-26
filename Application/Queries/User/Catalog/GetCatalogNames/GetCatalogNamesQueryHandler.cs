using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Queries.User.Catalog.GetCatalogNames;

public class GetCatalogNamesQueryHandler : IRequestHandler<GetCatalogNamesQuery, ApiResponse<CatalogNamesData>>
{
    private readonly IWorkshopRpcClient _client;
    public GetCatalogNamesQueryHandler(IWorkshopRpcClient client) => _client = client;

    public async Task<ApiResponse<CatalogNamesData>> Handle(GetCatalogNamesQuery request, CancellationToken cancellationToken)
    {
        var result = await _client.GetCatalogNames(request.Locale, request.Token!);
        return result.ToApiResponse(x => x, "Error reading the catalog's names");
    }
}
