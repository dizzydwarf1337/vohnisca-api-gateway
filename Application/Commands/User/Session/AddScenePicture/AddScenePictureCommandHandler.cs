using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Session.AddScenePicture;

public class AddScenePictureCommandHandler : IRequestHandler<AddScenePictureCommand, ApiResponse<SessionSceneData>>
{
    private readonly ISessionRpcClient _client;
    public AddScenePictureCommandHandler(ISessionRpcClient client) => _client = client;

    public async Task<ApiResponse<SessionSceneData>> Handle(AddScenePictureCommand request, CancellationToken cancellationToken)
    {
        var result = await _client.AddScenePicture(request, request.Token!);
        return result.ToApiResponse(x => x, "Error adding the picture");
    }
}
