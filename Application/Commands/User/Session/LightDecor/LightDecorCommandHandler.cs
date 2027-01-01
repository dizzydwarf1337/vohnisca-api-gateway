using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Session.LightDecor;

public class LightDecorCommandHandler : IRequestHandler<LightDecorCommand, ApiResponse<SessionData>>
{
    private readonly ISessionRpcClient _client;
    public LightDecorCommandHandler(ISessionRpcClient client) => _client = client;

    public async Task<ApiResponse<SessionData>> Handle(LightDecorCommand request, CancellationToken cancellationToken)
    {
        var result = await _client.LightDecor(request, request.Token!);
        return result.ToApiResponse(x => x, "Error with the light");
    }
}
