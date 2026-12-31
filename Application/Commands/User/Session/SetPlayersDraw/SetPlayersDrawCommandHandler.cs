using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Session.SetPlayersDraw;

public class SetPlayersDrawCommandHandler : IRequestHandler<SetPlayersDrawCommand, ApiResponse<SessionData>>
{
    private readonly ISessionRpcClient _client;
    public SetPlayersDrawCommandHandler(ISessionRpcClient client) => _client = client;

    public async Task<ApiResponse<SessionData>> Handle(SetPlayersDrawCommand request, CancellationToken cancellationToken)
    {
        var result = await _client.SetPlayersDraw(request, request.Token!);
        return result.ToApiResponse(x => x, "Error changing the session's setting");
    }
}
