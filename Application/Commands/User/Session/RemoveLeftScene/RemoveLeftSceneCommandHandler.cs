using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using Application.Queries.User.Session.GetLeftLevels;
using MediatR;

namespace Application.Commands.User.Session.RemoveLeftScene;

public class RemoveLeftSceneCommandHandler : IRequestHandler<RemoveLeftSceneCommand, ApiResponse<LeftLevelsData>>
{
    private readonly ISessionRpcClient _client;
    public RemoveLeftSceneCommandHandler(ISessionRpcClient client) => _client = client;

    public async Task<ApiResponse<LeftLevelsData>> Handle(RemoveLeftSceneCommand request, CancellationToken cancellationToken)
    {
        var result = await _client.RemoveLeftScene(request, request.Token!);
        return result.ToApiResponse(x => x, "Error removing the scene");
    }
}
