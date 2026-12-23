using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Session.AssignNpcController;

public class AssignNpcControllerCommandHandler : IRequestHandler<AssignNpcControllerCommand, ApiResponse<SessionSceneData>>
{
    private readonly ISessionRpcClient _client;
    public AssignNpcControllerCommandHandler(ISessionRpcClient client) => _client = client;

    public async Task<ApiResponse<SessionSceneData>> Handle(AssignNpcControllerCommand request, CancellationToken cancellationToken)
    {
        var result = await _client.AssignNpcController(request, request.Token!);
        return result.ToApiResponse(x => x, "Error giving the NPC to a character");
    }
}
