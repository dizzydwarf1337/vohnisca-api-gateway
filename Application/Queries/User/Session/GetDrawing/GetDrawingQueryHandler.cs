using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Queries.User.Session.GetDrawing;

public class GetDrawingQueryHandler : IRequestHandler<GetDrawingQuery, ApiResponse<DrawingData>>
{
    private readonly ISessionRpcClient _client;
    public GetDrawingQueryHandler(ISessionRpcClient client) => _client = client;

    public async Task<ApiResponse<DrawingData>> Handle(GetDrawingQuery request, CancellationToken cancellationToken)
    {
        var result = await _client.GetDrawing(request, request.Token!);
        return result.ToApiResponse(x => x, "Error getting the drawing");
    }
}
