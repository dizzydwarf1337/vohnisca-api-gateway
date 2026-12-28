using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Session.RestoreTurn;

public class RestoreTurnCommandHandler : IRequestHandler<RestoreTurnCommand, ApiResponse<SessionEncounterData>>
{
    private readonly ISessionRpcClient _client;
    public RestoreTurnCommandHandler(ISessionRpcClient client) => _client = client;

    public async Task<ApiResponse<SessionEncounterData>> Handle(RestoreTurnCommand request, CancellationToken cancellationToken)
    {
        var result = await _client.RestoreTurn(request, request.Token!);
        return result.ToApiResponse(x => x, "Error restoring the turn");
    }
}
