using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Queries.User.Session.GetEffectInfo;

public class GetEffectInfoQueryHandler : IRequestHandler<GetEffectInfoQuery, ApiResponse<EffectInfoData>>
{
    private readonly ISessionRpcClient _client;
    public GetEffectInfoQueryHandler(ISessionRpcClient client) => _client = client;

    public async Task<ApiResponse<EffectInfoData>> Handle(GetEffectInfoQuery request, CancellationToken cancellationToken)
    {
        var result = await _client.GetEffectInfo(request, request.Token!);
        return result.ToApiResponse(x => x, "Error getting the effect");
    }
}
