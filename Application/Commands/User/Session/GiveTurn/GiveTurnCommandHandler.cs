using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Session.GiveTurn;

public class GiveTurnCommandHandler : IRequestHandler<GiveTurnCommand, ApiResponse<SessionEncounterData>>
{
    private readonly ISessionRpcClient _client;
    public GiveTurnCommandHandler(ISessionRpcClient client) => _client = client;

    public async Task<ApiResponse<SessionEncounterData>> Handle(GiveTurnCommand request, CancellationToken cancellationToken)
    {
        var result = await _client.GiveTurn(request, request.Token!);
        return result.ToApiResponse(x => x, "Error giving the turn");
    }
}
