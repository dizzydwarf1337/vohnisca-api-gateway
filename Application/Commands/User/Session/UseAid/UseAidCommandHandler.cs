using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Session.UseAid;

public class UseAidCommandHandler : IRequestHandler<UseAidCommand, ApiResponse<SessionData>>
{
    private readonly ISessionRpcClient _client;
    public UseAidCommandHandler(ISessionRpcClient client) => _client = client;

    public async Task<ApiResponse<SessionData>> Handle(UseAidCommand request, CancellationToken cancellationToken)
    {
        var result = await _client.UseAid(request, request.Token!);
        return result.ToApiResponse(x => x, "Error doing it");
    }
}
