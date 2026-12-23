using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Session.PreviewAim;

public class PreviewAimCommandHandler : IRequestHandler<PreviewAimCommand, ApiResponse<AimPreviewData>>
{
    private readonly ISessionRpcClient _client;
    public PreviewAimCommandHandler(ISessionRpcClient client) => _client = client;

    public async Task<ApiResponse<AimPreviewData>> Handle(PreviewAimCommand request, CancellationToken cancellationToken)
    {
        var result = await _client.PreviewAim(request, request.Token!);
        return result.ToApiResponse(x => x, "Error previewing the area");
    }
}
