using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Session.UpdateScenePicture;

public class UpdateScenePictureCommandHandler : IRequestHandler<UpdateScenePictureCommand, ApiResponse<SessionSceneData>>
{
    private readonly ISessionRpcClient _client;
    public UpdateScenePictureCommandHandler(ISessionRpcClient client) => _client = client;

    public async Task<ApiResponse<SessionSceneData>> Handle(UpdateScenePictureCommand request, CancellationToken cancellationToken)
    {
        var result = await _client.UpdateScenePicture(request, request.Token!);
        return result.ToApiResponse(x => x, "Error updating the picture");
    }
}
