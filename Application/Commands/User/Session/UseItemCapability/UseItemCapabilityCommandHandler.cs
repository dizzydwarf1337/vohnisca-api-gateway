using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Session.UseItemCapability;

public class UseItemCapabilityCommandHandler : IRequestHandler<UseItemCapabilityCommand, ApiResponse<CombatResultData>>
{
    private readonly ISessionRpcClient _client;
    public UseItemCapabilityCommandHandler(ISessionRpcClient client) => _client = client;

    public async Task<ApiResponse<CombatResultData>> Handle(UseItemCapabilityCommand request, CancellationToken cancellationToken)
    {
        var result = await _client.UseItemCapability(request, request.Token!);
        return result.ToApiResponse(x => x, "Error using the item");
    }
}
