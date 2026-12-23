using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Session.SetSceneFreePlacement;

public class SetSceneFreePlacementCommandHandler : IRequestHandler<SetSceneFreePlacementCommand, ApiResponse<SessionSceneData>>
{
    private readonly ISessionRpcClient _client;
    public SetSceneFreePlacementCommandHandler(ISessionRpcClient client) => _client = client;

    public async Task<ApiResponse<SessionSceneData>> Handle(SetSceneFreePlacementCommand request, CancellationToken cancellationToken)
    {
        var result = await _client.SetSceneFreePlacement(request, request.Token!);
        return result.ToApiResponse(x => x, "Error changing free placement");
    }
}
