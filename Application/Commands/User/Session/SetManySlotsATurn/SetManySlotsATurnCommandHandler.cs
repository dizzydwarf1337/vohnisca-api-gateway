using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Session.SetManySlotsATurn;

public class SetManySlotsATurnCommandHandler : IRequestHandler<SetManySlotsATurnCommand, ApiResponse<SessionData>>
{
    private readonly ISessionRpcClient _client;
    public SetManySlotsATurnCommandHandler(ISessionRpcClient client) => _client = client;

    public async Task<ApiResponse<SessionData>> Handle(SetManySlotsATurnCommand request, CancellationToken cancellationToken)
    {
        var result = await _client.SetManySlotsATurn(request, request.Token!);
        return result.ToApiResponse(x => x, "Error changing the session's setting");
    }
}
