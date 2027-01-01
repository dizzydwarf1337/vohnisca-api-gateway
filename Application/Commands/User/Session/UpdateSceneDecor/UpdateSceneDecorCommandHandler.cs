using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Session.UpdateSceneDecor;

public class UpdateSceneDecorCommandHandler : IRequestHandler<UpdateSceneDecorCommand, ApiResponse<SessionSceneData>>
{
    private readonly ISessionRpcClient _client;
    public UpdateSceneDecorCommandHandler(ISessionRpcClient client) => _client = client;

    public async Task<ApiResponse<SessionSceneData>> Handle(UpdateSceneDecorCommand request, CancellationToken cancellationToken)
    {
        var result = await _client.UpdateSceneDecor(request, request.Token!);
        return result.ToApiResponse(x => x, "Error updating the decoration");
    }
}
