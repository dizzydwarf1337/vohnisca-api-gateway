using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Session.AttackOdds;

public class AttackOddsCommandHandler : IRequestHandler<AttackOddsCommand, ApiResponse<List<TargetOddsData>>>
{
    private readonly ISessionRpcClient _client;
    public AttackOddsCommandHandler(ISessionRpcClient client) => _client = client;

    public async Task<ApiResponse<List<TargetOddsData>>> Handle(AttackOddsCommand request, CancellationToken cancellationToken)
    {
        var result = await _client.AttackOdds(request, request.Token!);
        return result.ToApiResponse(x => x, "Error counting the odds");
    }
}
