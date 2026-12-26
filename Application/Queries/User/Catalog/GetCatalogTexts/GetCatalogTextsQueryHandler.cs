using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Queries.User.Catalog.GetCatalogTexts;

public class GetCatalogTextsQueryHandler : IRequestHandler<GetCatalogTextsQuery, ApiResponse<CatalogTextsData>>
{
    private readonly IWorkshopRpcClient _client;
    public GetCatalogTextsQueryHandler(IWorkshopRpcClient client) => _client = client;

    public async Task<ApiResponse<CatalogTextsData>> Handle(GetCatalogTextsQuery request, CancellationToken cancellationToken)
    {
        var result = await _client.GetCatalogTexts(request.Locale, request.Keys, request.Token!);
        return result.ToApiResponse(x => x, "Error reading the catalog's texts");
    }
}
