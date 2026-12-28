using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Session.SetHeroicOnFailure;

public class SetHeroicOnFailureCommandHandler : IRequestHandler<SetHeroicOnFailureCommand, ApiResponse<SessionData>>
{
    private readonly ISessionRpcClient _client;
    public SetHeroicOnFailureCommandHandler(ISessionRpcClient client) => _client = client;

    public async Task<ApiResponse<SessionData>> Handle(SetHeroicOnFailureCommand request, CancellationToken cancellationToken)
    {
        var result = await _client.SetHeroicOnFailure(request, request.Token!);
        return result.ToApiResponse(x => x, "Error changing the session's setting");
    }
}
