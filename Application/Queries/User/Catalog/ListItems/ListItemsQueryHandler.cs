using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Queries.User.Catalog.ListItems;

public class ListItemsQueryHandler : IRequestHandler<ListItemsQuery, ApiResponse<ItemListPage>>
{
    private readonly IWorkshopRpcClient _client;
    public ListItemsQueryHandler(IWorkshopRpcClient client) => _client = client;

    public async Task<ApiResponse<ItemListPage>> Handle(ListItemsQuery request, CancellationToken cancellationToken)
    {
        var result = await _client.ListItems(request, request.Token!);
        return result.ToApiResponse(x => x, "Error listing items");
    }
}
