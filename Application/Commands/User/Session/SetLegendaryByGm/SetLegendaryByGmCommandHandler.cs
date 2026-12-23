using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Session.SetLegendaryByGm;

public class SetLegendaryByGmCommandHandler : IRequestHandler<SetLegendaryByGmCommand, ApiResponse<SessionData>>
{
    private readonly ISessionRpcClient _client;
    public SetLegendaryByGmCommandHandler(ISessionRpcClient client) => _client = client;

    public async Task<ApiResponse<SessionData>> Handle(SetLegendaryByGmCommand request, CancellationToken cancellationToken)
    {
        var result = await _client.SetLegendaryByGm(request, request.Token!);
        return result.ToApiResponse(x => x, "Error changing the session's setting");
    }
}
