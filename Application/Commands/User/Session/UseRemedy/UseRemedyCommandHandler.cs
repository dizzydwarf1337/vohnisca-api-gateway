using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Session.UseRemedy;

public class UseRemedyCommandHandler : IRequestHandler<UseRemedyCommand, ApiResponse<SessionData>>
{
    private readonly ISessionRpcClient _client;
    public UseRemedyCommandHandler(ISessionRpcClient client) => _client = client;

    public async Task<ApiResponse<SessionData>> Handle(UseRemedyCommand request, CancellationToken cancellationToken)
    {
        var result = await _client.UseRemedy(request, request.Token!);
        return result.ToApiResponse(x => x, "Error using it");
    }
}
