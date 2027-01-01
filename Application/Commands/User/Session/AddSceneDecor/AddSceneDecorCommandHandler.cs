using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Session.AddSceneDecor;

public class AddSceneDecorCommandHandler : IRequestHandler<AddSceneDecorCommand, ApiResponse<SessionSceneData>>
{
    private readonly ISessionRpcClient _client;
    public AddSceneDecorCommandHandler(ISessionRpcClient client) => _client = client;

    public async Task<ApiResponse<SessionSceneData>> Handle(AddSceneDecorCommand request, CancellationToken cancellationToken)
    {
        var result = await _client.AddSceneDecor(request, request.Token!);
        return result.ToApiResponse(x => x, "Error placing the decoration");
    }
}
