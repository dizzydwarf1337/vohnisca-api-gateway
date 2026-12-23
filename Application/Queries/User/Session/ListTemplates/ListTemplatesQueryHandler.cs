using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Queries.User.Session.ListTemplates;

public class ListTemplatesQueryHandler : IRequestHandler<ListTemplatesQuery, ApiResponse<List<CreatureTemplateData>>>
{
    private readonly ISessionRpcClient _client;
    public ListTemplatesQueryHandler(ISessionRpcClient client) => _client = client;

    public async Task<ApiResponse<List<CreatureTemplateData>>> Handle(ListTemplatesQuery request, CancellationToken cancellationToken)
    {
        var result = await _client.ListTemplates(request, request.Token!);
        return result.ToApiResponse(x => x, "Error listing the creatures");
    }
}
