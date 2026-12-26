using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Session.SubmergeSceneToken;

public class SubmergeSceneTokenCommandHandler : IRequestHandler<SubmergeSceneTokenCommand, ApiResponse<SessionSceneData>>
{
    private readonly ISessionRpcClient _client;
    public SubmergeSceneTokenCommandHandler(ISessionRpcClient client) => _client = client;

    public async Task<ApiResponse<SessionSceneData>> Handle(SubmergeSceneTokenCommand request, CancellationToken cancellationToken)
    {
        var result = await _client.SubmergeSceneToken(request, request.Token!);
        return result.ToApiResponse(x => x, "Error going under the water");
    }
}
