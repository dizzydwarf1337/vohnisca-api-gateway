using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Session.SetNeeds;

public class SetNeedsCommandHandler : IRequestHandler<SetNeedsCommand, ApiResponse<SessionData>>
{
    private readonly ISessionRpcClient _client;
    public SetNeedsCommandHandler(ISessionRpcClient client) => _client = client;

    public async Task<ApiResponse<SessionData>> Handle(SetNeedsCommand request, CancellationToken cancellationToken)
    {
        var result = await _client.SetNeeds(request, request.Token!);
        return result.ToApiResponse(x => x, "Error changing the session's setting");
    }
}
