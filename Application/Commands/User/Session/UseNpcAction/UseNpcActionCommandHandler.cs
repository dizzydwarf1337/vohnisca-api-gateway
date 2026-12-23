using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Session.UseNpcAction;

public class UseNpcActionCommandHandler : IRequestHandler<UseNpcActionCommand, ApiResponse<CombatResultData>>
{
    private readonly ISessionRpcClient _client;
    public UseNpcActionCommandHandler(ISessionRpcClient client) => _client = client;

    public async Task<ApiResponse<CombatResultData>> Handle(UseNpcActionCommand request, CancellationToken cancellationToken)
    {
        var result = await _client.UseNpcAction(request, request.Token!);
        return result.ToApiResponse(x => x, "Error using the action");
    }
}
