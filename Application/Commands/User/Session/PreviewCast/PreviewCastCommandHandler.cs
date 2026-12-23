using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Commands.User.Session.PreviewCast;

public class PreviewCastCommandHandler : IRequestHandler<PreviewCastCommand, ApiResponse<CastNumbersData>>
{
    private readonly ISessionRpcClient _client;
    public PreviewCastCommandHandler(ISessionRpcClient client) => _client = client;

    public async Task<ApiResponse<CastNumbersData>> Handle(PreviewCastCommand request, CancellationToken cancellationToken)
    {
        var result = await _client.PreviewCast(request, request.Token!);
        return result.ToApiResponse(x => x, "Error previewing the cast");
    }
}
