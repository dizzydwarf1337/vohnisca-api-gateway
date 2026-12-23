using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Session.EndNpcConcentration;

public class EndNpcConcentrationCommandHandler : IRequestHandler<EndNpcConcentrationCommand, ApiResponse<CombatResultData>>
{
    private readonly ISessionRpcClient _client;
    public EndNpcConcentrationCommandHandler(ISessionRpcClient client) => _client = client;

    public async Task<ApiResponse<CombatResultData>> Handle(EndNpcConcentrationCommand request, CancellationToken cancellationToken)
    {
        var result = await _client.EndNpcConcentration(request, request.Token!);
        return result.ToApiResponse(x => x, "Error ending the concentration");
    }
}
