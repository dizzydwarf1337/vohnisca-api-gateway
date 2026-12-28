using Application.Core.ApiResponse;
using Application.Interfaces.RpcClients;
using MediatR;

namespace Application.Queries.User.Session.GetPartySheet;

public class GetPartySheetQueryHandler : IRequestHandler<GetPartySheetQuery, ApiResponse<SessionCharacterData>>
{
    private readonly ISessionRpcClient _client;
    public GetPartySheetQueryHandler(ISessionRpcClient client) => _client = client;

    public async Task<ApiResponse<SessionCharacterData>> Handle(GetPartySheetQuery request, CancellationToken cancellationToken)
    {
        var result = await _client.GetPartySheet(request, request.Token!);
        return result.ToApiResponse(x => x, "Error getting the sheet");
    }
}
