using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Queries.User.Session.GetLeftLevels;

public class GetLeftLevelsQueryHandler : IRequestHandler<GetLeftLevelsQuery, ApiResponse<LeftLevelsData>>
{
    private readonly ISessionRpcClient _client;
    public GetLeftLevelsQueryHandler(ISessionRpcClient client) => _client = client;

    public async Task<ApiResponse<LeftLevelsData>> Handle(GetLeftLevelsQuery request, CancellationToken cancellationToken)
    {
        var result = await _client.ListLeftLevels(request, request.Token!);
        return result.ToApiResponse(x => x, "Error getting the levels left");
    }
}
