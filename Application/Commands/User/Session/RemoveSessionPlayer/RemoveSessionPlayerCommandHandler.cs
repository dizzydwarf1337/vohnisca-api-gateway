using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Session.RemoveSessionPlayer;

public class RemoveSessionPlayerCommandHandler : IRequestHandler<RemoveSessionPlayerCommand, ApiResponse<SessionData>>
{
    private readonly ISessionRpcClient _client;
    public RemoveSessionPlayerCommandHandler(ISessionRpcClient client) => _client = client;

    public async Task<ApiResponse<SessionData>> Handle(RemoveSessionPlayerCommand request, CancellationToken cancellationToken)
    {
        var result = await _client.RemoveSessionPlayer(request, request.Token!);
        return result.ToApiResponse(x => x, "Error removing the player");
    }
}
