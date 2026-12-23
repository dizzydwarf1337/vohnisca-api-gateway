using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Session.ResolveGmChoice;

public class ResolveGmChoiceCommandHandler : IRequestHandler<ResolveGmChoiceCommand, ApiResponse<SessionData>>
{
    private readonly ISessionRpcClient _client;
    public ResolveGmChoiceCommandHandler(ISessionRpcClient client) => _client = client;

    public async Task<ApiResponse<SessionData>> Handle(ResolveGmChoiceCommand request, CancellationToken cancellationToken)
    {
        var result = await _client.ResolveGmChoice(request, request.Token!);
        return result.ToApiResponse(x => x, "Error resolving the GM's choice");
    }
}
