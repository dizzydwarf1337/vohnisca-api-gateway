using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Queries.User.Session.ListActionTemplates;

public class ListActionTemplatesQueryHandler : IRequestHandler<ListActionTemplatesQuery, ApiResponse<List<CreatureTemplateData>>>
{
    private readonly ISessionRpcClient _client;
    public ListActionTemplatesQueryHandler(ISessionRpcClient client) => _client = client;

    public async Task<ApiResponse<List<CreatureTemplateData>>> Handle(ListActionTemplatesQuery request, CancellationToken cancellationToken)
    {
        var result = await _client.ListActionTemplates(request, request.Token!);
        return result.ToApiResponse(x => x, "Error listing the creatures");
    }
}
