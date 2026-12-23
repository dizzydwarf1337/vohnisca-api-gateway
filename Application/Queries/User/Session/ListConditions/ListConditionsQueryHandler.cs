using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Queries.User.Session.ListConditions;

public class ListConditionsQueryHandler : IRequestHandler<ListConditionsQuery, ApiResponse<List<ConditionInfoData>>>
{
    private readonly ISessionRpcClient _client;
    public ListConditionsQueryHandler(ISessionRpcClient client) => _client = client;

    public async Task<ApiResponse<List<ConditionInfoData>>> Handle(ListConditionsQuery request, CancellationToken cancellationToken)
    {
        var result = await _client.ListConditions(request, request.Token!);
        return result.ToApiResponse(x => x, "Error listing the conditions");
    }
}
