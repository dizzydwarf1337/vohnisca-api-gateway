using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Session.ReturnToScene;

public class ReturnToSceneCommandHandler : IRequestHandler<ReturnToSceneCommand, ApiResponse<SessionSceneData>>
{
    private readonly ISessionRpcClient _client;
    public ReturnToSceneCommandHandler(ISessionRpcClient client) => _client = client;

    public async Task<ApiResponse<SessionSceneData>> Handle(ReturnToSceneCommand request, CancellationToken cancellationToken)
    {
        var result = await _client.ReturnToScene(request, request.Token!);
        return result.ToApiResponse(x => x, "Error returning to the scene");
    }
}
