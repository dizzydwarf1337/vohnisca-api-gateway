using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Session.UseOngoingAction;

public class UseOngoingActionCommandHandler : IRequestHandler<UseOngoingActionCommand, ApiResponse<CombatResultData>>
{
    private readonly ISessionRpcClient _client;
    public UseOngoingActionCommandHandler(ISessionRpcClient client) => _client = client;

    public async Task<ApiResponse<CombatResultData>> Handle(UseOngoingActionCommand request, CancellationToken cancellationToken)
    {
        var result = await _client.UseOngoingAction(request, request.Token!);
        return result.ToApiResponse(x => x, "Error using the action");
    }
}
