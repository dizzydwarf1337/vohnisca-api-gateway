using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Session.RemoveSceneDecor;

public class RemoveSceneDecorCommandHandler : IRequestHandler<RemoveSceneDecorCommand, ApiResponse<SessionSceneData>>
{
    private readonly ISessionRpcClient _client;
    public RemoveSceneDecorCommandHandler(ISessionRpcClient client) => _client = client;

    public async Task<ApiResponse<SessionSceneData>> Handle(RemoveSceneDecorCommand request, CancellationToken cancellationToken)
    {
        var result = await _client.RemoveSceneDecor(request, request.Token!);
        return result.ToApiResponse(x => x, "Error removing the decoration");
    }
}
