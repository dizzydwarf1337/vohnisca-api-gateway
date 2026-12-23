using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Session.DismissEntity;

public class DismissEntityCommandHandler : IRequestHandler<DismissEntityCommand, ApiResponse<SessionData>>
{
    private readonly ISessionRpcClient _client;
    public DismissEntityCommandHandler(ISessionRpcClient client) => _client = client;

    public async Task<ApiResponse<SessionData>> Handle(DismissEntityCommand request, CancellationToken cancellationToken)
    {
        var result = await _client.DismissEntity(request, request.Token!);
        return result.ToApiResponse(x => x, "Error dismissing it");
    }
}
