using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Session.UseFeature;

public class UseFeatureCommandHandler : IRequestHandler<UseFeatureCommand, ApiResponse<CombatResultData>>
{
    private readonly ISessionRpcClient _client;
    public UseFeatureCommandHandler(ISessionRpcClient client) => _client = client;

    public async Task<ApiResponse<CombatResultData>> Handle(UseFeatureCommand request, CancellationToken cancellationToken)
    {
        var result = await _client.UseFeature(request, request.Token!);
        return result.ToApiResponse(x => x, "Error using the feature");
    }
}
