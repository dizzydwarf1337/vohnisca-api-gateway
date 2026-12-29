using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Session.SetPortions;

public class SetPortionsCommandHandler : IRequestHandler<SetPortionsCommand, ApiResponse<SessionData>>
{
    private readonly ISessionRpcClient _client;
    public SetPortionsCommandHandler(ISessionRpcClient client) => _client = client;

    public async Task<ApiResponse<SessionData>> Handle(SetPortionsCommand request, CancellationToken cancellationToken)
    {
        var result = await _client.SetPortions(request, request.Token!);
        return result.ToApiResponse(x => x, "Error changing the session's setting");
    }
}
