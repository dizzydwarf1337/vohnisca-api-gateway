using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Session.RevertForm;

public class RevertFormCommandHandler : IRequestHandler<RevertFormCommand, ApiResponse<SessionData>>
{
    private readonly ISessionRpcClient _client;
    public RevertFormCommandHandler(ISessionRpcClient client) => _client = client;

    public async Task<ApiResponse<SessionData>> Handle(RevertFormCommand request, CancellationToken cancellationToken)
    {
        var result = await _client.RevertForm(request, request.Token!);
        return result.ToApiResponse(x => x, "Error reverting the form");
    }
}
