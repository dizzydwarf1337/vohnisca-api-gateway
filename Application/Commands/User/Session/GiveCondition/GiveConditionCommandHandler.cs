using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Session.GiveCondition;

public class GiveConditionCommandHandler : IRequestHandler<GiveConditionCommand, ApiResponse<CombatResultData>>
{
    private readonly ISessionRpcClient _client;
    public GiveConditionCommandHandler(ISessionRpcClient client) => _client = client;

    public async Task<ApiResponse<CombatResultData>> Handle(GiveConditionCommand request, CancellationToken cancellationToken)
    {
        var result = await _client.GiveCondition(request, request.Token!);
        return result.ToApiResponse(x => x, "Error giving the condition");
    }
}
