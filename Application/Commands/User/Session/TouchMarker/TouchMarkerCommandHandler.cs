using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Session.TouchMarker;

public class TouchMarkerCommandHandler : IRequestHandler<TouchMarkerCommand, ApiResponse<SessionData>>
{
    private readonly ISessionRpcClient _client;
    public TouchMarkerCommandHandler(ISessionRpcClient client) => _client = client;

    public async Task<ApiResponse<SessionData>> Handle(TouchMarkerCommand request, CancellationToken cancellationToken)
    {
        var result = await _client.TouchMarker(request, request.Token!);
        return result.ToApiResponse(x => x, "Error touching it");
    }
}
