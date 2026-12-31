using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Session.RemoveScenePicture;

public class RemoveScenePictureCommandHandler : IRequestHandler<RemoveScenePictureCommand, ApiResponse<SessionSceneData>>
{
    private readonly ISessionRpcClient _client;
    public RemoveScenePictureCommandHandler(ISessionRpcClient client) => _client = client;

    public async Task<ApiResponse<SessionSceneData>> Handle(RemoveScenePictureCommand request, CancellationToken cancellationToken)
    {
        var result = await _client.RemoveScenePicture(request, request.Token!);
        return result.ToApiResponse(x => x, "Error removing the picture");
    }
}
