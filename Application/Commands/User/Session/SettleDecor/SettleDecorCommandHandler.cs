using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Session.SettleDecor;

public class SettleDecorCommandHandler : IRequestHandler<SettleDecorCommand, ApiResponse<CombatResultData>>
{
    private readonly ISessionRpcClient _client;
    public SettleDecorCommandHandler(ISessionRpcClient client) => _client = client;

    public async Task<ApiResponse<CombatResultData>> Handle(SettleDecorCommand request, CancellationToken cancellationToken)
    {
        var result = await _client.SettleDecor(request, request.Token!);
        return result.ToApiResponse(x => x, "Error settling the check");
    }
}
