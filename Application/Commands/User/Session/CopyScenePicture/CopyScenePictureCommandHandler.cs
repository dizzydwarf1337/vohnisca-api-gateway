using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Session.CopyScenePicture;

public class CopyScenePictureCommandHandler : IRequestHandler<CopyScenePictureCommand, ApiResponse<SessionSceneData>>
{
    private readonly ISessionRpcClient _client;
    public CopyScenePictureCommandHandler(ISessionRpcClient client) => _client = client;

    public async Task<ApiResponse<SessionSceneData>> Handle(CopyScenePictureCommand request, CancellationToken cancellationToken)
    {
        var result = await _client.CopyScenePicture(request, request.Token!);
        return result.ToApiResponse(x => x, "Error copying the picture");
    }
}
