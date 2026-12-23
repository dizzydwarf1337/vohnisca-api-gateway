using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Session.PlaceReturn;

public class PlaceReturnCommandHandler : IRequestHandler<PlaceReturnCommand, ApiResponse<SessionSceneData>>
{
    private readonly ISessionRpcClient _client;
    public PlaceReturnCommandHandler(ISessionRpcClient client) => _client = client;

    public async Task<ApiResponse<SessionSceneData>> Handle(PlaceReturnCommand request, CancellationToken cancellationToken)
    {
        var result = await _client.PlaceReturn(request, request.Token!);
        return result.ToApiResponse(x => x, "Error placing the returned token");
    }
}
