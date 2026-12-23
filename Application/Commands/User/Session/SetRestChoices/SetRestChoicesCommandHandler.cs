using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Session.SetRestChoices;

public class SetRestChoicesCommandHandler : IRequestHandler<SetRestChoicesCommand, ApiResponse<SessionData>>
{
    private readonly ISessionRpcClient _client;
    public SetRestChoicesCommandHandler(ISessionRpcClient client) => _client = client;

    public async Task<ApiResponse<SessionData>> Handle(SetRestChoicesCommand request, CancellationToken cancellationToken)
    {
        var result = await _client.SetRestChoices(request, request.Token!);
        return result.ToApiResponse(x => x, "Error saving the rest choices");
    }
}
